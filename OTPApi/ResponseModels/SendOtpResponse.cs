using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OTPApi.Core.ResponseModels
{
    public class SendOtpResponse
    {
        public string message_id { get; set; }
        public string status { get; set; }
        public string remarks { get; set; }
    }
}
