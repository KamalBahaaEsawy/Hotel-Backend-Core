using Hotel.Domain.Contracts;
using Hotel.Domain.Entities;
using Hotel.Persistence.Context;
using Hotel.Persistence.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Persistence.UnitOfWork
{
    public class UnitOfWork (HotelContext context) : IunitOfWork
    {
        public IGenaricRepository<T, Tkey> genaricRepository<T, Tkey>() where T : BaseEntity<Tkey>
        {
            ConcurrentDictionary <string,object> concurrent = new ConcurrentDictionary<string , object>();
            return (IGenaricRepository <T,Tkey>) concurrent.GetOrAdd(typeof(T).Name,new GenaricRepository<T, Tkey>(context));
        }

        public async Task <int> savechangesAsync()
        {
           return await context.SaveChangesAsync();
        }
    }
}
