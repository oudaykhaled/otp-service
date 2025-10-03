using OTPApi.Data.Entities;

namespace OTPApi.Services
{
    public interface IPhoneService
    {
        public bool AddPhone(string OTP, string phoneNumber, string applicationId);
        public bool UpdatePhone(Phone phone, string OTP);
        public Phone GetPhone(string phoneNumber, string applicationId);
    }
}
