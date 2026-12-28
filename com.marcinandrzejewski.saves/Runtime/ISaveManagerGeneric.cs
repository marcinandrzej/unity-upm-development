#if MA_SERIALIZATION
using MA.Serialization.Results;
using System.Collections.Generic;
using UnityEngine;

namespace MA.Saves
{
    public interface ISaveManagerGeneric<HeaderDataT, GameDataT>
    {
        (List<HeaderDataT> data, EResultFlag result) LoadHeaderDataList();

        Awaitable<(List<HeaderDataT> data, EResultFlag result)> LoadHeaderDataListAsync();

        (GameDataT data, EResultFlag result) LoadGameData(HeaderDataT headerData);

        Awaitable<(GameDataT data, EResultFlag result)> LoadGameDataAsync(HeaderDataT headerData);

        (HeaderDataT data, EResultFlag result) SaveGameData(GameDataT gameData, string saveName);

        Awaitable<(HeaderDataT data, EResultFlag result)> SaveGameDataAsync(GameDataT gameData, string saveName);

        (EResultFlag headerResult, EResultFlag dataResult) DeleteSave(HeaderDataT headerData);
    }
}
#endif
