using back_end.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace back_end.Configurations
{
    public class ConversionConfiguration : IEntityTypeConfiguration<ConversionEntity>
    {
        public void Configure(EntityTypeBuilder<ConversionEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(c => c.StartCurrency)
                  .WithMany(cu => cu.Conversions)
                  .HasForeignKey(c => c.StartCurrencyId)
                  .OnDelete(DeleteBehavior.Cascade); 


            builder.HasOne(c => c.TargetCurrency)
                   .WithMany()
                   .HasForeignKey(c => c.TargetCurrencyId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
