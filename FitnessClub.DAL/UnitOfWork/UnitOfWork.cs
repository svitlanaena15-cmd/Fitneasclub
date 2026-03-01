using System;
using System.Threading.Tasks;
using FitnessClub.DAL.Entities;
using FitnessClub.DAL.Repositories;

namespace FitnessClub.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FitnessDbContext _context;
        private bool _disposed = false;

        public IGenericRepository<Client> Clients { get; }
        public IGenericRepository<ClubLocation> Locations { get; }
        public IGenericRepository<Membership> Memberships { get; }
        public IGenericRepository<ClassSchedule> Schedules { get; }
        public IGenericRepository<Visit> Visits { get; }
        public IGenericRepository<Reservation> Reservations { get; }

        public UnitOfWork(FitnessDbContext context)
        {
            _context = context;
            Clients = new EfGenericRepository<Client>(context);
            Locations = new EfGenericRepository<ClubLocation>(context);
            Memberships = new EfGenericRepository<Membership>(context);
            Schedules = new EfGenericRepository<ClassSchedule>(context);
            Visits = new EfGenericRepository<Visit>(context);
            Reservations = new EfGenericRepository<Reservation>(context);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
                _disposed = true;
            }
        }
    }
}