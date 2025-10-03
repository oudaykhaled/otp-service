using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OTPApi.Data;
using OTPApi.RequestModels;
using OTPApi.ResponseModels;
using OTPApi.Utilities;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using OTPApi.Data.Entities;

namespace OTPApi.Services
{
    public class OTPService : IOTPService
    {
        private readonly ApplicationDbContext _context;
        private readonly Twilio_Config _twilioConfig;

        public OTPService(ApplicationDbContext context, IOptions<Twilio_Config> twilioConfig)
        {
            _context = context;
            _twilioConfig = twilioConfig.Value;
        }

        public async Task<OTPResponse> SendOTPAsync(string phoneNumber, string applicationId)
        {
            try
            {
                // Generate OTP
                string otp = GenerateOTP.GenerateRandomOTP();

                // Check for existing record
                var existingRecord = await _context.Phones
                    .FirstOrDefaultAsync(r => r.PhoneNumber == phoneNumber && r.ApplicationId.ToString() == applicationId);

                if (existingRecord != null)
                {
                    // Update existing record
                    existingRecord.OTP = otp;
                    existingRecord.OTPSentDate = DateTime.UtcNow;
                    existingRecord.ExpiresAt = DateTime.UtcNow.AddMinutes(5);
                    existingRecord.Attempts = 0;
                }
                else
                {
                    // Create new record
                    var newRecord = new Phone
                    {
                        PhoneNumber = phoneNumber,
                        OTP = otp,
                        ApplicationId = new Guid(applicationId),
                        OTPSentDate = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                        Attempts = 0
                    };
                    _context.Phones.Add(newRecord);
                }

                await _context.SaveChangesAsync();

                // Send SMS using Twilio
                TwilioClient.Init(_twilioConfig.TWILIO_ACCOUNT_SID, _twilioConfig.TWILIO_AUTH_TOKEN);
                var message = await MessageResource.CreateAsync(
                    to: new PhoneNumber(phoneNumber),
                    from: new PhoneNumber(_twilioConfig.TWILIO_PHONE_NUMBER),
                    body: $"Your OTP is: {otp}. Valid for 5 minutes."
                );

                return new OTPResponse { Success = true, Message = "OTP sent successfully" };
            }
            catch (Exception ex)
            {
                return new OTPResponse { Success = false, Message = $"Failed to send OTP: {ex.Message}" };
            }
        }

        public async Task<OTPResponse> OTPIsvalidatedAsync(string phoneNumber, string otp, string applicationId)
        {
            try
            {
                var record = await _context.Phones
                    .FirstOrDefaultAsync(r => r.PhoneNumber == phoneNumber && r.ApplicationId.ToString() == applicationId);

                if (record == null)
                {
                    return new OTPResponse { Success = false, Message = "No OTP record found for this phone number" };
                }

                if (record.ExpiresAt < DateTime.UtcNow)
                {
                    return new OTPResponse { Success = false, Message = "OTP has expired" };
                }

                if (record.Attempts >= 3)
                {
                    return new OTPResponse { Success = false, Message = "Too many attempts. Please request a new OTP" };
                }

                record.Attempts++;

                if (record.OTP != otp)
                {
                    await _context.SaveChangesAsync();
                    return new OTPResponse { Success = false, Message = "Invalid OTP" };
                }

                // OTP is valid
                _context.Phones.Remove(record);
                await _context.SaveChangesAsync();

                return new OTPResponse { Success = true, Message = "OTP validated successfully" };
            }
            catch (Exception ex)
            {
                return new OTPResponse { Success = false, Message = $"Error validating OTP: {ex.Message}" };
            }
        }
    }
}
