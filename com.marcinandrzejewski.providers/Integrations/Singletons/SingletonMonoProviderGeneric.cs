#if MA_SINGLETONS
using System;
using MA.Singletons;
using UnityEngine;

namespace MA.Providers.Singletons
{
    [Serializable]
    public class SingletonMonoProviderGeneric<SingletonInterfaceT, SingletonClassT> : IProviderGeneric<SingletonInterfaceT>
        where SingletonClassT : Component, SingletonInterfaceT
        where SingletonInterfaceT : class
    {
        public SingletonInterfaceT Get() => SingletonMonoGeneric<SingletonInterfaceT, SingletonClassT>.Instance;

        public bool TryGet(out SingletonInterfaceT provided)
        {
            provided = Get();

            if (provided is UnityEngine.Object unityObject)
                return unityObject != null;

            return provided != null;
        }
    }
}
#endif