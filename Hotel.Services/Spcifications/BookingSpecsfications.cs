using Hotel.Domain.Entities;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Services.Spcifications
{
    public class BookingSpecsfications : BaseSpecifications <Booking,int>
    {
        public BookingSpecsfications(int id) : base(p => p.Id==id)
        {

            AddToIncludes(p => p.guest);
            AddToIncludes(p => p.Payment);
            AddToIncludes(p => p.Room);
        }
        public BookingSpecsfications(BookingQureyParams qureyParams): base (p=>(!qureyParams.RoomId.HasValue||p.RoomId==qureyParams.RoomId)&&
        (!qureyParams.CheackIn.HasValue||p.CheckIn==qureyParams.CheackIn)&&(!qureyParams.CheaKOut.HasValue||p.CheckOut==qureyParams.CheaKOut))
        {
            AddToIncludes(p => p.guest);
            AddToIncludes (p => p.Payment);
            AddToIncludes(p => p.Room);

            switch (qureyParams.BookingSorting)
            {
                case BookingSorting.CheackInAsc:
                    OrderBy(p => p.CheckIn);
                    break;
                case BookingSorting.CheakInDecs:
                    OrderByDec(p => p.CheckIn);
                    break;
                case BookingSorting.IdAsc:
                    OrderByDec(p => p.Id);
                    break;
                default:
                    OrderBy(p => p.Id);
                    break;
            }
            Pagenation(qureyParams.PageIndex, qureyParams.PageSize);
        }
    }
}
