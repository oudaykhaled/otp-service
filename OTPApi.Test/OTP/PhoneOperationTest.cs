using Xunit;
using OTPApi.Data;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Moq;
using OTPApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using OTPApi.Core.RequestModels;
using OTPApi.Data.Entities;
using System;
using OTPApi.Services;

namespace OTPApi.Test.OTP
{
    public class PhoneOperationTest
    {
        private ApplicationDbContext _context;
        public IConfigurationRoot Configuration { get; set; }

        public PhoneOperationTest()
        {
            var builder = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            Configuration = builder.Build();

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
            _context = new ApplicationDbContext(optionsBuilder.Options);
        }

        [Fact]
        public void UpdatePhone_UpdateOTP_ReturnTrue()
        {
            string phoneNumber = "+201124841951";
            var mock = new Mock<IPhoneService>();
            mock.Setup(m => m.GetPhone(phoneNumber, "guid")).Returns(new Phone { ID = 1, OTP = "1234", PhoneNumber = phoneNumber, OTPSentDate = DateTime.Now });

            var newOtp = "4321";
            mock.Setup(m => m.UpdatePhone(mock.Object.GetPhone(phoneNumber, "guid"), newOtp)).Returns(true);

            var actual = mock.Object.UpdatePhone(mock.Object.GetPhone(phoneNumber, "guid"), newOtp);
            var expected = true;
            
            Assert.Equal(expected, actual); 
        }

        [Fact]
        public void AddPhone_AddPhoneAndOTPOTP_ReturnTrue()
        {
            string phoneNumber = "+201124841951";
            var mock = new Mock<IPhoneService>();
            mock.Setup(m => m.GetPhone(phoneNumber, "guid")).Returns(new Phone { ID = 1, OTP = "1234", PhoneNumber = phoneNumber, OTPSentDate = DateTime.Now });

            var newOtp = "4321";
            mock.Setup(m => m.AddPhone(phoneNumber, newOtp, "guid")).Returns(true);

            var actual = mock.Object.AddPhone(phoneNumber, newOtp, "guid");
            var expected = true;

            Assert.Equal(expected, actual);
        }
    }
}
