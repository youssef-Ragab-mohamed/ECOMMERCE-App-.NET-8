using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOMMERCE.Core.Models.Product
{
    public class Image:BaseEntity<int>
    {
        public string ImageName { get; set; }


        public virtual Product Product { get; set; }
        public int ProductId { get; set; }

    }
}
