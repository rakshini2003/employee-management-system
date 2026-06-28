using EmployeeManagement.API.Models;
using EmployeeManagement.API.Repositories;

namespace EmployeeManagement.API.Sevices
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<Employee>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
        public async Task<Employee?> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }
        public async Task CreateAsync(Employee employee)
        {
            await _repository.CreateAsync(employee);
        }
        public async Task UpdateAsync(string id, Employee employee)
        {
            employee.Id = id;
            await _repository.UpdateAsync(id, employee);
        }
        public async Task DeleteAsync(string id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
