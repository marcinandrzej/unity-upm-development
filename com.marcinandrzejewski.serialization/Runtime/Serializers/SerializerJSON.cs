using MA.Serialization.Exceptions;
using MA.Serialization.Results;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MA.Serialization.Serializer
{
    public class SerializerJSON : ISerializer
    {
        private const string FileExtension = ".json";
        private const string FilePattern = "*.json";

        private readonly string _fileExtension;
        private readonly string _filePattern;
        private readonly IExceptionHandler _exceptionHandler;

        public SerializerJSON(string fileExtension, string filePattern, IExceptionHandler exceptionHandler)
        {
            _fileExtension = fileExtension;
            _filePattern = filePattern;
            _exceptionHandler = exceptionHandler;
        }

        public SerializerJSON(IExceptionHandler exceptionHandler) : this(FileExtension, FilePattern, exceptionHandler)
        {

        }

        public EResultFlag DeleteFile(string folderPath, string fileName)
        {
            try
            {
                string path = CombineFilePath(folderPath, fileName);

                if (File.Exists(path))
                {
                    File.Delete(path);

                    return EResultFlag.None;
                }

                return EResultFlag.FileNotFound;
            }
            catch (Exception ex)
            {
                return _exceptionHandler?.HandleException(ex) ?? EResultFlag.Unknown;
            }
        }

        public EResultFlag SerializeDataToFile<DataT>(string folderPath, string fileName, DataT data)
        {
            try
            {
                string path = CombineFilePath(folderPath, fileName);                
                string toJson = JsonUtility.ToJson(data);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                File.WriteAllText(path, toJson);

                return EResultFlag.None;
            }
            catch (Exception ex)
            {
                return _exceptionHandler?.HandleException(ex) ?? EResultFlag.Unknown;
            }
        }

        public async Awaitable<EResultFlag> SerializeDataToFileAsync<DataT>(string folderPath, string fileName, DataT data)
        {
            try
            {
                string path = CombineFilePath(folderPath, fileName);                
                string toJson = JsonUtility.ToJson(data);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                await File.WriteAllTextAsync(path, toJson);

                await Awaitable.MainThreadAsync();

                return EResultFlag.None;
            }
            catch (Exception ex)
            {
                await Awaitable.MainThreadAsync();

                return _exceptionHandler?.HandleException(ex) ?? EResultFlag.Unknown;
            }
        }

        public (DataT data, EResultFlag result) DeserializeDataFromFile<DataT>(string folderPath, string fileName)
        {
            try
            {
                string path = CombineFilePath(folderPath, fileName);

                if (!File.Exists(path))
                    return (default, EResultFlag.FileNotFound);

                string json = File.ReadAllText(path);
                DataT data = JsonUtility.FromJson<DataT>(json);

                return (data, EResultFlag.None);
            }
            catch (Exception ex)
            {
                EResultFlag result = _exceptionHandler?.HandleException(ex) ?? EResultFlag.Unknown;

                return (default, result);
            }
        }

        public async Awaitable<(DataT data, EResultFlag result)> DeserializeDataFromFileAsync<DataT>(string folderPath, string fileName)
        {
            try
            {
                string path = CombineFilePath(folderPath, fileName);

                if (!File.Exists(path))
                    return (default, EResultFlag.FileNotFound);

                string json = await File.ReadAllTextAsync(path);

                await Awaitable.MainThreadAsync();

                DataT data = JsonUtility.FromJson<DataT>(json);

                return (data, EResultFlag.None);
            }
            catch (Exception ex)
            {
                await Awaitable.MainThreadAsync();

                EResultFlag result = _exceptionHandler?.HandleException(ex) ?? EResultFlag.Unknown;

                return (default, result);
            }
        }

        public (List<DataT> data, EResultFlag result) DeserializeDataFromDirectory<DataT>(string folderPath)
        {
            List<DataT> dataList = new List<DataT>();

            try
            {
                if (!Directory.Exists(folderPath))
                    return (dataList, EResultFlag.DirectoryNotFound);

                IEnumerable<string> files = Directory.EnumerateFiles(folderPath, _filePattern);

                foreach (string file in files)
                {
                    string json = File.ReadAllText(file);
                    DataT data = JsonUtility.FromJson<DataT>(json);
                    dataList.Add(data);
                }

                return (dataList, EResultFlag.None);
            }
            catch (Exception ex)
            {
                EResultFlag result = _exceptionHandler?.HandleException(ex) ?? EResultFlag.Unknown;

                return (dataList, result);
            }
        }

        public async Awaitable<(List<DataT> data, EResultFlag result)> DeserializeDataFromDirectoryAsync<DataT>(string folderPath)
        {
            List<DataT> dataList = new List<DataT>();

            try
            {
                if (!Directory.Exists(folderPath))
                    return (dataList, EResultFlag.DirectoryNotFound);

                string[] files = Directory.GetFiles(folderPath, _filePattern);
                List<string> jsons = new List<string>(files.Length);

                foreach (string file in files)
                {
                    string json = await File.ReadAllTextAsync(file);
                    jsons.Add(json);
                }

                await Awaitable.MainThreadAsync();

                foreach (string json in jsons)
                {
                    DataT data = JsonUtility.FromJson<DataT>(json);
                    dataList.Add(data);
                }

                return (dataList, EResultFlag.None);
            }
            catch (Exception ex)
            {
                await Awaitable.MainThreadAsync();

                EResultFlag result = _exceptionHandler?.HandleException(ex) ?? EResultFlag.Unknown;

                return (dataList, result);
            }
        }

        private string CombineFilePath(string folderPath, string fileName) => Path.Combine(folderPath, string.Concat(fileName, _fileExtension));
    }
}
