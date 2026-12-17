using MA.Serialization.Results;
using System;

namespace MA.Serialization.Exceptions
{
    public interface IExceptionHandler
    {
        EResultFlag HandleException(Exception exception);
    }
}
