using System;
using UnityEngine;

namespace MA.Providers
{
    [Serializable]
    public sealed class ValueProviderGeneric<ProvidedT> : IProviderGeneric<ProvidedT> where ProvidedT : struct
    {
        [SerializeField] private ProvidedT value;

        public ProvidedT Get() => value;

        public bool TryGet(out ProvidedT provided)
        {
            provided = value;

            return true;
        }
    }
}
