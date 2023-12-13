using System;
using System.Collections.Generic;
using System.Text;

namespace Timetable.Interfaces
{
    public interface ITimetableItem
    {
        int TimeTableItemId { get; set; }
        DayOfWeek Day { get; set; }
        DateTime StartTime { get; set; }
        DateTime EndTime { get; set; }
        int DurationMins { get; set; }
        ITeacher Teacher { get; set; }
        IRoom Room { get; set; }
        int CellsToUse { get; set; }

        string RenderHtmlFor(TimetableFor timetableFor);
    }
}
