using Microsoft.AspNetCore.Mvc;
using Moq;
using OtpProject.src.Controllers;
using OtpProject.src.Services;
using System.Text.Json;

namespace OtpProject.Tests
{
    public class OtpControllerTests
    {
        private readonly Mock<IOtpService> _otpServiceMock;
        private readonly OtpController _controller;

        public OtpControllerTests()
        {
            _otpServiceMock = new Mock<IOtpService>();
            _controller = new OtpController(_otpServiceMock.Object);
        }

        [Fact]
        public void Generate_ReturnsOkWithOtp()
        {
            var userId = "user1";
            _otpServiceMock.Setup(s => s.GenerateOtp(userId)).Returns("123456");
            var result = _controller.Generate(userId) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);

            var json = JsonSerializer.Serialize(result.Value);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            Assert.Equal("123456", root.GetProperty("Otp").GetString());
            Assert.Equal("OTP generated successfully!", root.GetProperty("Message").GetString());
        }


        [Fact]
        public void Validate_ReturnsOk_WhenOtpValid()
        {
            var request = new OtpValidationRequest { UserId = "user2", Otp = "654321" };
            _otpServiceMock.Setup(s => s.ValidateOtp(request.UserId, request.Otp)).Returns(true);
            var result = _controller.Validate(request) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal("OTP is valid!", result.Value);
        }

        [Fact]
        public void Validate_ReturnsBadRequest_WhenOtpInvalid()
        {
            var request = new OtpValidationRequest { UserId = "user2", Otp = "000000" };
            _otpServiceMock.Setup(s => s.ValidateOtp(request.UserId, request.Otp)).Returns(false);
            var result = _controller.Validate(request) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);
            Assert.Equal("Invalid or expired OTP.", result.Value);
        }
    }
}
