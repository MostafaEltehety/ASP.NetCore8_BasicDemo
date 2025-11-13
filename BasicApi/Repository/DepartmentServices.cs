using BasicApi.Dto;
using BasicApi.IRepository;
using BasicApi.Models;
using Core.Common;
using Microsoft.EntityFrameworkCore;

namespace BasicApi.Repository
{
    public class DepartmentServices : IDepartmentServices
    {
        private readonly DemoDbContext _context;

        public DepartmentServices(DemoDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<int>> CreateDepartment(DepartmentDto department)
        {
            try
            {
                Department model = new()
                {
                    Description = department.Description,
                    Name = department.Name,
                };
                _context.Departments.Add(model);
                await _context.SaveChangesAsync();
                return ApiResponse<int>.SuccessResponse(model.Id, "Department added successfully");
            }
            catch (Exception ex)
            {
                {
                    return ApiResponse<int>.FailResponse("An unexpected error occurred. Please try again." + "\n" + ex.Message);
                }
            }
        }
        public async Task<ApiResponse<Department>> DeleteDepartment(int id)
        {
            try
            {
                var department = await _context.Departments.FindAsync(id);
                if (department == null)
                    return ApiResponse<Department>.FailResponse("Department not found");
                _context.Remove(department);
                await _context.SaveChangesAsync();
                return ApiResponse<Department>.SuccessResponse(department, "Department deleted successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<Department>.FailResponse("An unexpected error occurred. Please try again." + "\n" + ex.Message);
            }
        }

        public async Task<ApiResponse<DepartmentDto>> GetDeparment(int id)
        {
            try
            {
                var department = await _context.Departments.Where(dpt => dpt.Id == id).Select(d => new DepartmentDto()
                {
                    Description = d.Description,
                    Name = d.Name,
                    Id = d.Id,
                }).FirstOrDefaultAsync();
                if (department == null)
                    return ApiResponse<DepartmentDto>.FailResponse("Department not found");
                return ApiResponse<DepartmentDto>.SuccessResponse(department, "");
            }
            catch (Exception ex)
            {
                return ApiResponse<DepartmentDto>.FailResponse("An unexpected error occurred. Please try again." + "\n" + ex.Message);
            }
        }

        public async Task<ApiResponse<IEnumerable<DepartmentDto>>> GetDeparments(string search = null, string orderBy = "asc", string sortBy = "Id", int pageSize = 10, int pageNumber = 1)
        {
            try
            {
                var query = _context.Departments.AsQueryable();
                query = query.ApplySearch(search, nameof(Department.Name), nameof(Department.Description));
                query = query.ApplySort(sortBy, orderBy);
                var data = await query.ToPagedResponse(pageNumber, pageSize);
                var items = data.Data.Select(d => new DepartmentDto() { Description = d.Description, Name = d.Name, Id = d.Id }).ToList();
                return new ApiResponse<IEnumerable<DepartmentDto>>()
                {
                    Data = items,
                    Message = data.Message,
                    PageNumber = data.PageNumber,
                    PageSize = data.PageSize,
                    Success = data.Success,
                    TotalPages = data.TotalPages,
                    TotalRecords = data.TotalRecords
                };
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<DepartmentDto>>.FailResponse("An unexpected error occurred. Please try again." + "\n" + ex.Message);
            }
        }

        public async Task<ApiResponse<bool>> UpdateDepartment(int id, DepartmentDto department)
        {
            try
            {
                var oldDepartment = await _context.Departments.FindAsync(id);
                if (oldDepartment == null)
                    return ApiResponse<bool>.FailResponse("Department not found");
                oldDepartment.Description = department.Description;
                oldDepartment.Name = department.Name;
                _context.Entry(oldDepartment).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return ApiResponse<bool>.SuccessResponse(true, "Department updated successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.FailResponse("An unexpected error occurred. Please try again." + "\n" + ex.Message);
            }
        }
    }
}
