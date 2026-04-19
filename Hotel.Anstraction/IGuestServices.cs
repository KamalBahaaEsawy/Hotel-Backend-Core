using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domain.Contracts
{
    public interface IGuestServices
    {
        //GetGuestHistory(guestId)
        //UpdateProfile(guestDto
        public Task <GuestDto> GetGuestHistory(int guestId);
        public Task UpdateProfile (GuestDto guest);
    }
}
