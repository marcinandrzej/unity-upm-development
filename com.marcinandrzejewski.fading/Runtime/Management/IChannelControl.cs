using MA.Fading.Channels;
using MA.Fading.Results;
using System;

namespace MA.Fading.Management
{
    public interface IChannelControl
    {
        event Action OnChannelActionRequest;

        EResultFlag TryClearChannel(EChannelMask channelMask);

        EResultFlag TryShowChannel(EChannelMask channelMask);

        EResultFlag TryHideChannel(EChannelMask channelMask);
    }
}
