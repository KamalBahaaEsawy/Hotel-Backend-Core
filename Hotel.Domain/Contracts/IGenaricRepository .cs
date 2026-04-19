using Hotel.Anstraction;
using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domain.Contracts
{
    public interface IGenaricRepository <T,Tkey> where T : BaseEntity<Tkey>
    {
        Task <IEnumerable<T>> GetallAsync(T t);
        Task<IEnumerable<T>> GetallAsync(IBaseSpacification<T, Tkey> baseSpacification);
        Task <T?>  GetById (Tkey id);
        Task<T?> GetById(IBaseSpacification<T, Tkey> specification);
        Task AddAsync (T t);
        void Delete (T t);
        void Update (T t);
        

    }
}
