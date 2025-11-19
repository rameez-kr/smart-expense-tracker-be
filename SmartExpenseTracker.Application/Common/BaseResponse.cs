using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpenseTracker.Application.Common
{
    public class BaseResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new List<string>();

        public static BaseResponse<T> SuccessResult(T data, string message = "")
        {
            return new BaseResponse<T>
            {
                Success = true,
                Data = data,
                Message = message
            };
        }

        public static BaseResponse<T> FailureResult(string message, List<string> errors = null)
        {
            return new BaseResponse<T>
            {
                Success = false,
                Errors = errors ?? new List<string>(),
                Message = message
            };
        }
    }
}
