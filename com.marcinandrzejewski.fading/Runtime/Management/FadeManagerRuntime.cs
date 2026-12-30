using MA.Fading.Channels;
using MA.Fading.Interpolations;
using MA.Fading.Listeners;
using MA.Fading.Results;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MA.Fading.Management
{
    public class FadeManagerRuntime : MonoBehaviour, IFadeManagerRuntime
    {
        public event Action OnFadeActionRequest
        {
            add => _manager.OnFadeActionRequest += value;
            remove => _manager.OnFadeActionRequest -= value;
        }

        public event Action OnChannelActionRequest
        {
            add => _manager.OnChannelActionRequest += value;
            remove => _manager.OnChannelActionRequest -= value;
        }

        [DictionaryDisplay(keyLabel = "Channel (single flag!)", valueLabel = "Visible")]
        [SerializeField] private Dictionary<EChannelMask, bool> scaledChannelsDict = new();
        [DictionaryDisplay(keyLabel = "Channel (single flag!)", valueLabel = "Visible")]
        [SerializeField] private Dictionary<EChannelMask, bool> unscaledChannelsDict = new();

        private EChannelMask _scaledChannels;
        private EChannelMask _unscaledChannels;
        private readonly FadeManager _manager = new();

        private void Awake()
        {
            _scaledChannels = RegisterChannels(_manager, scaledChannelsDict);
            _unscaledChannels = RegisterChannels(_manager, unscaledChannelsDict);

            _manager.OnFadeActionRequest += Manager_OnFadeActionRequest;
            _manager.OnChannelActionRequest += Manager_OnChannelActionRequest;
        }

        private void OnDestroy()
        {
            _manager.OnFadeActionRequest -= Manager_OnFadeActionRequest;
            _manager.OnChannelActionRequest -= Manager_OnChannelActionRequest;
        }

        private void Update()
        {
            Span<(EChannelMask, float)> channels = stackalloc (EChannelMask, float)[2]
            {
                (_scaledChannels, Time.deltaTime),
                (_unscaledChannels, Time.unscaledDeltaTime)
            };

            EChannelMask changedChannels = _manager.Tick(channels);
            _manager.NotifyListeners(changedChannels);

            if (!_manager.IsTickRequired())
                Disable();
        }

        public EResultFlag TryFadeIn(EChannelMask channelMask, int id, float duration, IFadeInterpolation interpolation, Action onCompletedCallback = null, Action onTerminatedCallback = null) => _manager.TryFadeIn(channelMask, id, duration, interpolation, onCompletedCallback, onTerminatedCallback);
        public EResultFlag TryFadeOut(EChannelMask channelMask, int id, float duration, IFadeInterpolation interpolation, Action onCompletedCallback = null, Action onTerminatedCallback = null) => _manager.TryFadeOut(channelMask, id, duration, interpolation, onCompletedCallback, onTerminatedCallback);
        public EResultFlag TryFadeTerminate(EChannelMask channelMask, int id) => _manager.TryFadeTerminate(channelMask, id);
        public EResultFlag TryClearChannel(EChannelMask channelMask) => _manager.TryClearChannel(channelMask);
        public EResultFlag TryShowChannel(EChannelMask channelMask) => _manager.TryShowChannel(channelMask);
        public EResultFlag TryHideChannel(EChannelMask channelMask) => _manager.TryHideChannel(channelMask);
        public EResultFlag TryRegisterListener(IFadeListener listener) => _manager.TryRegisterListener(listener);
        public EResultFlag TryUnregisterListener(IFadeListener listener) => _manager.TryUnregisterListener(listener);

        private void Enable()
        {
            if (!enabled)
                enabled = true;
        }

        private void Disable()
        {
            if (enabled)
                enabled = false;
        }

        private EChannelMask RegisterChannels(IChannelRegistry registry, Dictionary<EChannelMask, bool> channelsDict)
        {
            EChannelMask registered = EChannelMask.None;

            if (registry == null)
                return registered;

            if (channelsDict == null)
                return registered;

            foreach (KeyValuePair<EChannelMask, bool> pair in channelsDict)
            {
                if (!registry.TryRegisterChannel(pair.Key, pair.Value).IsFailure())
                    registered |= pair.Key;
            }

            return registered;
        }

        private void Manager_OnChannelActionRequest() => Enable();

        private void Manager_OnFadeActionRequest() => Enable();
    }
}
