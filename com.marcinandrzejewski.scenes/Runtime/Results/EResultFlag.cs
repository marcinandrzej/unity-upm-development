using System;

namespace MA.Scenes.Results
{
    [Flags]
    public enum EResultFlag
    {
        None = 0,
        Unknown = 1 << 0,
        KeyNotFound = 1 << 1,
        SceneAlreadyLoaded = 1 << 2,
        SceneNotLoaded = 1 << 3,
        InvalidSceneData = 1 << 4,
    }
}
