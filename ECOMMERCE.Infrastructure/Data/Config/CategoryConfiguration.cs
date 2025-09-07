using ECOMMERCE.Core.Models.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOMMERCE.Infrastructure.Data.Config
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(x=> x.Name).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Id).IsRequired();
            builder.HasData(
                new Category()
                {
                    Id=1,
                    Name="test",
                    Description="test",

                }
                );

        }
    }
}
