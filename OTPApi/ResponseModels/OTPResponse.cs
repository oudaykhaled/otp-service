namespace OTPApi.ResponseModels
{
    /// <summary>
    /// Standard response model for OTP API endpoints
    /// </summary>
    public class OTPResponse
    {
        /// <summary>
        /// Indicates whether the operation was successful
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Message describing the result of the operation
        /// </summary>
        public string Message { get; set; }
    }
} 