using EShop.Domain.Entities.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Infrastructure.Persistence.EntityConfigurations;

namespace EShop.Infrastructure.Persistence.EntityConfigurations.Payments
{
    public class PaymentConfiguration : BaseEntityConfiguration<Payment>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");

            builder.Property(p => p.OrderId)
                .IsRequired();

            builder.Property(p => p.PaidAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.HasOne(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
