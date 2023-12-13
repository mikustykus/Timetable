using System;
using System.Collections.Generic;
using System.Text;

namespace Timetable.Interfaces
{
    public interface IRoom
    {
       int RoomId { get; set; }
       string RoomNumber { get; set; }
    }
}
