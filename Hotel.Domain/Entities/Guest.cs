using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domain.Entities
{
    public class Guest : BaseEntity <int>
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; }= default!;
        public string Phone { get; set; }=default!;
        public string NationalId { get; set; } = default!;
        public string Nationality { get; set; } = default!;
        public ICollection<Booking> Bookings { get; set; } = [];
    }
}
