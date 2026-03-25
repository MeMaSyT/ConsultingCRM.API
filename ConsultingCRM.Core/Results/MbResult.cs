namespace ConsultingCRM.Core.Results
{
    public class MbResult<T, TE> where TE : Exception
    {
        public bool IsSuccess;

        public T? Result { get; set; }
        public TE? Error { get; set; }

        private MbResult(T? result)
        {
            IsSuccess = true;
            Result = result;
            Error = null;
        }
        private MbResult(TE error)
        {
            IsSuccess = false;
            Result = default;
            Error = error;
        }

        public static MbResult<T, TE> Success(T result)
            => new MbResult<T, TE>(result);

        public static MbResult<T, TE> Failure(TE error)
            => new MbResult<T, TE>(error);

        public TResult Decide<TResult>(
            Func<T?, TResult> success,
            Func<TE?, TResult> failure)
        {
            if (IsSuccess) return success(Result);
            else return failure(Error);
        }
    }
}
