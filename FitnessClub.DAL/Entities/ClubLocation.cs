using System;
using System.Collections.Generic;

namespace FitnessClub.DAL.Entities
{
    public class ClubLocation
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public ICollection<ClassSchedule> Schedules { get; set; } = new List<ClassSchedule>();
    }
}