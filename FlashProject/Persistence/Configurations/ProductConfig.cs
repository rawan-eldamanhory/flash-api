using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Persistence.Configurations
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Id).HasColumnName("ProductId");
            builder
                .Property(p => p.ProductName)
                .IsRequired().HasMaxLength(200);

            builder
                .Property(p => p.Price)
                .IsRequired()
                .HasColumnType("decimal(18,3)");
        }
    }
}
