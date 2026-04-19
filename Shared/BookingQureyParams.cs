using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class BookingQureyParams
    {
        public int ? RoomId { get; set; }
        public DateTime ? CheackIn { get; set; }
        public DateTime ? CheaKOut { get; set; }
        public BookingSorting ? BookingSorting { get; set; }

        private const int DefalutPageSize = 5;
        private const int MaxPageSize = 10;
        private int _PageIndex = 1;
        private int _PageSize = DefalutPageSize;
        public int PageSize
        {
            get => _PageSize;
            set
            {
                if (value > MaxPageSize) { _PageSize = MaxPageSize; }
                else if (value <= 0) { _PageSize = DefalutPageSize; }
                else { _PageSize = value; }
            }

        }
        public int PageIndex
        {
            get => _PageIndex;
            set { _PageIndex = value < 0 ? _PageIndex : value; }

        }

    }
}
