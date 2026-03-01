using System;

namespace FitnessClub.DAL.Entities
{
    public class ClassSchedule
    {
        public int Id { get; set; }
        public string ClassType { get; set; }  // e.g., Yoga, Gym
        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }
        public int LocationId { get; set; }
        public ClubLocation Location { get; set; }
    }
}