using MA.Serialization.Results;
using System.Collections.Generic;
using UnityEngine;

namespace MA.Serialization.Serializer
{
    public interface ISerializer
    {
        EResultFlag DeleteFile(string folderPath, string fileName);

        EResultFlag SerializeDataToFile<DataT>(string folderPath, string fileName, DataT data);

        Awaitable<EResultFlag> SerializeDataToFileAsync<DataT>(string folderPath, string fileName, DataT data);

        (DataT data, EResultFlag result) DeserializeDataFromFile<DataT>(string folderPath, string fileName);

        Awaitable<(DataT data, EResultFlag result)> DeserializeDataFromFileAsync<DataT>(string folderPath, string fileName);

        (List<DataT> data, EResultFlag result) DeserializeDataFromDirectory<DataT>(string folderPath);

        Awaitable<(List<DataT> data, EResultFlag result)> DeserializeDataFromDirectoryAsync<DataT>(string folderPath);
    }
}
