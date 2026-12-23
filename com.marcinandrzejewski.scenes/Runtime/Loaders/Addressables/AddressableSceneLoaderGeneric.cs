#if UNITY_ADDRESSABLES
using MA.Scenes.Results;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace MA.Scenes.Loaders
{
    [Serializable]
    public class AddressableSceneLoaderGeneric<SceneDataT> : ISceneLoaderGeneric<SceneDataT> where SceneDataT : IAddressableSceneData
    {
        private readonly Dictionary<SceneDataT, AsyncOperationHandle<SceneInstance>> _dataToHandleDict = new();

        public IReadOnlyCollection<SceneDataT> ActiveScenes => _dataToHandleDict.Keys;

        public void Dispose()
        {
            foreach (AsyncOperationHandle<SceneInstance> handle in _dataToHandleDict.Values)
            {
                if (handle.IsValid())
                    Addressables.UnloadSceneAsync(handle, autoReleaseHandle: true);
            }

            _dataToHandleDict.Clear();
        }

        public async Awaitable<EResultFlag> LoadAsync(SceneDataT data)
        {
            if (data == null || data.SceneReference == null || !data.SceneReference.RuntimeKeyIsValid())
                return EResultFlag.InvalidSceneData;

            if (_dataToHandleDict.ContainsKey(data))
                return EResultFlag.SceneAlreadyLoaded;

            try
            {
                AsyncOperationHandle<SceneInstance> handle = Addressables.LoadSceneAsync(data.SceneReference, LoadSceneMode.Additive);

                _dataToHandleDict.Add(data, handle);

                await handle.Task;

                if (handle.Status != AsyncOperationStatus.Succeeded)
                {
                    _dataToHandleDict.Remove(data);

                    if (handle.IsValid())
                        Addressables.Release(handle);

                    return EResultFlag.Unknown;
                }

                return EResultFlag.None;
            }
            catch
            {
                _dataToHandleDict.Remove(data);

                return EResultFlag.Unknown;
            }
        }

        public async Awaitable<EResultFlag> UnloadAsync(SceneDataT data)
        {
            if (data == null || data.SceneReference == null)
                return EResultFlag.InvalidSceneData;

            if (!_dataToHandleDict.Remove(data, out AsyncOperationHandle<SceneInstance> handle))
                return EResultFlag.SceneNotLoaded;

            if (!handle.IsValid())
                return EResultFlag.Unknown;

            try
            {
                AsyncOperationHandle<SceneInstance> unloadHandle = Addressables.UnloadSceneAsync(handle, autoReleaseHandle: true);

                await unloadHandle.Task;

                return unloadHandle.Status == AsyncOperationStatus.Succeeded ? EResultFlag.None : EResultFlag.Unknown;
            }
            catch
            {
                return EResultFlag.Unknown;
            }
        }
    }
}
#endif