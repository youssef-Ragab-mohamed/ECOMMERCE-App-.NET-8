using ECOMMERCE.Core.Interfaces;
using ECOMMERCE.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECOMMERCE.Infrastructure.Repositories
{
    public class GenericRepositry<T> : IGenericRepositry<T> where T : class
    {
        public GenericRepositry(AppDbContext  Context)
        {
            this.Context =  Context;
        }

        public AppDbContext Context { get; }

        public async Task AddAsync(T entity)
        {
             await Context.Set<T>().AddAsync(entity);
            await Context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
         var entity=   await Context.Set<T>().FindAsync(id);
           Context.Set<T>().Remove(entity);
            await Context.SaveChangesAsync();

        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
         => await Context.Set<T>().AsNoTracking().ToListAsync();
             
      

        public async Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        {
             var query= Context.Set<T>().AsQueryable();

            foreach (var item in includes)
            {
                query=  query.Include(item);
            }
            return await query.ToListAsync();

        }

        public async Task<T> GetByIdAsync(int id)
        {
            var entity = await Context.Set<T>().FindAsync(id);
            return   entity;
        }

        public Task<T> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            var query = Context.Set<T>().AsQueryable();

            foreach (var item in includes)
            {
                query = query.Include(item);
            }
            var entity= query.FirstOrDefaultAsync(e=>EF.Property<int> (e,"Id")==id);
            return entity;
        }

        public async Task UpdateAsync(T entity)
        {

            Context.Entry(entity).State = EntityState.Modified;
           await Context.SaveChangesAsync();
            
        }
    }
}
