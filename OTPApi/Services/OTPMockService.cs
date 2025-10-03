using Microsoft.Extensions.Options;
using OTPApi.Data.Entities;
using System;
using System.IO;
using System.Linq;
using System.Net;
using OTPApi.Data;
using OTPApi.Utilities;
using Moq;
using Twilio.Types;
using System.Threading.Tasks;
using OTPApi.ResponseModels;
using Microsoft.EntityFrameworkCore;

namespace OTPApi.Services
{
    public class OTPMockService : IOTPService
    {
        private readonly IOptions<Twilio_Config> config;
        private readonly ApplicationDbContext context;
        private readonly IPhoneService phoneActions;
        private readonly ApplicationDbContext _context;
        private readonly MockConfig _mockConfig;

        public OTPMockService(IOptions<Twilio_Config> config, ApplicationDbContext context, IPhoneService phoneActions, IOptions<MockConfig> mockConfig)
        {
            this.config = config;
            this.context = context;
            this.phoneActions = phoneActions;
            _context = context;
            _mockConfig = mockConfig.Value;
        }

        // Synchronous implementation
        public bool SendOTPByMobile(string applicationId, string phoneNumber)
        {
            var mock = new Mock<OTPMockService>(config, context, phoneActions);
            var setup = mock.Setup(m => m.SendMocOTP("guid", phoneNumber)).Returns(true);
            var result = mock.Object.SendMocOTP("guid", phoneNumber);
            return result;
        }

        // Async implementation that wraps the sync method
        public async Task<bool> SendOTPByMobileAsync(string applicationId, string phoneNumber)
        {
            return await Task.FromResult(SendOTPByMobile(applicationId, phoneNumber));
        }

        public virtual bool SendMocOTP(string phoneNumber, string applicationId)
        {
            try
            {
                var app = context.ApplicationRefs.Find(new Guid(applicationId));
                if (app == null)
                {
                    return false;
                }
                string sRandomOTP = GenerateOTP.GenerateRandomOTP();
                //Twilio Credentials
                string accountSid = config.Value.TWILIO_ACCOUNT_SID;
                string authToken = config.Value.TWILIO_AUTH_TOKEN;

                //Twilio API url, putting your AccountSid in the URL
                string urltemplate = "https://api.twilio.com/2010-04-01/Accounts/{0}/Messages.json";
                string url = string.Format(urltemplate, accountSid);

                //Create a basic authorization
                string basicauthtoken = string.Format("Basic {0}", Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(accountSid + ":" + authToken)));

                //Build and format the HTTP POST data
                string formencodeddata = "To=" + phoneNumber + "&MessagingServiceSid=MG10ef0b2ea56ef18d2afcb0398ff8d549&Body=" + sRandomOTP + " is your otp";
                byte[] formbytes = System.Text.Encoding.Default.GetBytes(formencodeddata);
                // Create a new HTTP request object, set the method to POST and write the POST data to it
                var webrequest = WebRequest.CreateHttp(url);
                webrequest.Method = "POST";
                webrequest.ContentType = "application/x-www-form-urlencoded";
                webrequest.Headers.Add("Authorization", basicauthtoken);

                using (Stream postStream = webrequest.GetRequestStream())
                {
                    postStream.Write(formbytes, 0, formbytes.Length);
                }

                //Make the request, get a response and pull the data out of the response stream
                var webresponse = (HttpWebResponse)webrequest.GetResponse();
                Stream responseStream = webresponse.GetResponseStream();
                var reader = new StreamReader(responseStream);

                string result = reader.ReadToEnd();
                if (result != null)
                {
                    var phone = phoneActions.GetPhone(phoneNumber, applicationId);

                    if (phone != null)
                    {
                        var isUpdated = phoneActions.UpdatePhone(phone, sRandomOTP);
                        if (isUpdated)
                            return true;
                        return false;
                    }
                    else
                    {

                        var isAdded = phoneActions.AddPhone(sRandomOTP, phoneNumber, applicationId);
                        if (isAdded)
                            return true;
                        return false;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<OTPResponse> SendOTPAsync(string phoneNumber, string applicationId)
        {
            try
            {
                if (!_mockConfig.IsMock)
                {
                    return new OTPResponse { Success = false, Message = "Mock service is disabled" };
                }

                string otp = GenerateOTP.GenerateRandomOTP();
                Console.WriteLine($"Mock SMS sent to {phoneNumber}: Your OTP is {otp}");

                var record = new Phone
                {
                    PhoneNumber = phoneNumber,
                    OTP = otp,
                    ApplicationId = new Guid(applicationId),
                    OTPSentDate = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                    Attempts = 0
                };

                _context.Phones.Add(record);
                await _context.SaveChangesAsync();

                return new OTPResponse { Success = true, Message = "Mock OTP sent successfully" };
            }
            catch (Exception ex)
            {
                return new OTPResponse { Success = false, Message = $"Mock OTP send failed: {ex.Message}" };
            }
        }

        public async Task<OTPResponse> OTPIsvalidatedAsync(string phoneNumber, string otp, string applicationId)
        {
            try
            {
                if (!_mockConfig.IsMock)
                {
                    return new OTPResponse { Success = false, Message = "Mock service is disabled" };
                }

                var record = await _context.Phones
                    .FirstOrDefaultAsync(r => r.PhoneNumber == phoneNumber && r.ApplicationId.ToString() == applicationId);

                if (record == null)
                {
                    return new OTPResponse { Success = false, Message = "No mock OTP record found" };
                }

                if (record.ExpiresAt < DateTime.UtcNow)
                {
                    return new OTPResponse { Success = false, Message = "Mock OTP has expired" };
                }

                if (record.Attempts >= 3)
                {
                    return new OTPResponse { Success = false, Message = "Too many mock attempts" };
                }

                record.Attempts++;

                if (record.OTP != otp)
                {
                    await _context.SaveChangesAsync();
                    return new OTPResponse { Success = false, Message = "Invalid mock OTP" };
                }

                _context.Phones.Remove(record);
                await _context.SaveChangesAsync();

                return new OTPResponse { Success = true, Message = "Mock OTP validated successfully" };
            }
            catch (Exception ex)
            {
                return new OTPResponse { Success = false, Message = $"Mock OTP validation failed: {ex.Message}" };
            }
        }
    }
}
