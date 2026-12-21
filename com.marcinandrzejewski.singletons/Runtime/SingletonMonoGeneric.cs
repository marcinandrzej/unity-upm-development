using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MA.Singletons
{
    [AutoStaticsCleanup]
    public abstract partial class SingletonMonoGeneric<SingletonInterfaceT, SingletonClassT> : MonoBehaviour
        where SingletonClassT : Component, SingletonInterfaceT
        where SingletonInterfaceT : class
    {
        // Service reference. Can be self reference if service class inherits SingletonMonoGeneric.
        [SerializeField] private SingletonClassT _target;

        private static SingletonClassT _instance;

        public static SingletonInterfaceT Instance => _instance;

        protected virtual void Awake()
        {
            if ((_target == null) || (_instance != null && _instance != _target))
            {
                Destroy(this);

                return;
            }

            _instance = _target;
        }

        protected virtual void OnDestroy()
        {
            if (_instance == _target)
                _instance = null;
        }
    }
}
