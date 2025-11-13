using BasicApi.Dto;

namespace BasicApi.IRepository
{
    public interface IEmployeeServices
    {
        Task<IEnumerable<EmployeeDto>> GetEmployees(string search = null, string orderBy = "Id", string sortBy = "Asc", int pageSize = 10, int pageNumber = 1);
        Task<EmployeeDto> GetEmployee(int id);
        Task<int> CreateEmployee(EmployeeDto model);
        Task<int> UpdateEmployee(int id, EmployeeDto model);
        Task<int> DeleteEmployee(int id);
    }
}
