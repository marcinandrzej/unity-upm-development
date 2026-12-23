using MA.Scenes.Results;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MA.Scenes.Loaders
{
    public interface ISceneLoaderGeneric<SceneDataT> : IDisposable
    {
        public IReadOnlyCollection<SceneDataT> ActiveScenes { get; }

        public Awaitable<EResultFlag> LoadAsync(SceneDataT data);

        public Awaitable<EResultFlag> UnloadAsync(SceneDataT data);
    }
}
