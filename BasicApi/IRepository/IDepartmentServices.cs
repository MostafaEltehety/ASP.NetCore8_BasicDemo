using BasicApi.Dto;
using BasicApi.Models;
using Core.Common;

namespace BasicApi.IRepository
{
    public interface IDepartmentServices
    {
        Task<ApiResponse<IEnumerable<DepartmentDto>>> GetDeparments(string search = null, string orderBy = "asc", string sortBy = "Id", int pageSize = 10, int pageNumber = 1);
        Task<ApiResponse<DepartmentDto>> GetDeparment(int id);
        /// <summary>
        /// Creates a new department and returns the identifier of the created department.
        /// </summary>
        Task<ApiResponse<int>> CreateDepartment(DepartmentDto department);
        Task<ApiResponse<bool>> UpdateDepartment(int id, DepartmentDto department);
        Task<ApiResponse<Department>> DeleteDepartment(int id);
    }
}
