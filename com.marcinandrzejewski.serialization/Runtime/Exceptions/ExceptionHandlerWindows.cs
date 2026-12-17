using MA.Serialization.Results;
using System;
using System.IO;
using System.Security.Cryptography;
using Unity.Scripting.LifecycleManagement;

namespace MA.Serialization.Exceptions
{
    public class ExceptionHandlerWindows : IExceptionHandler
    {
        [NoAutoStaticsCleanup]
        public static readonly ExceptionHandlerWindows Instance = new();

        //Make constructor public to force single instance access as this is stateless strategy class
        private ExceptionHandlerWindows() { }

        // Error codes for Windows (HRESULT) translated as not enough space on disk
        private const int HR_ERROR_DISK_FULL = unchecked((int)0x80070070);
        private const int HR_ERROR_HANDLE_DISK_FULL = unchecked((int)0x80070027);

        public EResultFlag HandleException(Exception exception)
        {
            if (exception is DirectoryNotFoundException)
                return EResultFlag.DirectoryNotFound;

            if (exception is FileNotFoundException)
                return EResultFlag.FileNotFound;

            if (exception is UnauthorizedAccessException)
                return EResultFlag.UnauthorizedAccess;

            if (exception is PathTooLongException)
                return EResultFlag.PathTooLong;

            if (exception is CryptographicException)
                return EResultFlag.CryptographicError;

            if (exception is IOException ioException)
            {
                if (ioException.HResult == HR_ERROR_DISK_FULL || ioException.HResult == HR_ERROR_HANDLE_DISK_FULL)
                    return EResultFlag.NotEnoughSpace;
            }

            return EResultFlag.Unknown;
        }
    }
}
