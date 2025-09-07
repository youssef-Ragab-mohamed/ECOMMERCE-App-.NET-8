using ECOMMERCE.Core.Interfaces;
using ECOMMERCE.Core.Models.Product;
using ECOMMERCE.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECOMMERCE.Infrastructure.Repositories
{
    public class CategoryRepositry : GenericRepositry<Category>, ICategoryRepositry
    {
        public CategoryRepositry ( AppDbContext context) :base(context) 
        {
        }
       
    }
}
