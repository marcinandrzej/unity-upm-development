using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MA.Fading.Interpolations
{
    public class LinearInterpolation : IFadeInterpolation
    {
        [NoAutoStaticsCleanup]
        public static readonly LinearInterpolation Default = new();

        public float Evaluate(float time) => Mathf.Clamp01(time);
    }
}
