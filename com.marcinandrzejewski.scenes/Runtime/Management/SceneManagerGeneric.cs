using MA.Scenes.Loaders;
using MA.Scenes.Results;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MA.Scenes.Management
{
    public abstract class SceneManagerGeneric<SceneKeyT, SceneDataT, SceneLoaderT> : IDisposable, ISceneManagerGeneric<SceneKeyT, SceneDataT> where SceneLoaderT : ISceneLoaderGeneric<SceneDataT>
    {
        private readonly SceneLoaderT _sceneLoader;
        private readonly Dictionary<SceneKeyT, SceneDataT> _keyToDataMap;

        public IReadOnlyCollection<SceneDataT> ActiveSceneDataCollection => _sceneLoader.ActiveScenes;

        public SceneManagerGeneric(SceneLoaderT sceneLoader, Dictionary<SceneKeyT, SceneDataT> keyToDataMap)
        {
            _sceneLoader = sceneLoader;
            _keyToDataMap = keyToDataMap;
        }

        public void Dispose() => _sceneLoader?.Dispose();

        public async Awaitable<EResultFlag> LoadAsync(SceneKeyT key)
        {
            if (!_keyToDataMap.TryGetValue(key, out SceneDataT data))
                return EResultFlag.KeyNotFound;

            return await LoadAsync(data);
        }

        public Awaitable<EResultFlag> LoadAsync(SceneDataT data) => _sceneLoader.LoadAsync(data);

        public async Awaitable<EResultFlag> UnloadAsync(SceneKeyT key)
        {
            if (!_keyToDataMap.TryGetValue(key, out SceneDataT data))
                return EResultFlag.KeyNotFound;

            return await UnloadAsync(data);
        }

        public Awaitable<EResultFlag> UnloadAsync(SceneDataT data) => _sceneLoader.UnloadAsync(data);
    }
}
