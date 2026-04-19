using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos
{
    public class PaymentDto
    {
        public decimal  Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string MethodOfPayment { get; set; } = default!;
    }
}
