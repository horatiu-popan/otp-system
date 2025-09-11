using Microsoft.AspNetCore.Mvc;
using OtpProject.src.Services;

namespace OtpProject.src.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OtpController : ControllerBase
    {
        private readonly IOtpService _otpService;

        public OtpController(IOtpService otpService)
        {
            _otpService = otpService;
        }

        [HttpPost("generate")]
        public IActionResult Generate([FromBody] string userId)
        {
            var otp = _otpService.GenerateOtp(userId);
            return Ok(new { Otp = otp, Message = "OTP generated successfully!" });
        }

        [HttpPost("validate")]
        public IActionResult Validate([FromBody] OtpValidationRequest request)
        {
            var isValid = _otpService.ValidateOtp(request.UserId, request.Otp);
            return isValid ? Ok("OTP is valid!") : BadRequest("Invalid or expired OTP.");
        }
    }

    public class OtpValidationRequest
    {
        public required string UserId { get; set; }
        public required string Otp { get; set; }
    }

}
