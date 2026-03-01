using System;

namespace FitnessClub.DAL.Entities
{
    public class Membership
    {
        public int Id { get; set; }
        public bool IsNetwork { get; set; }  // True for network-wide
        public DateTime ExpiryDate { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public int? HomeLocationId { get; set; }  // Null for network
        public ClubLocation HomeLocation { get; set; }
    }
}