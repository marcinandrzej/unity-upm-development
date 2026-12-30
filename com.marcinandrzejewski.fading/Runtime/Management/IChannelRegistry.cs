using MA.Fading.Channels;
using MA.Fading.Results;

namespace MA.Fading.Management
{
    public interface IChannelRegistry
    {
        EResultFlag TryRegisterChannel(EChannelMask channelMask, bool visible);

        EResultFlag TryUnregisterChannel(EChannelMask channelMask);
    }
}
