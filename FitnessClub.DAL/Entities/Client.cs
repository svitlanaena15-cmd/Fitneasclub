using System;
using System.Collections.Generic;

namespace FitnessClub.DAL.Entities
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
        public ICollection<Visit> Visits { get; set; } = new List<Visit>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}