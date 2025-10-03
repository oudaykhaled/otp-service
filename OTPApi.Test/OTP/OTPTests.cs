using OTPApi.Models;
using Xunit;
using OTPApi.Data;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Moq;
using OTPApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using OTPApi.Core.RequestModels;
using OTPApi.Utilities;

namespace OTPApi.Test.OTP
{
    public class OTPTests
    {
        private ApplicationDbContext _context;
        private IOptions<Twilio_Config> _config;
        public IConfigurationRoot Configuration { get; set; }

        public OTPTests()
        {
            var builder = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            Configuration = builder.Build();

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
            _context = new ApplicationDbContext(optionsBuilder.Options);
            _config = Options.Create(Configuration.GetSection("Twilio_Config").Get<Twilio_Config>());
        }
        [Fact]
        public void SendOTPByMobile_SendPhoneNumberWithValidPhoneNumber_ReturnStatus()
        {
            // Arrange
            string phoneNumber = "+201124841951";

            // Act
            var mock = new Mock<IOTPService>();

            var setup = mock.Setup(m => m.SendOTPByMobile("",phoneNumber)).Returns(true);

            var usersContriller = new UserController(_config, mock.Object);

            var actual = usersContriller.SendOTP("",new Core.RequestModels.SendOTPRequestUserID { phoneNumber = phoneNumber });

            var expected = new OkObjectResult(new { Message = "Done", Status = 200 });

            // Assert
            Assert.Equal(expected.ToString(), actual.ToString());

        }
        [Fact]
        public void SendOTPByMobile_SendPhoneNumberWithNotValidPhoneNumber_ReturnStatus()
        {
            // Arrange
            string phoneNumber = "string";

            // Act
            var mock = new Mock<IOTPService>();

            var setup = mock.Setup(m => m.SendOTPByMobile("", phoneNumber)).Returns(false);

            var usersContriller = new UserController(_config, mock.Object);

            var actual = usersContriller.SendOTP("", new Core.RequestModels.SendOTPRequestUserID { phoneNumber = phoneNumber });

            var expected = new BadRequestObjectResult(new { Message = "Failed to send request", Status = 400 });

            // Assert
            Assert.Equal(expected.ToString(), actual.ToString());

        }


        [Fact]
        public void ValidateOTP_SendvalidOTP_ReturnStatus()
        {
            // Arrange
            ValidateOTPRequestModel validateOTPRequestModel = new ValidateOTPRequestModel { otp = "1234", phoneNumber = "+201124841951" };

            // Act
            var mock = new Mock<IOTPService>();

            var setup = mock.Setup(m => m.OTPIsvalidated("", validateOTPRequestModel)).Returns(true);

            var usersContriller = new UserController(_config, mock.Object);

            var actual = usersContriller.ValidateOTP("", validateOTPRequestModel);

            var expected = new OkResult();

            // Assert
            Assert.Equal(expected.ToString(), actual.ToString());

        }
        [Fact]
        public void ValidateOTP_SendNotvalidOTP_ReturnStatus()
        {
            // Arrange
            ValidateOTPRequestModel validateOTPRequestModel = new ValidateOTPRequestModel { otp = "12344", phoneNumber = "+201124841951" };

            // Act
            var mock = new Mock<IOTPService>();

            var setup = mock.Setup(m => m.OTPIsvalidated("", validateOTPRequestModel)).Returns(false);

            var usersContriller = new UserController(_config, mock.Object);

            var actual = usersContriller.ValidateOTP("", validateOTPRequestModel);

            var expected = new BadRequestResult();

            // Assert
            Assert.Equal(expected.ToString(), actual.ToString());

        }
        [Fact]
        public void GenerateRandomOTP_ReturnRandomOTP()
        {
            var actual = GenerateOTP.GenerateRandomOTP();

            Assert.NotEmpty(actual);

            Assert.Equal(4, actual.Length);
        }

    }
}
