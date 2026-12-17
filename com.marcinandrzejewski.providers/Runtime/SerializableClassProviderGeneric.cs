using System;
using UnityEngine;

namespace MA.Providers
{
    [Serializable]
    public sealed class SerializableClassProviderGeneric<ProvidedT> : IProviderGeneric<ProvidedT> where ProvidedT : class
    {
        [SerializeField] private ProvidedT value;

        public ProvidedT Get() => value;

        public bool TryGet(out ProvidedT provided)
        {
            provided = value;

            if (provided is UnityEngine.Object unityObject)
                return unityObject != null;

            return provided != null;
        }
    }
}
