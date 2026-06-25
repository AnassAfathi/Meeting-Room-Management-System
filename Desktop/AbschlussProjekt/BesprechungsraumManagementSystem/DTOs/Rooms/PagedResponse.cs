namespace BesprechungsraumManagementSystem.DTOs.Rooms
{
    public class PagedResponse<T>
    {
        public string Message { get; set; } = string.Empty;
        public int Page { get; set; }
        public int Limit { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public List<T> Items { get; set; } = new();
    }
}
