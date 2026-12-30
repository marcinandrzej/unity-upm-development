using MA.Fading.Results;
using System;

namespace MA.Fading.Channels
{
    public static class ChannelMaskExtensions
    {
        public static bool HasSingleFlag(this EChannelMask mask)
        {
            int value = (int)mask;

            return value != 0 && (value & (value - 1)) == 0;
        }

        public static int CountFlags(EChannelMask mask)
        {
            uint value = (uint)mask;
            int count = 0;

            while (value != 0)
            {
                value &= value - 1;
                count++;
            }

            return count;
        }

        public static void PerformActionOnSeparatedFlags(EResultFlag mask, Action<EResultFlag> action)
        {
            int remainingBits = (int)mask;

            while (remainingBits != 0)
            {
                int singleBit = remainingBits & -remainingBits;

                EResultFlag singleFlag = (EResultFlag)singleBit;
                action.Invoke(singleFlag);

                remainingBits ^= singleBit;
            }
        }
    }
}
