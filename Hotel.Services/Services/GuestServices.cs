using AutoMapper;
using Hotel.Domain.Contracts;
using Hotel.Domain.Entities;
using Hotel.Services.Spcifications;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Persistence.Services
{
    public class GuestServices (IMapper mapper,IunitOfWork iunitOfWork) : IGuestServices
    {
        public async Task<GuestDto> GetGuestHistory(int guestId)
        {
            var spec = new GuestSpecifications(guestId);
            var result =await iunitOfWork.genaricRepository<Guest,int>().GetById(spec);
            return mapper.Map<GuestDto>(result);
        }

        public async Task UpdateProfile(GuestDto guest)
        {
            var mapping = mapper.Map<Guest>(guest);
            iunitOfWork.genaricRepository<Guest,int>().Update(mapping);
            await iunitOfWork.savechangesAsync();
        }
    }
}
