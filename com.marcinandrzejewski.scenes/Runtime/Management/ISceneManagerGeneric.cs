using MA.Scenes.Results;
using System.Collections.Generic;
using UnityEngine;

namespace MA.Scenes.Management
{
    public interface ISceneManagerGeneric<SceneKeyT, SceneDataT>
    {
        public IReadOnlyCollection<SceneDataT> ActiveSceneDataCollection { get; }

        public Awaitable<EResultFlag> LoadAsync(SceneKeyT key);

        public Awaitable<EResultFlag> LoadAsync(SceneDataT data);

        public Awaitable<EResultFlag> UnloadAsync(SceneKeyT key);

        public Awaitable<EResultFlag> UnloadAsync(SceneDataT data);

    }
}
