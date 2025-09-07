using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOMMERCE.Core.Models.Product
{
    public class Product: BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
 
        public virtual Category Category { get; set; }
        public int CategoryId { get; set; }

       public List <Image> Images { get; set; }
    }
}
