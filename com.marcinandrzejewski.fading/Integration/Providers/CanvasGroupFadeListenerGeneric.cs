#if MA_PROVIDERS
using MA.Fading.Channels;
using MA.Fading.Listeners;
using MA.Fading.Management;
using MA.Providers;
using UnityEngine;

namespace MA.Fading.Providers
{
    public abstract class CanvasGroupFadeListenerGeneric<RegisterT> : MonoBehaviour, IFadeListener where RegisterT : class, IListenerRegistry
    {
        [SerializeField] private EChannelMask channelMask;
        [SerializeField] private CanvasGroup canvasGroup;

        protected abstract IProviderGeneric<RegisterT> Provider { get; }

        public EChannelMask ChannelMask => channelMask;

        private void OnEnable()
        {
            if (!Provider.TryGet(out RegisterT register))
                return;
            
            register.TryRegisterListener(this);
        }

        private void OnDisable()
        {
            if (!Provider.TryGet(out RegisterT register))
                return;

            register.TryUnregisterListener(this);
        }

        public void ApplyAlpha(float alpha) => canvasGroup.alpha = alpha;
    }
}
#endif