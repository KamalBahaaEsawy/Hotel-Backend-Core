using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class RoomQureyPharans
    {
        public int ? TypeID {  get; set; }
        public DateTime ? DateTime { get; set; }
        public int ? floor {  get; set; }
        public RoomSorting ? RoomSorting { get; set; }
        public int ? StatusRoom {  get; set; }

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
