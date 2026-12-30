using MA.Fading.Channels;
using System;

namespace MA.Fading.Management
{
    public interface ITickControl
    {
        bool IsTickRequired();

        // Return channels that value has been changed
        EChannelMask Tick(EChannelMask mask, float deltaTime);

        // Return channels that value has been changed
        EChannelMask Tick(ReadOnlySpan<(EChannelMask mask, float deltaTime)> channels);
    }
}
