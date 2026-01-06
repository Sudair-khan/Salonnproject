using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;

namespace Services.IServices
{
    public interface ISalon
    {
        Task<bool> AddSalonServiceAsync(SalonServiceModel service);
       
    }
}
