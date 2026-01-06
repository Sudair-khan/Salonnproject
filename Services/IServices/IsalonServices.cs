using Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.IServices
{
    public interface ISalonServices  // SINGULAR
    {
        Task<bool> AddSalonAsync(SalonModel salon);
        Task<List<SalonModel>> GetAllSalonsAsync();
        Task<SalonModel?> GetSalonByIdAsync(int salonId);
        Task<bool> UpdateSalonAsync(SalonModel salon);
        Task<bool> DeleteSalonAsync(int salonId);
    }
}