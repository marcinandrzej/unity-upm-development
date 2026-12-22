#if MA_SINGLETONS
using System;
using MA.Singletons;

namespace MA.Providers.Singletons
{
    [Serializable]
    public class SingletonProviderGeneric<SingletonInterfaceT, SingletonClassT> : IProviderGeneric<SingletonInterfaceT>
        where SingletonClassT : class, SingletonInterfaceT
        where SingletonInterfaceT : class
    {
        public SingletonInterfaceT Get() => SingletonGeneric<SingletonInterfaceT, SingletonClassT>.Instance;

        public bool TryGet(out SingletonInterfaceT provided)
        {
            provided = Get();

            return provided != null;
        }
    }
}
#endif
