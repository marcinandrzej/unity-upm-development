using MA.Fading.Channels;

namespace MA.Fading.Management
{
    public interface IListenerControl
    {
        void NotifyListeners(EChannelMask channelMask);
    }
}
