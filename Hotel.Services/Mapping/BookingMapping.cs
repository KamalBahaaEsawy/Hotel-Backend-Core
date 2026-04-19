using AutoMapper;
using Hotel.Domain.Entities;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Persistence.Mapping
{
    public class GenaralMapping : Profile
    {
        public GenaralMapping()
        {
            CreateMap<Booking,BookingDto>().ForMember(p=>p.Status,p=>p.MapFrom(p=>p.Status)).ReverseMap();
            CreateMap <Payment,PaymentDto>().ForMember(p=>p.MethodOfPayment,p=>p.MapFrom(p=>p.PaymentDate)).ReverseMap();
            CreateMap <Guest,GuestDto>().ReverseMap();
            CreateMap <Room,RoomDto>().ForMember(p=>p.TypeOfRoom,p=>p.MapFrom(p=>p.TypeOfRoom)).ReverseMap();
        }
    }
}
