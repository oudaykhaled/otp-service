using System;

namespace OTPApi.Data.Entities
{
    public class Phone
    {
        public long ID { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime OTPSentDate { get; set; }
        public string OTP { get; set; }
        public DateTime ExpiresAt { get; set; }
        public int Attempts { get; set; }

        public Guid ApplicationId { get; set; }
        public ApplicationRef ApplicationRef { get; set; }
    }
}
