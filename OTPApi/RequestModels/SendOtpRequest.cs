using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OTPApi.Core.RequestModels
{
    public class SendOtpRequest
    {
        public string api_id { get; set; }
        public string api_password { get; set; }
        public string sms_type { get; set; }
        public string encoding { get; set; }
        public string sender_id { get; set; }
        public string phonenumber { get; set; }
        public string textmessage { get; set; }
        public string V1 { get; set; }

        public string phoneNumber { get; set; }
    }
}
