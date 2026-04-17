namespace MarketHome.Contracts.DTOs.Response
{
    public class ResponseDTO<T>
    {

        public bool Success { get; init; }
        public string? Message { get; init; }
        public T? Data { get; init; }
        public IReadOnlyList<ErrorDto>? Errors { get; init; }

        public static ResponseDTO<T> Ok(string? message, T? data)
            => new()
            {
                Success = true,
                Data = data,
                Message = message
            };

        public static ResponseDTO<T> Fail(
            string message,
            IReadOnlyList<ErrorDto>? errors = null)
            => new()
            {
                Success = false,
                Message = message,
                Errors = errors,
                Data = default(T)
            };

        public static ResponseDTO<T> Ok(string? message)
            => new()
            {
                Success = true,
                Message = message
            };
    }
}
