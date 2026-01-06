using System.Collections.Generic;
using System.Threading.Tasks;
using DAL;
using Entities;
using Services.IServices;

namespace Services.Services
{
    public class EmployeeService : IEmployeeService
    {
        // CREATE
        public async Task<bool> AddEmployeeAsync(EmployeeModel employee)
        {
            return await EmployeeDAL.AddEmployeeAsync(employee);
        }

        // READ ALL
        public async Task<List<EmployeeModel>> GetAllEmployeesAsync()
        {
            return await EmployeeDAL.GetAllEmployeesAsync();
        }

        // READ BY ID
        public async Task<EmployeeModel?> GetEmployeeByIdAsync(int employeeId)
        {
            return await EmployeeDAL.GetEmployeeByIdAsync(employeeId);
        }

        // UPDATE
        public async Task<bool> UpdateEmployeeAsync(EmployeeModel employee)
        {
            return await EmployeeDAL.UpdateEmployeeAsync(employee);
        }

        // DELETE
        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            return await EmployeeDAL.DeleteEmployeeAsync(employeeId);
        }
    }
}
