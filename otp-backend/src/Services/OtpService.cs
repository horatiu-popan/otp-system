using OtpProject.src.Model;
using System.Security.Cryptography;
using System.Text;

namespace OtpProject.src.Services
{
    public interface IOtpService
    {
        string GenerateOtp(string userId);
        bool ValidateOtp(string userId, string otp);
    }

    public class OtpService : IOtpService
    {
        private readonly Dictionary<string, OtpEntry> _otpStorage = new();
        private readonly int _otpExpirySeconds;
        private readonly string _secretKey;

        public OtpService(IConfiguration config)
        {
            Console.WriteLine("Loaded OtpSecretKey: " + config["OtpSecretKey"]);
            _otpExpirySeconds = config.GetValue<int>("OtpExpirySeconds", 30);
            _secretKey = config["OtpSecretKey"];
            if (_secretKey == "DefaultSecretKey123!@#")
            {
                Console.WriteLine("WARNING: Using default OTP secret key. Set OtpSecretKey environment variable for production.");
            }
        }

        public string GenerateOtp(string userId)
        {
            var otp = new Random().Next(100000, 999999).ToString();
            var hashedOtp = HashOtp(otp);
            _otpStorage[userId] = new OtpEntry
            {
                Otp = hashedOtp,
                ExpiryTime = DateTime.UtcNow.AddSeconds(_otpExpirySeconds)
            };
            return otp;
        }

        public bool ValidateOtp(string userId, string otp)
        {
            if (!_otpStorage.ContainsKey(userId))
                return false;

            var entry = _otpStorage[userId];
            return entry.Otp == HashOtp(otp) && entry.ExpiryTime > DateTime.UtcNow;
        }

        private string HashOtp(string otp)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secretKey));
            var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(otp));
            return Convert.ToBase64String(hashBytes);
        }
    }

}
