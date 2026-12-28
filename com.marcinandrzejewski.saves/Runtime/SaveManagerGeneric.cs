#if MA_SERIALIZATION
using MA.Serialization.Results;
using MA.Serialization.Serializer;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MA.Saves
{
    public abstract class SaveManagerGeneric<HeaderDataT, GameDataT> : ISaveManagerGeneric<HeaderDataT, GameDataT>
    {
        private const string DefaultSaveFolderName = "Saves";
        private const string DefaultHeaderDataFolderName = "HeaderData";
        private const string DefaultGameDataFolderName = "GameData";

        private readonly string _headerDataFolderPath;
        private readonly string _gameDataFolderPath;
        private readonly ISerializer _serializer;

        public SaveManagerGeneric(ISerializer serializer) : this(serializer, DefaultSaveFolderName, DefaultHeaderDataFolderName, DefaultGameDataFolderName) 
        {

        }

        public SaveManagerGeneric(ISerializer serializer, string saveFolderName, string headerDataFolderName, string gameDataFolderName) 
        {
            _serializer = serializer;          
            _headerDataFolderPath = Path.Combine(Application.persistentDataPath, saveFolderName, headerDataFolderName);
            _gameDataFolderPath = Path.Combine(Application.persistentDataPath, saveFolderName, gameDataFolderName);
        }

        public (List<HeaderDataT> data, EResultFlag result) LoadHeaderDataList() => _serializer.DeserializeDataFromDirectory<HeaderDataT>(_headerDataFolderPath);

        public Awaitable<(List<HeaderDataT> data, EResultFlag result)> LoadHeaderDataListAsync() => _serializer.DeserializeDataFromDirectoryAsync<HeaderDataT>(_headerDataFolderPath);

        public (GameDataT data, EResultFlag result) LoadGameData(HeaderDataT headerData)
        {
            string saveName = GetSaveFileName(headerData);

            return _serializer.DeserializeDataFromFile<GameDataT>(_gameDataFolderPath, saveName);
        }

        public Awaitable<(GameDataT data, EResultFlag result)> LoadGameDataAsync(HeaderDataT headerData)
        {
            string saveName = GetSaveFileName(headerData);

            return _serializer.DeserializeDataFromFileAsync<GameDataT>(_gameDataFolderPath, saveName);
        }

        public (HeaderDataT data, EResultFlag result) SaveGameData(GameDataT gameData, string saveName)
        {
            HeaderDataT header = GenerateHeaderData(saveName, gameData);

            EResultFlag headerResult = _serializer.SerializeDataToFile<HeaderDataT>(_headerDataFolderPath, saveName, header);

            if (headerResult.IsFailure())
            {
                _serializer.DeleteFile(_headerDataFolderPath, saveName);

                return (default, headerResult);
            }

            EResultFlag dataResult = _serializer.SerializeDataToFile<GameDataT>(_gameDataFolderPath, saveName, gameData);

            if (dataResult.IsFailure())
            {
                _serializer.DeleteFile(_headerDataFolderPath, saveName);
                _serializer.DeleteFile(_gameDataFolderPath, saveName);

                return (default, dataResult);
            }

            return (header, dataResult);
        }

        public async Awaitable<(HeaderDataT data, EResultFlag result)> SaveGameDataAsync(GameDataT gameData, string saveName)
        {
            HeaderDataT header = GenerateHeaderData(saveName, gameData);

            EResultFlag headerResult = await _serializer.SerializeDataToFileAsync<HeaderDataT>(_headerDataFolderPath, saveName, header);

            if (headerResult.IsFailure())
            {
                _serializer.DeleteFile(_headerDataFolderPath, saveName);

                return (default, headerResult);
            }

            EResultFlag dataResult = await _serializer.SerializeDataToFileAsync<GameDataT>(_gameDataFolderPath, saveName, gameData);

            if (dataResult.IsFailure())
            {
                _serializer.DeleteFile(_headerDataFolderPath, saveName);
                _serializer.DeleteFile(_gameDataFolderPath, saveName);

                return (default, dataResult);
            }

            return (header, dataResult);
        }

        public (EResultFlag headerResult, EResultFlag dataResult) DeleteSave(HeaderDataT headerData)
        {
            string saveName = GetSaveFileName(headerData);

            EResultFlag headerResult = _serializer.DeleteFile(_headerDataFolderPath, saveName);
            EResultFlag dataResult = _serializer.DeleteFile(_gameDataFolderPath, saveName);

            return (headerResult, dataResult);
        }

        protected abstract string GetSaveFileName(HeaderDataT headerData);

        protected abstract HeaderDataT GenerateHeaderData(string saveName, GameDataT gameData);
    }
}
#endif
