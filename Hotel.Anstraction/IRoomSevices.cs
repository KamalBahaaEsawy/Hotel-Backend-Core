using Shared;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Hotel.Domain.Contracts
{
    public interface IRoomSevices
    {
        //GetAvailableRooms(typeId, date)
        //UpdateRoomStatus(roomId, status)
        //GetRoomsByFloor(floor

        public Task<IEnumerable <RoomDto> > GetAvailableRooms(RoomQureyPharans qureyPharans);
        public Task UpdateRoomStatus(int RoomID, int Status);
        public Task<RoomDto> GetRoomsById (int RoomID);
    }
}
