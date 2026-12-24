namespace FoodOrdering.Models
{
    public static class ResultHelper
    {
        public static ApiResult<T> Success<T>(T data)
        {
            return new ApiResult<T>
            {
                Status = "success",
                Data = data,
                Error = null
            };
        }

        public static ApiResult<T> Failure<T>(string error)
        {
            return new ApiResult<T>
            {
                Status = "error",
                Data = default,
                Error = error
            };
        }
    }
}