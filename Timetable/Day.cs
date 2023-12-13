using System;
using System.Linq;

namespace Timetable
{
    public class Day
    { 
        public Period[] Periods { get; set; }
        public DayOfWeek DayName { get; set; }

        public Day(int noPeriods, DayOfWeek dayName)
        {
            DayName = dayName;
            Periods = new Period[noPeriods];
            int p = 1;
            for (int i = 0; i < noPeriods; i++)
            {
                Periods[i] = new Period(p, this);
                p++;
            }
        }

        public Day(DateTime dayStartTime, DateTime dayEndTime, DayOfWeek dayName, int periodDurationMins)
        {
            var timeDiff = dayEndTime.Subtract(dayStartTime);
            var noSlots = (int)timeDiff.TotalMinutes / periodDurationMins;
            Periods = new Period[noSlots];
            DayName = dayName;

            for (int i = 0; i < noSlots; i++)
            {
                Periods[i] = new Period(i, dayStartTime, this, periodDurationMins);
                dayStartTime = dayStartTime.Add(new TimeSpan(0, periodDurationMins, 0));      //add 30 minutes
            }

        }

    }
}