using System;
using System.Text;
using Timetable.Interfaces;

namespace Timetable
{
    public class TimetableItem : ITimetableItem
    {
        public int TimeTableItemId { get; set; }
        public DayOfWeek Day { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DurationMins { get; set; }
        public Period Period { get; set; }
        public IStudentGroup StudentGroup { get; set; }
        public ITeacher Teacher { get; set; }
        public IRoom Room { get; set; }
        public int CellsToUse { get; set; }


        public TimetableItem(DateTime startTime, DateTime endTime)
        {
            StartTime = startTime;
            EndTime = endTime;

            DurationMins = (int)(EndTime - StartTime).TotalMinutes;
        }

        public TimetableItem(DateTime startTime, DateTime endTime, ITeacher teacher, IRoom room) : this(startTime, endTime)
        {
            Teacher = teacher;
            Room = room;
        }

        public TimetableItem(DateTime startTime, DateTime endTime, ITeacher teacher, IRoom room, IStudentGroup studentGroup) : this(startTime, endTime, teacher, room)
        {
            StudentGroup = studentGroup;
        }

        public TimetableItem(DateTime startTime, int durationMins)
        {
            StartTime = startTime;
            DurationMins = durationMins;

            EndTime = StartTime.Add(new TimeSpan(0, durationMins, 0));
        }

        public TimetableItem(DateTime startTime, int durationMins, ITeacher teacher, IRoom room) : this(startTime, durationMins)
        {
            Teacher = teacher;
            Room = room;
        }

        public TimetableItem(DateTime startTime, int durationMins, ITeacher teacher, IRoom room, IStudentGroup studentGroup) : this(startTime, durationMins, teacher, room)
        {
            StudentGroup = studentGroup;
        }

        public string RenderHtmlFor(TimetableFor timetableFor)
        {
            var item = new StringBuilder();
            item.Append($"<div data-day=\"{Day.ToString()}\" data-ttgpIsn=\"{StudentGroup?.TtgpIsn}\" data-ttId=\"{TimeTableItemId}\" data-time=\"{StartTime.ToString("HH:mm")}\" class=\"text-center timetableItem\">");
            item.AppendLine($"<p data-group=\"{StudentGroup?.StudentGroupCode}\">{StudentGroup?.StudentGroupCode ?? "No group"}</p>");
            if (timetableFor == TimetableFor.Staff)
                item.AppendLine($"<p>{Room?.RoomNumber ?? "No room"}</p>");
            else
                item.AppendLine($"<p>{Teacher?.StaffCode ?? "No teacher"}</p>");
            item.AppendLine("</div>");

            return item.ToString();
        }

    }
}