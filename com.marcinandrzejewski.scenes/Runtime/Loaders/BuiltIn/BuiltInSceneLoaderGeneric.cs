using MA.Scenes.Results;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MA.Scenes.Loaders
{
    [Serializable]
    public class BuiltInSceneLoaderGeneric<SceneDataT> : ISceneLoaderGeneric<SceneDataT> where SceneDataT : IBuiltInSceneData
    {
        private readonly HashSet<SceneDataT> _activeSceneDataSet = new();

        public IReadOnlyCollection<SceneDataT> ActiveScenes => _activeSceneDataSet;

        public void Dispose()
        {
            foreach (SceneDataT data in _activeSceneDataSet)
            {
                if (data != null && !string.IsNullOrEmpty(data.SceneName))
                {
                    Scene scene = SceneManager.GetSceneByName(data.SceneName);

                    if (scene.IsValid() && scene.isLoaded)
                        SceneManager.UnloadSceneAsync(scene);
                }
            }

            _activeSceneDataSet.Clear();
        }


        public async Awaitable<EResultFlag> LoadAsync(SceneDataT data)
        {
            if (data == null || string.IsNullOrEmpty(data.SceneName))
                return EResultFlag.InvalidSceneData;

            if (!_activeSceneDataSet.Add(data))
                return EResultFlag.SceneAlreadyLoaded;

            try
            {
                AsyncOperation asyncOp = SceneManager.LoadSceneAsync(data.SceneName, LoadSceneMode.Additive);

                if (asyncOp == null)
                {
                    _activeSceneDataSet.Remove(data);

                    return EResultFlag.InvalidSceneData;
                }

                await asyncOp;

                return EResultFlag.None;
            }
            catch
            {
                _activeSceneDataSet.Remove(data);

                return EResultFlag.Unknown;
            }
        }

        public async Awaitable<EResultFlag> UnloadAsync(SceneDataT data)
        {
            if (data == null || string.IsNullOrEmpty(data.SceneName))
                return EResultFlag.InvalidSceneData;

            if (!_activeSceneDataSet.Remove(data))
                return EResultFlag.SceneNotLoaded;

            try
            {
                AsyncOperation asyncOp = SceneManager.UnloadSceneAsync(data.SceneName);

                if (asyncOp == null)
                    return EResultFlag.SceneNotLoaded;

                await asyncOp;

                return EResultFlag.None;
            }
            catch
            {
                return EResultFlag.Unknown;
            }
        }
    }
}
