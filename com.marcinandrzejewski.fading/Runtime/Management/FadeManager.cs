using MA.Fading.Channels;
using MA.Fading.Interpolations;
using MA.Fading.Listeners;
using MA.Fading.Results;
using System;
using System.Collections.Generic;

namespace MA.Fading.Management
{
    public class FadeManager : IFadeManager
    {
        public event Action OnFadeActionRequest;
        public event Action OnChannelActionRequest;

        private Dictionary<EChannelMask, FadeChannel> maskToChannelDict = new();
        private List<IFadeListener> _listenersList = new();

        public bool IsTickRequired() 
        {
            foreach (KeyValuePair<EChannelMask, FadeChannel> maskToChannel in maskToChannelDict)
            {
                if (maskToChannel.Value.RequiresUpdate)
                    return true;
            }

            return false;
        }

        public EChannelMask Tick(EChannelMask mask, float deltaTime)
        {
            EChannelMask changedChannels = EChannelMask.None;

            foreach (KeyValuePair<EChannelMask, FadeChannel> maskToChannel in maskToChannelDict)
            {
                if ((maskToChannel.Key & mask) == 0)
                    continue;

                if (maskToChannel.Value.RequiresUpdate)
                {
                    maskToChannel.Value.UpdateChannel(deltaTime);

                    if (maskToChannel.Value.HasAlphaChanged)
                        changedChannels |= maskToChannel.Key;
                }
            }

            return changedChannels;
        }

        public EChannelMask Tick(ReadOnlySpan<(EChannelMask mask, float deltaTime)> channels)
        {
            EChannelMask changedChannels = EChannelMask.None;

            for (int i = 0; i < channels.Length; i++)
                changedChannels |= Tick(channels[i].mask, channels[i].deltaTime);

            return changedChannels;
        }

        public void NotifyListeners(EChannelMask channelMask)
        {
            if (channelMask == EChannelMask.None)
                return;

            foreach (IFadeListener listener in _listenersList)
            {
                if (listener == null)
                    continue;

                if ((listener.ChannelMask & channelMask) != 0)
                {
                    float alpha = GetMaxAlpha(listener.ChannelMask);
                    listener.ApplyAlpha(alpha);
                }
            }
        }

        public EResultFlag TryRegisterListener(IFadeListener listener)
        {
            if (listener == null)
                return EResultFlag.InvalidData;

            if (_listenersList.Contains(listener))
                return EResultFlag.ListenerIsRegistered;

            _listenersList.Add(listener);

            float alpha = GetMaxAlpha(listener.ChannelMask);
            listener.ApplyAlpha(alpha);

            return EResultFlag.None;
        }

        public EResultFlag TryUnregisterListener(IFadeListener listener)
        {
            if (listener == null)
                return EResultFlag.InvalidData;

            if (!_listenersList.Remove(listener))
                return EResultFlag.ListenerIsNotRegistered;

            return EResultFlag.None;
        }

        public EResultFlag TryRegisterChannel(EChannelMask channelMask, bool visible)
        {
            if (!channelMask.HasSingleFlag())
                return EResultFlag.InvalidData;

            if (maskToChannelDict.ContainsKey(channelMask))
                return EResultFlag.ChannelIsRegistered;

            FadeChannel channel = new FadeChannel(visible);

            if (!maskToChannelDict.TryAdd(channelMask, channel))
                return EResultFlag.Unknown;

            return EResultFlag.None;
        }

        public EResultFlag TryUnregisterChannel(EChannelMask channelMask)
        {
            if (!channelMask.HasSingleFlag())
                return EResultFlag.InvalidData;

            if (!maskToChannelDict.Remove(channelMask))
                return EResultFlag.ChannelIsNotRegistered;

            return EResultFlag.None;
        }

        public EResultFlag TryClearChannel(EChannelMask channelMask)
        {
            if (!channelMask.HasSingleFlag())
                return EResultFlag.InvalidData;

            if (!maskToChannelDict.TryGetValue(channelMask, out FadeChannel channel))
                return EResultFlag.ChannelIsNotRegistered;

            if (!channel.TryClear())
                return EResultFlag.ChannelIsClean;

            OnChannelActionRequest?.Invoke();

            return EResultFlag.None;
        }

        public EResultFlag TryShowChannel(EChannelMask channelMask)
        {
            if (!channelMask.HasSingleFlag())
                return EResultFlag.InvalidData;

            if (!maskToChannelDict.TryGetValue(channelMask, out FadeChannel channel))
                return EResultFlag.ChannelIsNotRegistered;

            if (!channel.TryShow())
                return EResultFlag.ChannelIsShown;

            OnChannelActionRequest?.Invoke();

            return EResultFlag.None;
        }

        public EResultFlag TryHideChannel(EChannelMask channelMask)
        {
            if (!channelMask.HasSingleFlag())
                return EResultFlag.InvalidData;

            if (!maskToChannelDict.TryGetValue(channelMask, out FadeChannel channel))
                return EResultFlag.ChannelIsNotRegistered;

            if (!channel.TryHide())
                return EResultFlag.ChannelIsHidden;

            OnChannelActionRequest?.Invoke();

            return EResultFlag.None;
        }

        public EResultFlag TryFadeIn(EChannelMask channelMask, int id, float duration, IFadeInterpolation interpolation, Action onCompletedCallback = null, Action onTerminatedCallback = null)
        {
            if (!channelMask.HasSingleFlag())
                return EResultFlag.InvalidData;

            if (!maskToChannelDict.TryGetValue(channelMask, out FadeChannel channel))
                return EResultFlag.ChannelIsNotRegistered;

            EResultFlag result = channel.TryFadeIn(id, duration, interpolation, onCompletedCallback, onTerminatedCallback);

            if (result.IsFailure())
                return result;

            OnFadeActionRequest?.Invoke();

            return EResultFlag.None;
        }

        public EResultFlag TryFadeOut(EChannelMask channelMask, int id, float duration, IFadeInterpolation interpolation, Action onCompletedCallback = null, Action onTerminatedCallback = null)
        {
            if (!channelMask.HasSingleFlag())
                return EResultFlag.InvalidData;

            if (!maskToChannelDict.TryGetValue(channelMask, out FadeChannel channel))
                return EResultFlag.ChannelIsNotRegistered;

            EResultFlag result = channel.TryFadeOut(id, duration, interpolation, onCompletedCallback, onTerminatedCallback);

            if (result.IsFailure())
                return result;

            OnFadeActionRequest?.Invoke();

            return EResultFlag.None;
        }

        public EResultFlag TryFadeTerminate(EChannelMask channelMask, int id)
        {
            if (!channelMask.HasSingleFlag())
                return EResultFlag.InvalidData;

            if (!maskToChannelDict.TryGetValue(channelMask, out FadeChannel channel))
                return EResultFlag.ChannelIsNotRegistered;

            EResultFlag result = channel.TryFadeTerminate(id);

            if (result.IsFailure())
                return result;

            OnFadeActionRequest?.Invoke();

            return EResultFlag.None;
        }

        private float GetMaxAlpha(EChannelMask subscribedMask)
        {
            float maxAlpha = 0f;

            foreach (KeyValuePair<EChannelMask, FadeChannel> maskToChannel in maskToChannelDict)
            {
                if ((maskToChannel.Key & subscribedMask) == 0)
                    continue;

                FadeChannel channel = maskToChannel.Value;

                if (channel.Alpha > maxAlpha)
                    maxAlpha = channel.Alpha;
            }

            return maxAlpha;
        }
    }
}