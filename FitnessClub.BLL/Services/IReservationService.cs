using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;

namespace FitnessClub.BLL.Services
{
    public interface IReservationService
    {
        Task MakeReservationAsync(ReservationDto reservationDto);
    }
}