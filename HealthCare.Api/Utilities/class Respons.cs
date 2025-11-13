namespace HealthCare.Api.Utilities
{
    public class Response<T>
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public T? Data { get; private set; }

        public static Response<T> Success(T data, string message = "")
            => new Response<T> { IsSuccess = true, Data = data, Message = message };

        public static Response<T> Fail(string message)
            => new Response<T> { IsSuccess = false, Data = default, Message = message };
    }
}
