using System;
using Unity.Scripting.LifecycleManagement;

namespace MA.Singletons
{
    [AutoStaticsCleanup]
    public abstract partial class SingletonGeneric<SingletonInterfaceT, SingletonClassT>
        where SingletonClassT : class, SingletonInterfaceT
        where SingletonInterfaceT : class
    {
        private static SingletonClassT _instance;

        public static SingletonInterfaceT Instance => _instance ??= (SingletonClassT)Activator.CreateInstance(typeof(SingletonClassT), true);
    }
}
