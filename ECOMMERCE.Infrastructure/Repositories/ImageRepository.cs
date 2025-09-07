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
    public class ImageRepository:GenericRepositry<Image>,IImageRepository
    {
        public ImageRepository(AppDbContext context):base(context)
        {
            
        }
    }
}
