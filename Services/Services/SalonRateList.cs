using DAL;
using Entities;
using Services.IServices;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.Services
{
    public class SalonRateListService : ISalonRateList
    {
        // -------------------------------
        // CREATE
        // -------------------------------
        public async Task<bool> AddSalonRateAsync(SalonRateListModel rate)
        {
            return await SalonRateListDAL.AddSalonRateAsync(rate);
        }

        // -------------------------------
        // READ - All rates
        // -------------------------------
        public async Task<List<SalonRateListModel>> GetAllRatesAsync()
        {
            return await SalonRateListDAL.GetAllRatesAsync();
        }

        // -------------------------------
        // READ - By salon/category
        // -------------------------------
        public async Task<List<SalonRateListModel>> GetSalonRatesBySalonIdAsync(int salonId)
        {
            var allRates = await SalonRateListDAL.GetAllRatesAsync();
            // Assuming CategoryId represents salonId; adjust as needed
            return allRates.FindAll(r => r.CategoryId == salonId);
        }

        // -------------------------------
        // READ - Single rate by ID
        // -------------------------------
        public async Task<SalonRateListModel?> GetSalonRateByIdAsync(int rateId)
        {
            return await SalonRateListDAL.GetSalonRateByIdAsync(rateId);
        }

        // -------------------------------
        // UPDATE
        // -------------------------------
        public async Task<bool> UpdateSalonRateAsync(SalonRateListModel rate)
        {
            return await SalonRateListDAL.UpdateSalonRateAsync(rate);
        }

        // -------------------------------
        // DELETE
        // -------------------------------
        public async Task<bool> DeleteSalonRateAsync(int rateId)
        {
            return await SalonRateListDAL.DeleteSalonRateAsync(rateId);
        }
    }
}
