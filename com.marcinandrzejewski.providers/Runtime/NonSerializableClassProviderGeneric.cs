using System;

namespace MA.Providers
{
    [Serializable]
    public sealed class NonSerializableClassProviderGeneric<ProvidedT> : IProviderGeneric<ProvidedT> where ProvidedT : class, new()
    {
        private ProvidedT value;

        public ProvidedT Get() => value ??= new ProvidedT();

        public bool TryGet(out ProvidedT provided)
        {
            provided = Get();

            return provided != null;
        }
    }
}
