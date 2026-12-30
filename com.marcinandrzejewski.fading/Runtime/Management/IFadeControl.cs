using MA.Fading.Channels;
using MA.Fading.Interpolations;
using MA.Fading.Results;
using System;

namespace MA.Fading.Management
{
    public interface IFadeControl
    {
        event Action OnFadeActionRequest;

        EResultFlag TryFadeIn(EChannelMask channelMask, int id, float duration, IFadeInterpolation interpolation, Action onCompletedCallback = null, Action onTerminatedCallback = null);

        EResultFlag TryFadeOut(EChannelMask channelMask, int id, float duration, IFadeInterpolation interpolation, Action onCompletedCallback = null, Action onTerminatedCallback = null);

        EResultFlag TryFadeTerminate(EChannelMask channelMask, int id);
    }
}
