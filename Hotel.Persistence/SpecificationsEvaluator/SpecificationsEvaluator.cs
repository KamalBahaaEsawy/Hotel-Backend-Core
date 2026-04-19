using Hotel.Anstraction;
using Hotel.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Persistence.SpecificationsEvaluator
{
    public static class SpecificationsEvaluator
    {
        public static IQueryable <T> CreatQyery <T,TKey> (IQueryable <T> values,IBaseSpacification<T,TKey> spacification) where T : BaseEntity<TKey>
        {
            var entryPoint = values;
            if (spacification is not null)
            {
                if (spacification.Includes.Any()&& spacification.Includes is not null)
                {
                  entryPoint =spacification.Includes.Aggregate(entryPoint, (cfd, ds)=>cfd.Include(ds));
                }

                if (spacification.Criteria is not null)
                {
                    entryPoint.Where(spacification.Criteria);
                }

                if (spacification.Orderby is not null)
                {
                    entryPoint.OrderBy(spacification.Orderby);
                }

                if (spacification.OrderbyDec is not null)
                {
                    entryPoint.OrderByDescending(spacification.OrderbyDec);
                }
                if (spacification.IsaPagendated == false)
                {
                    entryPoint.Take(spacification.Take).Skip(spacification.Skip);
                }
                
            }
            return entryPoint;
        }
    }
}
