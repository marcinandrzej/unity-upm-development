namespace MA.Providers
{
    public interface IProviderGeneric<ProvidedT>
    {
        ProvidedT Get();

        bool TryGet(out ProvidedT provided);
    }
}
