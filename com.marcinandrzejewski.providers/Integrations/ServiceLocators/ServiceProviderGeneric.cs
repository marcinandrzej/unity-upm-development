#if MA_SERVICE_LOCATORS
using System;
using MA.ServiceLocators.Locators;
using MA.ServiceLocators.Results;

namespace MA.Providers.ServiceLocators
{
    [Serializable]
    public abstract class ServiceProviderGeneric<ProvidedT> : IProviderGeneric<ProvidedT> where ProvidedT : class
    {
        protected abstract IServiceLocator Locator { get; }

        public ProvidedT Get()
        {
            TryGet(out ProvidedT provided);

            return provided;
        }

        public bool TryGet(out ProvidedT provided)
        {
            if (Locator.TryGetService(out provided).IsFailure())
            {
                provided = null;

                return false;
            }

            if (provided is UnityEngine.Object unityObject)
                return unityObject != null;

            return provided != null;
        }
    }
}
#endif