using System;

namespace FitnessClub.DAL.Entities
{
    public class Visit
    {
        public int Id { get; set; }
        public DateTime VisitTime { get; set; }
        public bool IsOneTime { get; set; }  // True if paid one-time
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public int ScheduleId { get; set; }
        public ClassSchedule Schedule { get; set; }
    }
}