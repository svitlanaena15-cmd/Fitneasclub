using System.Linq;
using System;
using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;
using FitnessClub.DAL.UnitOfWork;
using FitnessClub.BLL.Mappers;

namespace FitnessClub.BLL.Services
{
    public class VisitService : IVisitService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMembershipService _membershipService;
        private readonly IReservationService _reservationService;

        public VisitService(IUnitOfWork unitOfWork, IMembershipService membershipService, IReservationService reservationService)
        {
            _unitOfWork = unitOfWork;
            _membershipService = membershipService;
            _reservationService = reservationService;
        }

        public async Task RegisterVisitAsync(VisitDto visitDto)
        {
            var schedule = await _unitOfWork.Schedules.GetByIdAsync(visitDto.ScheduleId);
            if (schedule == null) throw new Exception("Schedule not found");

            bool hasValidMembership = await _membershipService.ValidateMembershipForVisitAsync(visitDto.ClientId, schedule.LocationId);
            bool needsReservation = visitDto.IsOneTime || !hasValidMembership;  // Or not on schedule, but simplified

            if (needsReservation)
            {
                // Check or create reservation
                var existingReservation = (await _unitOfWork.Reservations.FindAsync(r => r.ClientId == visitDto.ClientId && r.ScheduleId == visitDto.ScheduleId)).FirstOrDefault();
                if (existingReservation == null)
                {
                    throw new Exception("Reservation required but not found");
                }
            }

            var entity = EntityToDtoMapper.MapToVisit(visitDto);
            entity.VisitTime = DateTime.Now;
            await _unitOfWork.Visits.AddAsync(entity);
            await _unitOfWork.SaveAsync();
        }
    }
}