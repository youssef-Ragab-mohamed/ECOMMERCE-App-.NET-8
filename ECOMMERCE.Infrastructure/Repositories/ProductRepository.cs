using ECOMMERCE.Core.Interfaces;
using ECOMMERCE.Core.Models.Product;
using ECOMMERCE.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOMMERCE.Infrastructure.Repositories
{
    public class ProductRepository:GenericRepositry<Product>,IProductRepository
    {
        public ProductRepository( AppDbContext context):base(context) { }
      
    }
}
