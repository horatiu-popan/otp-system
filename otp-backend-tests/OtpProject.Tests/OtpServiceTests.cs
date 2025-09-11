using Microsoft.Extensions.Configuration;
using OtpProject.src.Services;

namespace OtpProject.Tests
{
    public class OtpServiceTests
    {
        private readonly IOtpService _otpService;

        public OtpServiceTests()
        {
            var inMemorySettings = new Dictionary<string, string> {
                {"OtpSecretKey", "TestSecretKey123"},
                {"OtpExpirySeconds", "2"} // we set a short expiry (2s) just for testing purposes
            };

            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _otpService = new OtpService(configuration);
        }

        [Fact]
        public void GenerateOtp_ShouldReturn6DigitString()
        {
            var userId = "user1";
            var otp = _otpService.GenerateOtp(userId);

            Assert.NotNull(otp);
            Assert.Equal(6, otp.Length); //check if the length is 6
            Assert.All(otp, c => Assert.Contains(c, "0123456789")); // check if it contains only digits
        }

        [Fact]
        public void ValidateOtp_ShouldReturnTrueForValidOtp()
        {
            var userId = "user2";
            var otp = _otpService.GenerateOtp(userId);

            var isValid = _otpService.ValidateOtp(userId, otp);

            Assert.True(isValid);
        }

        [Fact]
        public void ValidateOtp_ShouldReturnFalseForInvalidOtp()
        {
            var userId = "user3";
            var otp = _otpService.GenerateOtp(userId);

            
            var isValid = _otpService.ValidateOtp(userId, "000000");

            Assert.False(isValid);
        }

        [Fact]
        public void ValidateOtp_ShouldReturnFalseForUnknownUser()
        {
            var isValid = _otpService.ValidateOtp("nonexistent", "123456");
            Assert.False(isValid);
        }

        [Fact]
        public void ValidateOtp_ShouldExpireOtpAfterTime()
        {
            var userId = "user4";
            var otp = _otpService.GenerateOtp(userId);

            Thread.Sleep(3000); //wait 3 seconds to expire

            var isValid = _otpService.ValidateOtp(userId, otp);
            Assert.False(isValid);
        }

        [Fact]
        public void ValidateOtp_ShouldReturnFalseForEmptyOtp()
        {
            var userId = "user5";
            _otpService.GenerateOtp(userId);

            var isValid = _otpService.ValidateOtp(userId, "");
            Assert.False(isValid);
        }
    }
}
