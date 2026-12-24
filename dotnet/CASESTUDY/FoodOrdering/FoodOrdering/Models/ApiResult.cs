namespace FoodOrdering.Models
{
    public class ApiResult<T>
    {
        public string Status { get; set; } = string.Empty;
        public T? Data { get; set; }
        public string? Error { get; set; }
    }
}