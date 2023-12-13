using System;
using System.Collections.Generic;
using System.Linq;
using Timetable.Interfaces;

namespace Timetable
{
    class Program
    {
        static void Main(string[] args)
        {
            var room = new Room { RoomId = 1, RoomNumber = "SVIN" };
            var staff = new Teacher { TeacherId = 10, StaffCode = "MCO" };

            var eventStartTime = new DateTime(1, 1, 1, 10, 0, 0);
            var eventDuration = 90;

            var event2StartTime = new DateTime(1, 1, 1, 15, 30, 0);
            var event2Duration = 120;

            var itemList = new List<ITimetableItem>();
            var timetableItem = new TimetableItem(eventStartTime, eventDuration, staff, room) { TimeTableItemId = 999, Day = DayOfWeek.Monday };
            var timetableItem2 = new TimetableItem(event2StartTime, event2Duration, staff, room) { TimeTableItemId = 666, Day = DayOfWeek.Thursday };

            timetableItem.RenderHtmlFor(TimetableFor.Staff);

            itemList.Add(timetableItem);
            itemList.Add(timetableItem2);

            DateTime dayStartTime = new DateTime(0);
            DateTime dayEndTime = new DateTime(0);

            dayStartTime = dayStartTime.Add(new TimeSpan(9, 0, 0));
            dayEndTime = dayEndTime.Add(new TimeSpan(16, 0, 0));

            var timetable = new Timetable(dayStartTime, dayEndTime, itemList, 15, TimetableFor.Staff);
            Console.WriteLine(timetable.RenderTableTimesTop("MCO"));
            Console.ReadLine();

        }
    }
}

