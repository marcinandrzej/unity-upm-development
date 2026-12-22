using System;
using System.Collections.Generic;

namespace MA.ServiceLocators.Results
{
    public static class EResultFlagExtensions
    {
        public static bool IsSuccess(this EResultFlag result) => result == EResultFlag.None;

        public static bool IsFailure(this EResultFlag result) => !result.IsSuccess();

        public static bool HasSingleFlag(this EResultFlag result)
        {
            int value = (int)result;
            bool isSingle = value != 0 && (value & (value - 1)) == 0;

            return isSingle;
        }

        public static int CountFlags(this EResultFlag result)
        {
            uint value = (uint)result;
            int count = 0;

            while (value != 0)
            {
                value &= value - 1;
                count++;
            }

            return count;
        }

        public static List<EResultFlag> SeparateFlags(this EResultFlag result)
        {
            List<EResultFlag> list = new List<EResultFlag>(result.CountFlags());

            uint remainingBits = (uint)result;

            while (remainingBits != 0)
            {
                uint singleBit = remainingBits & (~remainingBits + 1);
                EResultFlag singleFlag = (EResultFlag)singleBit;
                list.Add(singleFlag);
                remainingBits ^= singleBit;
            }

            return list;
        }

        public static void PerformActionOnSeparatedFlags(this EResultFlag result, Action<EResultFlag> action)
        {
            uint remainingBits = (uint)result;

            while (remainingBits != 0)
            {
                uint singleBit = remainingBits & (~remainingBits + 1);

                EResultFlag singleFlag = (EResultFlag)singleBit;
                action.Invoke(singleFlag);

                remainingBits ^= singleBit;
            }
        }
    }
}
