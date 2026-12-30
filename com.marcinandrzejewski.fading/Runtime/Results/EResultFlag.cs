using System;

namespace MA.Fading.Results
{
    [Flags]
    public enum EResultFlag
    {
        None = 0,
        Unknown = 1 << 1,
        InvalidData = 1 << 2,
        FadeIsInactive = 1 << 3,
        FadeIsFadingIn = 1 << 4,
        FadeIsActive = 1 << 5,
        FadeIsFadingOut = 1 << 6,
        ChannelIsRegistered = 1 << 7,
        ChannelIsNotRegistered = 1 << 8,
        ChannelIsShown = 1 << 9,
        ChannelIsHidden = 1 << 10,
        ChannelIsClean = 1 << 11,
        ListenerIsRegistered = 1 << 12,
        ListenerIsNotRegistered = 1 << 13
    }
}
