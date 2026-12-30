using System;

namespace MA.Fading.Channels
{
    [Flags]
    public enum EChannelMask
    {
        None = 0,
        Channel_0 = 1 << 0,
        Channel_1 = 1 << 1,
        Channel_2 = 1 << 2,
        Channel_3 = 1 << 3,
        Channel_4 = 1 << 4,
        Channel_5 = 1 << 5,
        Channel_6 = 1 << 6,
        Channel_7 = 1 << 7,
        Channel_8 = 1 << 8,
        Channel_9 = 1 << 9,
        Channel_10 = 1 << 10,
        Channel_11 = 1 << 11,
        Channel_12 = 1 << 12,
        Channel_13 = 1 << 13,
        Channel_14 = 1 << 14,
        Channel_15 = 1 << 15,
        All = ~0
    }
}
