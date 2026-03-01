using System.Collections.Generic;
using System.Linq;
using FitnessClub.BLL.Dtos;
using FitnessClub.DAL.Entities;

namespace FitnessClub.BLL.Mappers
{
    public static class EntityToDtoMapper
    {
        // Manual mapping methods (for isolation, no AutoMapper)
        public static ClientDto MapToClientDto(Client entity)
        {
            if (entity == null) return null;
            return new ClientDto { Id = entity.Id, Name = entity.Name };
        }

        public static IEnumerable<ClientDto> MapToClientDtos(IEnumerable<Client> entities)
        {
            return entities.Select(MapToClientDto);
        }

        public static Client MapToClient(ClientDto dto)
        {
            return new Client { Id = dto.Id, Name = dto.Name };
        }

        public static ClubLocationDto MapToClubLocationDto(ClubLocation entity)
        {
            if (entity == null) return null;
            return new ClubLocationDto 
            { 
                Id = entity.Id, 
                Address = entity.Address, 
                City = entity.City 
            };
        }

        public static IEnumerable<ClubLocationDto> MapToClubLocationDtos(IEnumerable<ClubLocation> entities)
        {
            return entities.Select(MapToClubLocationDto);
        }

        public static ClubLocation MapToClubLocation(ClubLocationDto dto)
        {
            return new ClubLocation 
            { 
                Id = dto.Id, 
                Address = dto.Address, 
                City = dto.City 
            };
        }

        public static MembershipDto MapToMembershipDto(Membership entity)
        {
            if (entity == null) return null;
            return new MembershipDto { Id = entity.Id, IsNetwork = entity.IsNetwork, ExpiryDate = entity.ExpiryDate, ClientId = entity.ClientId, HomeLocationId = entity.HomeLocationId };
        }

        public static Membership MapToMembership(MembershipDto dto)
        {
            return new Membership { Id = dto.Id, IsNetwork = dto.IsNetwork, ExpiryDate = dto.ExpiryDate, ClientId = dto.ClientId, HomeLocationId = dto.HomeLocationId };
        }

        public static VisitDto MapToVisitDto(Visit entity)
        {
            if (entity == null) return null;
            return new VisitDto { Id = entity.Id, VisitTime = entity.VisitTime, IsOneTime = entity.IsOneTime, ClientId = entity.ClientId, ScheduleId = entity.ScheduleId };
        }

        public static Visit MapToVisit(VisitDto dto)
        {
            return new Visit { Id = dto.Id, VisitTime = dto.VisitTime, IsOneTime = dto.IsOneTime, ClientId = dto.ClientId, ScheduleId = dto.ScheduleId };
        }

        public static ClassScheduleDto MapToClassScheduleDto(ClassSchedule entity)
        {
            if (entity == null) return null;
            return new ClassScheduleDto
            {
                Id = entity.Id,
                ClassType = entity.ClassType,
                StartTime = entity.StartTime,
                DurationMinutes = entity.DurationMinutes,
                LocationId = entity.LocationId
            };
        }

        public static IEnumerable<ClassScheduleDto> MapToClassScheduleDtos(IEnumerable<ClassSchedule> entities)
        {
            return entities.Select(MapToClassScheduleDto);
        }

        public static ClassSchedule MapToClassSchedule(ClassScheduleDto dto)
        {
            return new ClassSchedule
            {
                Id = dto.Id,
                ClassType = dto.ClassType,
                StartTime = dto.StartTime,
                DurationMinutes = dto.DurationMinutes,
                LocationId = dto.LocationId
            };
        }

        public static ReservationDto MapToReservationDto(Reservation entity)
        {
            if (entity == null) return null;
            return new ReservationDto { Id = entity.Id, ReservationTime = entity.ReservationTime, ClientId = entity.ClientId, ScheduleId = entity.ScheduleId };
        }

        public static Reservation MapToReservation(ReservationDto dto)
        {
            return new Reservation { Id = dto.Id, ReservationTime = dto.ReservationTime, ClientId = dto.ClientId, ScheduleId = dto.ScheduleId };
        }
    }
}