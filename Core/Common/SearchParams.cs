namespace Core.Common
{
    public class SearchParams
    {
        public int? PageNumber { get; set; } = 1;

        private int? _pageSize = 10;
        public int? PageSize { get => _pageSize; set => _pageSize = value > 100 ? 100 : value; }
        public int? TotalRecords { get; set; }
        public int? TotalPages { get; set; }
        public string Search { get; set; }
        public string SortBy { get; set; }
        public string OrderBy { get; set; }
    }
}
