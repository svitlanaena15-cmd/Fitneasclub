using System;

namespace FitnessClub.BLL.Dtos
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public DateTime ReservationTime { get; set; }
        public int ClientId { get; set; }
        public int ScheduleId { get; set; }
    }
}