using Hotel.Domain.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domain.Contracts
{
    public interface IunitOfWork
    {
        IGenaricRepository<T, Tkey> genaricRepository<T, Tkey>() where T : BaseEntity<Tkey>;

        public  Task<int> savechangesAsync();


    }
}
