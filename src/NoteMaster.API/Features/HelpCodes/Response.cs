using Microsoft.AspNetCore.Mvc;
using NoteMaster.API.Features.HelpCodes.Enum;

namespace NoteMaster.API.Features.HelpCodes
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public ResultType Type { get; set; }
        public List<string> Errors { get; }

        protected Result(bool isSuccess, List<string> errors, ResultType type)
        {
            Type = type;
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public static Result Success(ResultType type = ResultType.Ok) => new(true, [], type);
        public static Result Failure(List<string> errors, ResultType type) => new(false, errors, type);
    }

    public class Result<T> : Result
    {
        public T? Value { get; }

        protected Result(bool isSuccess, List<string> errors, T? value, ResultType type = ResultType.BadRequest)
            : base(isSuccess, errors, type)
        {
            Value = value;
        }

        public static Result<T> Success(T value) => new(true, [], value);
        public static new Result<T> Failure(List<string> error, ResultType type = ResultType.BadRequest) => new(false, error, default, type);


    }

    public static class ResultExtension
    {
        public static IActionResult ToActionResult<T>(this Result<T> result, ControllerBase controller)
        {
            if (result.IsSuccess)
                return controller.Ok(result.Value);

            return result.Type switch
            {
                ResultType.NotFound => controller.NotFound(new { result.Errors }),
                ResultType.BadRequest => controller.BadRequest(new { result.Errors }),
                ResultType.Unauthorized => controller.Unauthorized(new { result.Errors }),
                _ => controller.StatusCode(500, new { result.Errors })
            };
        }

        public static IActionResult ToActionResult(this Result result, ControllerBase controller)
        {
            if (result.IsSuccess)
                return controller.Ok();

            return result.Type switch
            {
                ResultType.NotFound => controller.NotFound(new { result.Errors }),
                ResultType.BadRequest => controller.BadRequest(new { result.Errors }),
                ResultType.Unauthorized => controller.Unauthorized(new { result.Errors }),
                _ => controller.StatusCode(500, new { result.Errors })
            };
        }

    }
}
