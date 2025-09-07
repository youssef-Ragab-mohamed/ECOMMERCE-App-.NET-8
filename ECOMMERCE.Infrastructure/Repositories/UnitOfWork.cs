using ECOMMERCE.Core.Interfaces;
using ECOMMERCE.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOMMERCE.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

        public ICategoryRepositry categoryRepositry { get; }

        public IProductRepository productRepository { get; }

        public IImageRepository ImageRepository { get; }

        public AppDbContext Context { get; }
        public UnitOfWork(AppDbContext context)
        {
            Context = context;
            categoryRepositry = new CategoryRepositry(Context);
            productRepository= new ProductRepository(Context);
            ImageRepository= new ImageRepository(Context);


        }
    }
}
