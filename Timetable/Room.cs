using Timetable.Interfaces;

namespace Timetable
{
    public class Room : IRoom
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
    }

}