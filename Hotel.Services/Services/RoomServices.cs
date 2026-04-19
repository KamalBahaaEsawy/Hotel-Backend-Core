using AutoMapper;
using Hotel.Domain.Contracts;
using Hotel.Domain.Entities;
using Hotel.Domain.Entities.Enums;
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
    public class RoomServices (IunitOfWork iunitOfWork , IMapper mapper) : IRoomSevices
    {
        public async Task<IEnumerable<RoomDto>> GetAvailableRooms(RoomQureyPharans qureyPharans)
        {
            var spec = new RoomSpecifications(qureyPharans);
            var avilableRooms = await iunitOfWork.genaricRepository<Room, int>().GetallAsync(spec);
            return mapper.Map<IEnumerable<RoomDto>>(avilableRooms); 
        }

        public async Task<RoomDto> GetRoomsById(int RoomID)
        {
            var spec = new RoomSpecifications(RoomID);
            var result =await iunitOfWork.genaricRepository<Room,int>().GetById(spec);
            return  mapper.Map< RoomDto>(result);
        }

        public async Task UpdateRoomStatus(int RoomID, int Status)
        {
            var room = await iunitOfWork.genaricRepository<Room, int>().GetById(RoomID);
           room.TypeOfRoom=(TypeOfRoom) Status;
           await iunitOfWork.savechangesAsync();
        }
    }
}
