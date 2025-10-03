using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OTPApi.Data.Entities;
using System;

namespace OTPApi.Data.Configuration
{
    public class ApplicationRefConfiguration: IEntityTypeConfiguration<ApplicationRef>
    {
        public void Configure(EntityTypeBuilder<ApplicationRef> builder)
        {
            builder.ToTable("ApplicationRef");

            builder.HasData
            (
                new ApplicationRef
                {
                   ApplicationId = new Guid("0d51afe1-499f-4a29-a55a-36d2dd223b01"),
                   ApplicationName = "SalonHub"
                },
                new ApplicationRef
                {
                    ApplicationId = new Guid("0d51afe1-499f-4a29-a55a-36d2dd223b02"),
                    ApplicationName = "NeoCare"
                }, 
                new ApplicationRef
                {
                    ApplicationId = new Guid("0d51afe1-499f-4a29-a55a-36d2dd223b03"),
                    ApplicationName = "Icare"
                },
                new ApplicationRef
                {
                    ApplicationId = new Guid("0d51afe1-499f-4a29-a55a-36d2dd223b04"),
                    ApplicationName = "Rahmah"
                }
            );
        }
    }
}
