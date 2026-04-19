using Hotel.Domain.Entities;
using Hotel.Domain.Entities.Enums;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Hotel.Services.Spcifications
{
    public class RoomSpecifications : BaseSpecifications<Room,int>
    {
        public RoomSpecifications (int id ) : base(p => p.Id==id)
        {
            AddToIncludes(p => p.Bookings);
        }
        public RoomSpecifications(RoomQureyPharans qureyPharans) : base( p => (!qureyPharans.DateTime.HasValue ||
        !p.Bookings.Any(b=>b.Status!=StatusOfBooking.Cancelled&&
        qureyPharans.DateTime>=b.CheckIn&&qureyPharans.DateTime<b.CheckOut)))
        {
            AddToIncludes (p => p.Bookings);
            switch (qureyPharans.RoomSorting)
            {
                case RoomSorting.PriceAsc:
                    OrderBy(p => p.price);
                    break;
                case RoomSorting.PriceDecs:
                    OrderByDec(p => p.price);
                break;

                case RoomSorting.NumberDec:
                    OrderByDec(p => p.number);
                break;

                case RoomSorting.NumberAsc:
                    OrderBy(p => p.number);
                break;
               
                default:
                    OrderBy(p => p.number);
                    break;
            }

            Pagenation(qureyPharans.PageIndex,qureyPharans.PageSize);

        }
       
    }
}
