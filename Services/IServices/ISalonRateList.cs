using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;

namespace Services.IServices
{
    public interface ISalonRateList
    {
        // CREATE
        Task<bool> AddSalonRateAsync(SalonRateListModel rate);

        // READ
        Task<List<SalonRateListModel>> GetSalonRatesBySalonIdAsync(int salonId);
        Task<SalonRateListModel?> GetSalonRateByIdAsync(int rateId);

        // UPDATE
        Task<bool> UpdateSalonRateAsync(SalonRateListModel rate);

        // DELETE
        Task<bool> DeleteSalonRateAsync(int rateId);
        Task<List<SalonRateListModel>> GetAllRatesAsync();
    }
}
