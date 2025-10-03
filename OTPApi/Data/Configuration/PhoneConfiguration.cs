using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OTPApi.Data.Entities;

namespace OTPApi.Data.Configuration
{
    public class PhoneConfiguration : IEntityTypeConfiguration<Phone>
    {
        public void Configure(EntityTypeBuilder<Phone> builder)
        {
            builder.ToTable("Phones");
            builder.HasKey(p => p.ID);
            builder.Property(p => p.PhoneNumber).IsRequired();
            builder.Property(p => p.OTP).IsRequired();
            builder.Property(p => p.OTPSentDate).IsRequired();
            builder.Property(p => p.ExpiresAt).IsRequired();
            builder.Property(p => p.Attempts).IsRequired();
            builder.HasOne(p => p.ApplicationRef)
                .WithMany()
                .HasForeignKey(p => p.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
} 