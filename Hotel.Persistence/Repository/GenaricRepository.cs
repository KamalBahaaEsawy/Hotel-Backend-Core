using Hotel.Anstraction;
using Hotel.Domain.Contracts;
using Hotel.Domain.Entities;
using Hotel.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Persistence.Repository
{
    public class GenaricRepository<T, Tkey>(HotelContext _context) : IGenaricRepository<T, Tkey> where T : BaseEntity<Tkey>
    {
        public async Task AddAsync(T t)
        {
             
           await  _context.AddAsync(t);
        }

        public  void Delete(T t)
        {
             _context.Set<T>().Remove(t);
        }

        public async Task<IEnumerable<T>> GetallAsync(T t)
        {
           return await _context.Set<T>().ToListAsync();
        }

        public async Task<IEnumerable<T>> GetallAsync(IBaseSpacification<T, Tkey> baseSpacification)
        {
           return await SpecificationsEvaluator.SpecificationsEvaluator.CreatQyery(_context.Set<T>(), baseSpacification).ToListAsync();
        }

        public async Task<T?> GetById(Tkey id)
        {
          return await _context.Set<T>().FindAsync(id);
        }

        public async Task<T?> GetById(IBaseSpacification<T, Tkey> specification)
        {
          return await SpecificationsEvaluator.SpecificationsEvaluator.CreatQyery(_context.Set<T>(), specification).FirstOrDefaultAsync();
        }

        public void Update(T t)
        {
            _context.Update(t);
        }
    }
}
