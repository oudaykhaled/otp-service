using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OTPApi.Core.ResponseModels
{
    public class ValidateOTPResponseModel
    {
        public string Message { get; set; }
        public int Status { get; set; }
    }
}
