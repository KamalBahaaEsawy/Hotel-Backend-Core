using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Services.Spcifications
{
    public class GuestSpecifications : BaseSpecifications<Guest,int>
    {
        public GuestSpecifications(int id ): base (p=>p.Id==id)  { }
    }
}
