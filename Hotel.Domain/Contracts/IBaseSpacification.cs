using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Anstraction
{
    public interface IBaseSpacification <T,Tkey> where T : BaseEntity <Tkey>
    {
        public ICollection<Expression<Func<T, object>>> Includes { get; }
        public Expression<Func<T,bool>> Criteria { get; }
        public Expression<Func<T,object>> ? Orderby { get; }
        public Expression<Func<T, object>>? OrderbyDec { get; }
        public int Take { get; }
        public int Skip { get; }
        public bool IsaPagendated {  get; }


    }
}
