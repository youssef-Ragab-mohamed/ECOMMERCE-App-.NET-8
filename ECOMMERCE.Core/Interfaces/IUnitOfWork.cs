using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOMMERCE.Core.Interfaces
{
    public interface IUnitOfWork
    {

        public ICategoryRepositry categoryRepositry { get;   }
        public IProductRepository productRepository { get; }
        public IImageRepository ImageRepository { get; }




    }
}
