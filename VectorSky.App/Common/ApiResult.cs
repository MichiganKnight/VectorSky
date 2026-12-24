namespace VectorSky.App.Common
{
    public sealed class ApiResult<T>
    {
        private ApiResult(bool success, T? value, Error? error, int? statusCode, TimeSpan? retryAfter)
        {
            Success = success;
            Value = value;
            Error = error;
            StatusCode = statusCode;
            RetryAfter = retryAfter;
        }
        
        public bool Success { get; }
        public T? Value { get; }
        public Error? Error { get; }
        public int? StatusCode { get; }
        public TimeSpan? RetryAfter { get; }

        public static ApiResult<T> Ok(T value, int? statusCode = null)
        {
            return new ApiResult<T>(true, value, null, statusCode, null);
        }

        public static ApiResult<T> Fail(Error error, int? statusCode = null, TimeSpan? retryAfter = null)
        {
            return new ApiResult<T>(false, default, error, statusCode, retryAfter);
        }
    }
}