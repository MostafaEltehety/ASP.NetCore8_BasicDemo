using BasicApi.Dto;
using BasicApi.IRepository;
using Core.Common;
using Microsoft.AspNetCore.Mvc;

namespace BasicApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentServices _services;

        public DepartmentsController(IDepartmentServices services)
        {
            _services = services;
        }
        [HttpPost("GetDeparmtents")]
        public async Task<IActionResult> GetDeparmtents(SearchParams param)
        {
            try
            {
                var response = await _services.GetDeparments(search: param.Search, orderBy: param.OrderBy, sortBy: param.SortBy, pageSize: param.PageSize.Value, pageNumber: param.PageNumber.Value);
                if (response.Success)
                    return Ok(response);
                else return BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [HttpGet("GetDeparmtent")]
        public async Task<IActionResult> GetDeparmtent(int id)
        {
            try
            {
                var response = await _services.GetDeparment(id);
                if (response.Success)
                    return Ok(response);
                else return BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [HttpPost("CreateDepartment")]
        public async Task<IActionResult> CreateDepartment(DepartmentDto model)
        {
            try
            {
                var response = await _services.CreateDepartment(model);
                if (response.Success)
                    return Ok(response);
                else return BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [HttpPut("UpdateDepartment")]
        public async Task<IActionResult> UpdateDepartment(int id, DepartmentDto model)
        {
            try
            {
                var response = await _services.UpdateDepartment(id, model);
                if (response.Success)
                    return Ok(response);
                else return BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [HttpDelete("DeleteDepartment")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                var response = await _services.DeleteDepartment(id);
                if (response.Success)
                    return Ok(response);
                else return BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}
