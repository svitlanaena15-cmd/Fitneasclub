using System;
namespace FitnessClub.BLL.Dtos
{
    public class ClassScheduleDto
    {
        public int Id { get; set; }
        public string ClassType { get; set; }
        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }
        public int LocationId { get; set; }
    }
}