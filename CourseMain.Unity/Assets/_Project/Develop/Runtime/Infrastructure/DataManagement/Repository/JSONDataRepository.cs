using Cysharp.Threading.Tasks;
using System.IO;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.DataManagement.Repository
{
    public class JSONDataRepository : IDataRepository
    {
        const string SAVE_FOLDER_NAME = "Saves";
        const string SAVE_FILE_EXTENSION = "json";
        const string TEMPORAL_FILE_EXTENSION = "tmp";

        public string GetSaveFolder() => Path.Combine(Application.persistentDataPath, SAVE_FOLDER_NAME);

        public UniTask DeleteAsync(string key)
        {
            if (File.Exists(GetFullFilePath(key)))
            {
                File.Delete(GetFullFilePath(key));
            }
            return UniTask.CompletedTask;
        }

        public UniTask<bool> ExistsAsync(string key, CancellationToken cancelToken)
        {
            return UniTask.FromResult(File.Exists(GetFullFilePath(key)));
        }

        public UniTask<string> ReadAsync(string key, CancellationToken cancelToken)
        {
            if (File.Exists(GetFullFilePath(key)))
            {
                return UniTask.FromResult(File.ReadAllText(GetFullFilePath(key)));
            }
            else
            {
                return UniTask.FromResult<string>(null);
            }
        }

        public UniTask WriteAsync(string key, string value)
        {
            Directory.CreateDirectory(GetRootFolder());

            File.WriteAllText(GetFullFilePath(key, true), value);

            if (File.Exists(GetFullFilePath(key)))
            {
                File.Replace(GetFullFilePath(key), GetFullFilePath(key, true), null);
            }
            else
            {
                File.Move(GetFullFilePath(key), GetFullFilePath(key, true));
            }

            return UniTask.CompletedTask;
        }

        private string GetRootFolder()
        {
            return Path.Combine(Application.persistentDataPath, SAVE_FOLDER_NAME);
        }

        private string GetFullFilePath(string key, bool isTemporal = false)
        {
            return Path.ChangeExtension(Path.Combine(GetRootFolder(), key), isTemporal ? TEMPORAL_FILE_EXTENSION : SAVE_FILE_EXTENSION);
        }
    }
}
