using Shared;
using Shared.Dtos;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domain.Contracts
{
    public interface IBookingService 
    {
        //CheckAvailability(roomId, start, end)
        //CreateBooking(bookingDto)
        //CancelBooking(bookingId)
        //CalculateTotalPrice(roomId, days

        public Task <RoomDto> CheckAvailability(BookingQureyParams qureyParams);
        public Task CreateBokking(BookingDto bookingDto);
        public Task CancleBooking(int BookingID);

    }
}
