using BasicApi.Dto;
using BasicApi.IRepository;
using BasicApi.Models;

namespace BasicApi.Repository
{
    public class EmployeeServices : IEmployeeServices
    {
        private readonly DemoDbContext _context;

        public EmployeeServices(DemoDbContext context)
        {
            _context = context;
        }

        public Task<int> CreateEmployee(EmployeeDto model)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteEmployee(int id)
        {
            throw new NotImplementedException();
        }

        public Task<EmployeeDto> GetEmployee(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<EmployeeDto>> GetEmployees(string search = null, string orderBy = "Id", string sortBy = "Asc", int pageSize = 10, int pageNumber = 1)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateEmployee(int id, EmployeeDto model)
        {
            throw new NotImplementedException();
        }
    }
}
