using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OTPApi.Core.RequestModels;
using OTPApi.Data.Entities;
using OTPApi.Data;
using Moq;
using OTPApi.Services;
using OTPApi.RequestModels;
using OTPApi.ResponseModels;

namespace OTPApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OTPController : ControllerBase
    {
        private readonly IOTPService _otpService;

        public OTPController(IOTPService otpService)
        {
            _otpService = otpService;
        }

        /// <summary>
        /// Sends an OTP to the specified phone number
        /// </summary>
        /// <param name="request">The request containing phone number and application ID</param>
        /// <returns>OTPResponse with success status and message</returns>
        [HttpPost("send")]
        [ProducesResponseType(typeof(OTPResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OTPResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OTPResponse>> SendOTP([FromBody] SendOTPRequestUserID request)
        {
            var response = await _otpService.SendOTPAsync(request.PhoneNumber, request.ApplicationId);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }

        /// <summary>
        /// Validates the provided OTP for the specified phone number
        /// </summary>
        /// <param name="request">The request containing phone number, OTP, and application ID</param>
        /// <returns>OTPResponse with validation status and message</returns>
        [HttpPost("validate")]
        [ProducesResponseType(typeof(OTPResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OTPResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OTPResponse>> ValidateOTP([FromBody] ValidateOTPRequestModel request)
        {
            var response = await _otpService.OTPIsvalidatedAsync(request.PhoneNumber, request.OTP, request.ApplicationId);
            if (!response.Success)
            {
                return Unauthorized(response);
            }
            return Ok(response);
        }

        /// <summary>
        /// Checks if the OTP service is operational
        /// </summary>
        /// <returns>OTPResponse with service status</returns>
        [HttpGet("check")]
        [ProducesResponseType(typeof(OTPResponse), StatusCodes.Status200OK)]
        public ActionResult<OTPResponse> Check()
        {
            return Ok(new OTPResponse { Success = true, Message = "OTP service is operational" });
        }
    }
}
