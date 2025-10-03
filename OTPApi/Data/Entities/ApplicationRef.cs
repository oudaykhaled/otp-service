using System;
using System.ComponentModel.DataAnnotations;

namespace OTPApi.Data.Entities
{
    public class ApplicationRef
    {
        [Key]
        public Guid ApplicationId { get; set; }
        public string ApplicationName { get; set; }

    }
}
