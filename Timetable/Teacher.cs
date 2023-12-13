using Timetable.Interfaces;

namespace Timetable
{
    public class Teacher : ITeacher
    {
        public int TeacherId { get; set; }
        public string StaffCode { get; set; }
        public double MinsTimetabled { get; set; }
    }
}