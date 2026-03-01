using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;

namespace FitnessClub.BLL.Services
{
    public interface IMembershipService
    {
        Task PurchaseMembershipAsync(MembershipDto membershipDto);  // Handles purchase logic
        Task<bool> ValidateMembershipForVisitAsync(int clientId, int locationId);
    }
}