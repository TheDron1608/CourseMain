using Cysharp.Threading.Tasks;
using System;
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
        const string BACKUP_FILE_EXTENSION = "backup";

        public string GetSaveFolder() => Path.Combine(Application.persistentDataPath, SAVE_FOLDER_NAME);

        public UniTask DeleteAsync(string key, IProgress<float> progress = null)
        {
            progress?.Report(1f);

            string savePath = GetFullFilePath(key, TEMPORAL_FILE_EXTENSION);

            if (File.Exists(savePath))
            {
                File.Delete(savePath);
            }

            return UniTask.CompletedTask;
        }

        public UniTask<bool> ExistsAsync(string key, CancellationToken cancelToken, IProgress<float> progress = null)
        {
            progress?.Report(1f);
            return UniTask.FromResult(File.Exists(GetFullFilePath(key, SAVE_FILE_EXTENSION)));
        }

        public UniTask<string> ReadAsync(string key, CancellationToken cancelToken, IProgress<float> progress = null)
        {
            progress?.Report(1f);

            string savePath = GetFullFilePath(key, SAVE_FILE_EXTENSION);

            if (File.Exists(savePath))
            {
                return UniTask.FromResult(File.ReadAllText(savePath));
            }
            else
            {
                return UniTask.FromResult<string>(null);
            }
        }

        public UniTask<string> ReadBackupAsync(string key, CancellationToken cancelToken, IProgress<float> progress = null)
        {
            progress?.Report(1f);

            string backupSavePath = GetFullFilePath(key, BACKUP_FILE_EXTENSION);

            if (File.Exists(backupSavePath))
            {
                return UniTask.FromResult(File.ReadAllText(backupSavePath));
            }
            else
            {
                return UniTask.FromResult<string>(null);
            }
        }

        public UniTask WriteAsync(string key, string value, IProgress<float> progress = null)
        {
            progress?.Report(1f);

            string savePath = GetFullFilePath(key, SAVE_FILE_EXTENSION);
            string tempSavePath = GetFullFilePath(key, TEMPORAL_FILE_EXTENSION);
            string backupSavePath = GetFullFilePath(key, BACKUP_FILE_EXTENSION);

            Directory.CreateDirectory(GetRootFolder());
            File.WriteAllText(tempSavePath, value);

            if (File.Exists(savePath))
            {
                if (File.Exists(backupSavePath))
                {
                    File.Replace(savePath, backupSavePath, null);
                }
                else
                {
                    File.Move(savePath, backupSavePath);
                }
            }

            File.Move(tempSavePath, savePath);

            return UniTask.CompletedTask;
        }

        private string GetRootFolder()
        {
            return Path.Combine(Application.persistentDataPath, SAVE_FOLDER_NAME);
        }

        private string GetFullFilePath(string key, string extension)
        {
            return Path.ChangeExtension(Path.Combine(GetRootFolder(), key), extension);
        }
    }
}
