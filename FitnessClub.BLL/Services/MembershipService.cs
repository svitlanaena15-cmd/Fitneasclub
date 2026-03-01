using System;
using System.Linq;
using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;
using FitnessClub.DAL.UnitOfWork;
using FitnessClub.BLL.Mappers;

namespace FitnessClub.BLL.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MembershipService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task PurchaseMembershipAsync(MembershipDto membershipDto)
        {
            var entity = EntityToDtoMapper.MapToMembership(membershipDto);
            await _unitOfWork.Memberships.AddAsync(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<bool> ValidateMembershipForVisitAsync(int clientId, int locationId)
        {
            var memberships = await _unitOfWork.Memberships.FindAsync(m => m.ClientId == clientId && m.ExpiryDate > DateTime.Now);
            return memberships.Any(m => m.IsNetwork || m.HomeLocationId == locationId);
        }
    }
}