using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hotel.Domain.Entities.Enums;

namespace Hotel.Domain.Entities
{
    public class Booking : BaseEntity<int>
    {
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal TotalPrice { get; set; }
        public StatusOfBooking Status { get; set; }
        public int RoomId { get; set; }
        public Room Room { get; set; } = default!;
        public int GustId { get; set; }
        public Guest guest { get; set; } = default!;
        public int PaymentId {  get; set; }
        public Payment Payment { get; set; } = default!;
    }
}
