using System;

namespace MA.ServiceLocators.Results
{
    [Flags]
    public enum EResultFlag
    {
        None = 0,
        InvalidServiceData = 1 << 0,
        ServiceAlreadyRegistered = 1 << 1,
        ServiceNotRegistered = 1 << 2,
    }
}
