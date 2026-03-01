using System;

namespace FitnessClub.BLL.Dtos
{
    public class VisitDto
    {
        public int Id { get; set; }
        public DateTime VisitTime { get; set; }
        public bool IsOneTime { get; set; }
        public int ClientId { get; set; }
        public int ScheduleId { get; set; }
    }
}