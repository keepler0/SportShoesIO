namespace SportShoes.Services.Common
{
    public class Result<T> where T : class
    {
        public T? Value { get; set; }
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public List<string> Errors { get; set; } = [];

        private Result(bool isSuccess, List<string> errors, T? value = null)
        {
            IsSuccess = isSuccess;
            Errors = errors;
            Value = value;
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(true, [], value);
        }
        public static Result<T> Failure(List<string> errors)
        {
            return new Result<T>(false, errors);
        }
        public static Result<T> Failure(string error)
        {
            return new Result<T>(false, [error]);
        }
    }
}
