using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;
using Services.IServices;

namespace Services.Services
{
    public class SalonService : ISalonServices  // SINGULAR
    {
        public Task<bool> AddSalonAsync(SalonModel salon)
        {
            return DAL.SalonDAL.AddSalonAsync(salon);
        }

        public Task<bool> DeleteSalonAsync(int salonId)
        {
            return DAL.SalonDAL.DeleteSalonAsync(salonId);
        }

        public Task<List<SalonModel>> GetAllSalonsAsync()
        {
            return DAL.SalonDAL.GetAllSalonsAsync();
        }

        public Task<SalonModel?> GetSalonByIdAsync(int salonId)
        {
            return DAL.SalonDAL.GetSalonByIdAsync(salonId);
        }

        public Task<bool> UpdateSalonAsync(SalonModel salon)
        {
            return DAL.SalonDAL.UpdateSalonAsync(salon);
        }
    }
}