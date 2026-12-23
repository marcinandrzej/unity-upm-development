#if UNITY_ADDRESSABLES
using UnityEngine.AddressableAssets;

namespace MA.Scenes.Loaders
{
    public interface IAddressableSceneData
    {
        public AssetReference SceneReference { get; }
    }
}
#endif