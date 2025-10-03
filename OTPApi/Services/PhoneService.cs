using OTPApi.Data.Entities;
using System;
using System.Linq;
using OTPApi.Data;

namespace OTPApi.Services
{
    public class PhoneService : IPhoneService
    {
        private readonly ApplicationDbContext context;

        public PhoneService(ApplicationDbContext context)
        {
            this.context = context;
        }
        public Phone GetPhone(string phoneNumber, string applicationId)
        {
            var phone = context.Phones.FirstOrDefault(phone => phone.PhoneNumber == phoneNumber && phone.ApplicationId == new Guid(applicationId));
            return phone;
        }
        public bool UpdatePhone(Phone phone, string OTP)
        {
            if (OTP.Length != 4)
                return false;
            try
            {
                phone.OTP = OTP;
                phone.OTPSentDate = DateTime.UtcNow;
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool AddPhone(string OTP, string phoneNumber, string applicationId)
        {
            if (OTP.Length != 4)
                return false;
            try
            {
                var appGuid = new Guid(applicationId);
                var appRef = context.ApplicationRefs.Find(appGuid);
                
                if (appRef == null)
                {
                    // The application reference doesn't exist in the database
                    return false;
                }
                
                var newPhone = new Phone
                {
                    OTP = OTP,
                    OTPSentDate = DateTime.UtcNow,
                    PhoneNumber = phoneNumber,
                    ApplicationId = appGuid,
                    ApplicationRef = appRef
                };
                context.Phones.Add(newPhone);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding phone: {ex.Message}");
                return false;
            }
        }
    }
}
