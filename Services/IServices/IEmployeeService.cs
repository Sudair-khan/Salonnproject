using System.Collections.Generic;
using System.Threading.Tasks;
using Entities;

namespace Services.IServices
{
    public interface IEmployeeService
    {
        // CREATE
        Task<bool> AddEmployeeAsync(EmployeeModel employee);

        // READ ALL
        Task<List<EmployeeModel>> GetAllEmployeesAsync();

        // READ BY ID
        Task<EmployeeModel?> GetEmployeeByIdAsync(int employeeId);

        // UPDATE
        Task<bool> UpdateEmployeeAsync(EmployeeModel employee);

        // DELETE
        Task<bool> DeleteEmployeeAsync(int employeeId);
    }
}
