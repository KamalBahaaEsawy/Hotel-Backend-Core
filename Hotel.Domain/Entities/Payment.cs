using Hotel.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domain.Entities
{
    public class Payment : BaseEntity <int>
    {
       public decimal Amount {  get; set; } 
        public DateTime PaymentDate { get; set; }
        public MethodOfPayment Methood {  get; set; }
        public Booking Booking { get; set; } = default!;
    }
}
