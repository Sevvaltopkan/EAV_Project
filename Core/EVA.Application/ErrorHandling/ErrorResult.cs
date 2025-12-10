namespace EVA.Application.ErrorHandling
{
    public class ErrorResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public List<string> Errors { get; set; }

        public ErrorResult()
        {
            Errors = new List<string>();
        }

        public ErrorResult(string message, string errorCode = null)
        {
            Success = false;
            Message = message;
            ErrorCode = errorCode;
            Errors = new List<string> { message };
        }

        public ErrorResult(List<string> errors)
        {
            Success = false;
            Message = "Bir veya daha fazla hata oluştu";
            Errors = errors ?? new List<string>();
        }
    }
}

