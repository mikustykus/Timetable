using System;
using System.Collections.Generic;
using System.Text;

namespace Timetable.Interfaces
{
    public interface ITeacher
    {
        int TeacherId { get; set; }
        string StaffCode { get; set; }
        double MinsTimetabled { get; set; }
    }
}
