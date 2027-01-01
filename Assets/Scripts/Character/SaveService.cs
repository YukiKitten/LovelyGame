using System;
using System.IO;
using UnityEngine;

namespace LovelyGame.Character
{
    public class SaveService
    {
        private readonly string _path = Path.Combine(Application.persistentDataPath, "character.json");

        public CharacterState Load()
        {
            if (!File.Exists(_path)) return null;
            try
            {
                return JsonUtility.FromJson<CharacterState>(File.ReadAllText(_path));
            }
            catch (Exception e)
            {
                // Не затираем повреждённый файл молча: оставляем копию.
                Debug.LogError($"Save is broken: {e.Message}");
                File.Copy(_path, _path + ".broken", true);
                return null;
            }
        }

        public void Save(CharacterState state)
        {
            string temp = _path + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(state));
            if (File.Exists(_path)) File.Replace(temp, _path, null);
            else File.Move(temp, _path);
        }

        public void Delete()
        {
            if (File.Exists(_path)) File.Delete(_path);
        }
    }
}
