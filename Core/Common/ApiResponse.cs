using System.Text.Json.Serialization;

namespace Core.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; } = true;
        public string Message { get; set; }
        public T Data { get; set; }
        // ✅ إخفاء القيم null من الـ JSON تلقائيًا
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? PageNumber { get; set; } = 1;

        private int? _pageSize = 10;
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? PageSize { get => _pageSize; set => _pageSize = value > 100 ? 100 : value; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? TotalRecords { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? TotalPages { get; set; }

        public static ApiResponse<T> SuccessResponse(T data, string message = null, int? pageNumber = null, int? pageSize = null, int? totalRecords = null)
        {
            int? totalPages = null;
            if (pageSize.HasValue && totalRecords.HasValue)
                totalPages = (int)Math.Ceiling(totalRecords.Value / (double)pageSize.Value);
            return new ApiResponse<T>
            {
                Success = true,
                Message = message ?? "Operation completed successfully",
                Data = data,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages,
                TotalRecords = totalRecords
            };
        }
        public static ApiResponse<T> SuccessResponse(T data, string message)
        {

            return new ApiResponse<T>
            {
                Success = true,
                Message = message ?? "Operation completed successfully",
                Data = data,
                PageNumber = null,
                PageSize = null,
                TotalRecords = null,
                TotalPages = null
            };
        }
        public static ApiResponse<T> FailResponse(string message)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default,
                PageNumber = null,
                PageSize = null,
                TotalRecords = null,
                TotalPages = null
            };
        }
    }
}