using Timetable.Interfaces;

namespace Timetable
{
    public class StudentGroup : IStudentGroup
    {
        public int StudentGroupId { get; set; }
        public string StudentGroupCode { get; set; }

        public int TtgpIsn { get; set; }
    }
}