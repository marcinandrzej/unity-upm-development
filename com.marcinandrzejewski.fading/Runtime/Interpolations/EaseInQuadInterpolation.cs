using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MA.Fading.Interpolations
{
    public class EaseInQuadInterpolation : IFadeInterpolation
    {
        [NoAutoStaticsCleanup]
        public static readonly EaseInQuadInterpolation Default = new();

        public float Evaluate(float time)
        {
            time = Mathf.Clamp01(time);

            return time * time;
        }
    }
}
