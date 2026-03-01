using System;

namespace FitnessClub.DAL.Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public DateTime ReservationTime { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public int ScheduleId { get; set; }
        public ClassSchedule Schedule { get; set; }
    }
}