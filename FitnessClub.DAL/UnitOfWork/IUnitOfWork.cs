using System;
using System.Threading.Tasks;
using FitnessClub.DAL.Entities;
using FitnessClub.DAL.Repositories;

namespace FitnessClub.DAL.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Client> Clients { get; }
        IGenericRepository<ClubLocation> Locations { get; }
        IGenericRepository<Membership> Memberships { get; }
        IGenericRepository<ClassSchedule> Schedules { get; }
        IGenericRepository<Visit> Visits { get; }
        IGenericRepository<Reservation> Reservations { get; }
        Task<int> SaveAsync();
    }
}