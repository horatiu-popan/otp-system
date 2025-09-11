namespace OtpProject.src.Model
{
    public class OtpEntry
    {
        public required string Otp { get; set; }
        public DateTime ExpiryTime { get; set; }
    }

}
