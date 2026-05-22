namespace SportShoes.Services.Common
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public List<string> Errors { get; set; } = [];

        private Result(bool isSuccess, List<string> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public static Result Success()
        {
            return new Result(true, []);
        }
        public static Result Failure(List<string> errors)
        {
            return new Result(false, errors);
        }
        public static Result Failure(string error)
        {
            return new Result(false, [error]);
        }
    }
}
