using System;

namespace MA.Serialization.Results
{
    [Flags]
    public enum EResultFlag
    {
        None = 0,
        Unknown = 1 << 0,
        DirectoryNotFound = 1 << 1,
        FileNotFound = 1 << 2,
        UnauthorizedAccess = 1 << 3,
        PathTooLong = 1 << 4,
        CryptographicError = 1 << 5,
        NotEnoughSpace = 1 << 6,
    }
}
