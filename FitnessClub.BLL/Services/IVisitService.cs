using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;

namespace FitnessClub.BLL.Services
{
    public interface IVisitService
    {
        Task RegisterVisitAsync(VisitDto visitDto);  // Checks conditions, reserves if needed
    }
}