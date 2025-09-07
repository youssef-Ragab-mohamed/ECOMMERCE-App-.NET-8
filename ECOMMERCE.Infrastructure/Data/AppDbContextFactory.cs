using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOMMERCE.Infrastructure.Data
{
   // public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
   // {
   // //    AppDbContext IDesignTimeDbContextFactory<AppDbContext>.CreateDbContext(string[] args)
   // //    {
   // //        // نحدد مكان appsettings.json (من مشروع API)
   // //        var configuration = new ConfigurationBuilder()
   // //            .SetBasePath(Directory.GetCurrentDirectory())
   // //            .AddJsonFile("appsettings.json")
   // //            .Build();

   // //        var connectionString = configuration.GetConnectionString("cs");

   // //        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
   // //        optionsBuilder.UseSqlServer(connectionString);

   // //        return new AppDbContext(optionsBuilder.Options);
   // //    }
   //}
}
