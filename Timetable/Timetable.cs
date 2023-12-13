using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Timetable.Interfaces;

namespace Timetable
{
    public class Timetable : ITimetable
    {
        readonly Day[]  _days;
        readonly int _noPeriods;
        private List<ITimetableItem> _timetableItems;
        private readonly TimetableFor _timetableFor;
        
        public Timetable(int noPeriods, TimetableFor timetableFor = TimetableFor.Room)
        {
            _timetableFor = timetableFor;
            _noPeriods = noPeriods;
            var days = Enum.GetNames(typeof(DayOfWeek));
            var weekDays = new ArraySegment<string>(days, 1, 5).ToArray();
            _days = new Day[weekDays.Length];
            for (int i = 0; i < weekDays.Length; i++)
            {
                _days[i] = new Day(noPeriods, Enum.Parse<DayOfWeek>(days[i]));
            }
        }

        public Timetable(DateTime dayStartTime, DateTime dayEndTime, int periodDurationMins = 30, TimetableFor timetableFor = TimetableFor.Room)
        {
            _timetableFor = timetableFor;
            var days = Enum.GetNames(typeof(DayOfWeek));
            var weekDays = new ArraySegment<string>(days, 1, 5).ToArray();
            _noPeriods = (int)(dayEndTime - dayStartTime).TotalMinutes / periodDurationMins;
            _days = new Day[weekDays.Length];
            for (int i = 0; i < weekDays.Length; i++)
            {
                _days[i] = new Day(dayStartTime, dayEndTime, Enum.Parse<DayOfWeek>(weekDays[i]), periodDurationMins);
            }
        }

        public Timetable(DateTime dayStartTime, DateTime dayEndTime, List<ITimetableItem> items, int periodDurationMins = 30, TimetableFor timetableFor = TimetableFor.Room) : this(dayStartTime, dayEndTime, periodDurationMins, timetableFor)
        {
            _timetableItems = items;
        }

        //public void ClearPeriods()
        //{
        //    foreach (var day in _days)
        //    foreach (var period in day.Periods)
        //    {
        //        period.ResetTimetableItem();

        //    }
        //}

        public void AssignItems(string timetableId)
        {
            if (_timetableItems == null)
                return;
            foreach (var item in _timetableItems.Where(tti => tti.Teacher.StaffCode == timetableId || tti.Room.RoomNumber == timetableId).ToList())
                {
                var periodToAssign = _days.Where(d => d.DayName == item.Day).Single().Periods.Where(p => TimeSpan.Compare(p.StartTime.TimeOfDay, item.StartTime.TimeOfDay) == 0).Single();
                periodToAssign.Item = item;
             }
        }

        public void PrintTimetablePeriods()
        {
            foreach (var day in _days)
            {
                Console.Write(day.DayName.ToString());
                for (int i = 0; i < day.Periods.Length; i++)
                {
                    Console.Write($"  {day.Periods[i]?.PeriodId}");                    
                }
                Console.WriteLine();
            }
        }

        public void PrintTimetableTimes()
        {
            foreach (var day in _days)
            {
                Console.Write(day.DayName.ToString());
                for (int i = 0; i < day.Periods.Length; i++)
                {
                    Console.Write($"  {day.Periods[i]?.PrintTime}");
                }
                Console.WriteLine();
            }
        }

        public void RenderTableTimesLeft()
        {
            StringBuilder table = new StringBuilder();
            table.Append("<table id=\"timetable\" class=\"table\">");
            table.AppendLine("<thead>");
            table.AppendLine("<tr>");
            table.AppendLine("<th></th>");
            foreach (var day in _days)
            {
                table.AppendLine($"<th>{day.DayName}</th>");
                
            }
            table.AppendLine("</tr></thead><tbody>");
            foreach(var period in _days.First().Periods)
            {
                
                table.AppendLine("<tr>");
                table.Append($"<td>{(period.StartTime.Minute == 0 ? period.PrintTime : string.Empty)}</td>");
                foreach (var day in _days)
                {
                    Period currentPeriod = day.Periods.Where(p => p.PeriodNo == period.PeriodNo).Single();
                    table.Append($"<td class=\"timeTableCell\"><div id=\"{currentPeriod.PeriodId}\"><p></p><p></p></div>");    
                }
                table.Append("</tr>");

            };
            table.Append("</tbody></table>");
            
            Console.WriteLine(table);
        }

        public string RenderTableTimesTop(string tableId)
        {
            ClearPeriods();
            AssignItems(tableId);

            StringBuilder table = new StringBuilder();
            table.Append($"<table id=\"{tableId}\" class=\"timetable table\">");
            // old one uses timetable id, but this won't work with multiple timetables on a page!
            //table.Append("<table id=\"timetable\" class=\" table\">");
            table.AppendLine("<thead>");
            table.AppendLine("<tr>");
            table.AppendLine("<th></th>");
            foreach (var period in _days.First().Periods)
            {
                table.Append($"<th {(period.StartTime.Minute == 0 ? "class=\"tableHeader border border-dark\" colspan=\"" + 60 / (period.EndTime - period.StartTime).Minutes + "\"" : "class=\"tableHeaderEmpty\"")}>{(period.StartTime.Minute == 0 ? period.PrintTime : string.Empty)}</th>");
            };
            table.AppendLine("</tr></thead><tbody>");
            // Footer row to with no height to force size of merged cells
            table.AppendLine("<tr class=\"footerRow\">");
            table.AppendLine($"<td class=\"ttDayCol\"></td>");

            foreach (var p in _days.First().Periods)
            {
                table.AppendLine($"<td><div class=\"timetableSpace\"></div></td>");
            }
            table.AppendLine("</tr>");
            foreach (var day in _days)
            {
                table.AppendLine("<tr>");
                table.AppendLine($"<td class=\"ttDayCol\">{day.DayName}</td>");
                foreach (var period in day.Periods)
                {
                    table.Append($"<td {(period.Item?.CellsToUse > 1 ? "colspan=\"" + period.Item?.CellsToUse + "\"" : String.Empty)} " + 
                                 (period.LinkedItemId > 0 ? $"data-ttId=\"{period.LinkedItemId}\"" : String.Empty) + 
                                 $"class=\"timeTableCell border border-dark {(period.Status == PeriodStatus.EventContinued ? "timetableItemContinued" : String.Empty)}\">");
                    switch (period.Status)
                    {
                        
                        case PeriodStatus.Event:
                            table.Append($"{period.Item.RenderHtmlFor(_timetableFor)}");
                            break;
                        case PeriodStatus.EventContinued:
                            break;
                        default:
                            table.Append($"<div class=\"timetableEmpty \" data-day=\"{period.Day.DayName}\" data-time=\"{period.StartTime.ToString("HH:mm")}\" data-endTime=\"{period.EndTime.ToString("HH:mm")}\" id=\"{period.PeriodId}\"></div>");
                            break;
                    }

                    if (period.Status == PeriodStatus.Free)
                        
                    table.Append("</td>");
                    
                }
            
                table.Append("</tr>");

            };
            
            table.Append("</tbody></table>");

            return (table.ToString());
        }

        private void ClearPeriods()
        {
            foreach (var day in _days)
            foreach (var period in day.Periods)
            {
                period.ResetItem();
            }
        }
    }
}
