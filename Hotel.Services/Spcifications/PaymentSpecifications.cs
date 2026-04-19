using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Services.Spcifications
{
    public class PaymentSpecifications : BaseSpecifications <Payment,int>
    {
        public PaymentSpecifications(int id ) : base (p=>p.Id==id)
        {
            AddToIncludes(p=>p.Booking); 
        }
    }
}
