using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos
{
    public class RoomDto
    {
        public int Id { get; set; }
        public decimal price { get; set; }
        public int Floor { get; set; }
        public bool IsAvailable { get; set; }
        public String TypeOfRoom { get; set; } = default!;
    }
}
