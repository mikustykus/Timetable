using System;
using System.Collections.Generic;
using System.Text;

namespace Timetable.Interfaces
{
    public interface IStudentGroup
    {
       int StudentGroupId { get; set; }
       string StudentGroupCode { get; set; }

       int TtgpIsn { get; set; }
    }
}
