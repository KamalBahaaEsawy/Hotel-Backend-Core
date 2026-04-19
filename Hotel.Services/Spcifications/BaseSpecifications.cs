using Hotel.Anstraction;
using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Services.Spcifications
{
    public abstract class BaseSpecifications<T, Tkey> : IBaseSpacification<T, Tkey> where T : BaseEntity<Tkey>
    {
        public ICollection<Expression<Func<T, object>>> Includes { get; private set; } =[];
        protected void AddToIncludes (Expression<Func<T,object>> expression)
        {
            Includes.Add(expression);
        }
        public Expression<Func<T, bool>> Criteria { get; private set;}
        protected BaseSpecifications (Expression<Func<T, bool>> expression)
        {
            Criteria = expression;
        }

        public Expression<Func<T, object>>? Orderby {  get; private set;}
        protected void OrderBy (Expression<Func<T, object>> expression)
        {
            Orderby = expression;
        }

        public Expression<Func<T, object>>? OrderbyDec { get; private set;}
        protected void OrderByDec (Expression<Func<T, object>> expression)
        {
             OrderbyDec = expression;
        }

        public int Take {  get; private set;}

        public int Skip {  get; private set;}

        public bool IsaPagendated {  get; private set;}

        protected void Pagenation (int  PageIndex, int PageSize)
        {
            Take = PageIndex;
            Skip = (PageSize - 1) * PageIndex;
            IsaPagendated = true;
        }

        
    }
}
