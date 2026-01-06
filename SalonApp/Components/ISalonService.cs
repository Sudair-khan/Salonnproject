using Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.IServices
{
    public interface ISalonService
    {
        // CREATE
        Task<bool> AddSalonAsync(SalonModel salon);

        // READ ALL
        Task<List<SalonModel>> GetAllSalonsAsync();

        // READ BY ID
        Task<SalonModel?> GetSalonByIdAsync(int salonId);

        // UPDATE
        Task<bool> UpdateSalonAsync(SalonModel salon);

        // DELETE
        Task<bool> DeleteSalonAsync(int salonId);
    }
}
