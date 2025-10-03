using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OTPApi.RequestModels
{
    /// <summary>
    /// Request model for validating an OTP
    /// </summary>
    public class ValidateOTPRequestModel
    {
        /// <summary>
        /// The phone number associated with the OTP (in E.164 format)
        /// </summary>
        [Required]
        [RegularExpression(@"^\+[1-9]\d{1,14}$", ErrorMessage = "Phone number must be in E.164 format (e.g., +1234567890)")]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// The OTP code to validate
        /// </summary>
        [Required]
        [StringLength(6, MinimumLength = 4, ErrorMessage = "OTP must be between 4 and 6 characters")]
        public string OTP { get; set; }

        /// <summary>
        /// The unique identifier of the application validating the OTP
        /// </summary>
        [Required]
        public string ApplicationId { get; set; }
    }
}
