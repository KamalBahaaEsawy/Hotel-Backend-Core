using Hotel.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domain.Entities
{
    public class Room : BaseEntity<int>
    {
       public int number {  get; set; }
        public decimal price { get; set; }
        public int Floor { get; set; }
        public bool IsAvailable { get; set; }
        public TypeOfRoom TypeOfRoom { get; set; }
        public ICollection<Booking> Bookings { get; set; }= [];

    }
}
