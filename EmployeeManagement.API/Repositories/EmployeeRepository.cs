using EmployeeManagement.API.Data;
using EmployeeManagement.API.Models;
using MongoDB.Driver;

namespace EmployeeManagement.API.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IMongoCollection<Employee> _employees;
        public EmployeeRepository(MongoDbContext context)
        {
            _employees = context.Database.GetCollection<Employee>("Employees");    
        }
        public async Task<List<Employee>> GetAllAsync()
        {
            return await _employees.Find(_ => true).ToListAsync();
        }
        public async Task<Employee?> GetByIdAsync(string id)
        {
            return await _employees.Find(x => x.Id == id).FirstOrDefaultAsync();
        }
        public async Task CreateAsync(Employee employee)
        {
            await _employees.InsertOneAsync(employee);
        }
        public async Task UpdateAsync(string id, Employee employee)
        {
            employee.Id = id;
            await _employees.ReplaceOneAsync(x => x.Id == id, employee);
        }
        public async Task DeleteAsync(string id)
        {
            await _employees.DeleteOneAsync(x => x.Id == id);
        }
    }
}
