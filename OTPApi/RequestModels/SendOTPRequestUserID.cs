using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OTPApi.RequestModels
{
    /// <summary>
    /// Request model for sending an OTP
    /// </summary>
    public class SendOTPRequestUserID
    {
        /// <summary>
        /// The phone number to send the OTP to (in E.164 format)
        /// </summary>
        [Required]
        [RegularExpression(@"^\+[1-9]\d{1,14}$", ErrorMessage = "Phone number must be in E.164 format (e.g., +1234567890)")]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// The unique identifier of the application requesting the OTP
        /// </summary>
        [Required]
        public string ApplicationId { get; set; }
    }
}
