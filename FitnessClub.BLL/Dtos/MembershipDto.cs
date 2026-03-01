using System;

namespace FitnessClub.BLL.Dtos
{
    public class MembershipDto
    {
        public int Id { get; set; }
        public bool IsNetwork { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int ClientId { get; set; }
        public int? HomeLocationId { get; set; }
    }
}