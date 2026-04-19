using AutoMapper;
using Hotel.Domain.Contracts;
using Hotel.Domain.Entities;
using Hotel.Services.Spcifications;
using Shared;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Persistence.Services
{
    public class BookingServices (IunitOfWork unitOfWork,IMapper _mapper): IBookingService
    {
        public async Task CancleBooking(int BookingID)
        {
            var booking = await unitOfWork.genaricRepository<Booking,int>().GetById(BookingID);
            unitOfWork.genaricRepository<Booking, int>().Delete(booking);
            await unitOfWork.savechangesAsync();
             
        }

        public async Task<RoomDto> CheckAvailability(BookingQureyParams qureyParams)
        {
            var spec = new BookingSpecsfications(qureyParams);
            var reult =await unitOfWork.genaricRepository<Booking,int>().GetallAsync(spec);
            return  _mapper.Map<RoomDto>(reult);
        }

        public async Task CreateBokking(BookingDto bookingDto)
        {
            var createbookinh = _mapper.Map<Booking>(bookingDto);
            await unitOfWork.genaricRepository<Booking,int>().AddAsync(createbookinh);
            await unitOfWork.savechangesAsync();
        }
    }
}
