using System;
using Timetable.Interfaces;

namespace Timetable
{
    public class Period
    {
        private readonly int _periodNo;
        private readonly Day _day;
        private readonly DateTime _startTime;
        private readonly int _durationMins;
        private ITimetableItem _item;
        private int _linkedItemId;
        public int LinkedItemId => _linkedItemId;
        public PeriodStatus Status { get; set; }


        public DateTime EndTime => _startTime.Add(new TimeSpan(0, _durationMins, 0));

        private Period _nextPeriod => PeriodNo < _day.Periods.Length -1 ? _day.Periods[PeriodNo + 1] : null;

        /// <summary>
        /// Set next period to busy if event start time is later then period end time.
        /// </summary>
        /// <returns></returns>
        private void HideNextPeriod(DateTime itemEndTime, int itemId)
        {
            if (itemEndTime.TimeOfDay <= EndTime.TimeOfDay) return;
            if (_nextPeriod == null) return;
            _nextPeriod.Status = PeriodStatus.EventContinued;
            _nextPeriod._linkedItemId = itemId;
            _nextPeriod.HideNextPeriod(itemEndTime, itemId);
        }

        public void ResetItem()
        {
            _item = null;
            Status = PeriodStatus.Free;
        }

        public ITimetableItem Item
        {
            get { return _item; }
            set
            {
                _item = value;
                Status = PeriodStatus.Event;
                _item.CellsToUse = (int)Math.Ceiling((double)value.DurationMins / _durationMins);

                if (value.DurationMins > _durationMins)
                {
                    HideNextPeriod(_item.EndTime, _item.TimeTableItemId);
                }
            }
        }

        public Period(int periodNo, Day day)
        {
            _periodNo = periodNo;
            _day = day;
        }

        public Period(int periodNo, DateTime startTime, Day day, int durationMins)
        {
            _day = day;
            _startTime = startTime;
            _periodNo = periodNo;
            _durationMins = durationMins;
        }

        public DateTime StartTime => _startTime;

        public int PeriodNo => _periodNo;
        public Day Day => _day;
        public string PeriodId => _day.DayName + _periodNo.ToString();
        public String PrintTime => _startTime.ToString("HH:mm");

        public TimetableItem Register { get; set; }

    }
}