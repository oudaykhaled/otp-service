using System.Threading.Tasks;
using OTPApi.RequestModels;
using OTPApi.ResponseModels;

namespace OTPApi.Services
{
    public interface IOTPService
    {
        Task<OTPResponse> SendOTPAsync(string phoneNumber, string applicationId);
        Task<OTPResponse> OTPIsvalidatedAsync(string phoneNumber, string otp, string applicationId);
    }
}
