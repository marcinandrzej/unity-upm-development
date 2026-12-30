using MA.Fading.Listeners;
using MA.Fading.Results;

namespace MA.Fading.Management
{
    public interface IListenerRegistry
    {
        EResultFlag TryRegisterListener(IFadeListener listener);

        EResultFlag TryUnregisterListener(IFadeListener listener);
    }
}
