using MA.Fading.Channels;

namespace MA.Fading.Listeners
{
    public interface IFadeListener
    {
        EChannelMask ChannelMask { get; }

        void ApplyAlpha(float alpha);
    }
}
