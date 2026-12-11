using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace NepalYetiRun.Services
{
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int selectedCharacter = 0; // 0 boy,1 girl,2 lakhe
        public int bestDistance;
        public int totalCoins;
        public float musicVolume = 0.8f;
        public float sfxVolume = 0.8f;
        public float swipeSensitivity = 1f;
        public bool reducedMotion = false;
        public bool leftHandUi = false;
    }

    [Serializable]
    internal class SaveEnvelope
    {
        public int v = 1;
        public string iv;
        public string data;
        public string tag;
    }

    public static class SaveService
    {
        private const string FileName = "profile.dat";
        private const string KeyName = "nyr_device_key_v1";

        public static SaveData Load()
        {
            try
            {
                string path = Path.Combine(Application.persistentDataPath, FileName);
                if (!File.Exists(path)) return new SaveData();
                string json = File.ReadAllText(path, Encoding.UTF8);
                var env = JsonUtility.FromJson<SaveEnvelope>(json);
                if (env == null || env.v != 1 || string.IsNullOrEmpty(env.data) || string.IsNullOrEmpty(env.iv) || string.IsNullOrEmpty(env.tag))
                    return new SaveData();

                byte[] key = GetOrCreateKey();
                byte[] iv = Convert.FromBase64String(env.iv);
                byte[] cipher = Convert.FromBase64String(env.data);
                byte[] tag = Convert.FromBase64String(env.tag);
                byte[] plain = DecryptAesGcm(cipher, key, iv, tag);
                if (plain == null) return new SaveData();

                string payload = Encoding.UTF8.GetString(plain);
                var data = JsonUtility.FromJson<SaveData>(payload);
                return Sanitize(data);
            }
            catch
            {
                return new SaveData();
            }
        }

        public static void Save(SaveData data)
        {
            try
            {
                data = Sanitize(data);
                byte[] key = GetOrCreateKey();
                byte[] iv = new byte[12];
                FillRandom(iv);
                byte[] plain = Encoding.UTF8.GetBytes(JsonUtility.ToJson(data));
                EncryptAesGcm(plain, key, iv, out byte[] cipher, out byte[] tag);

                var env = new SaveEnvelope
                {
                    v = 1,
                    iv = Convert.ToBase64String(iv),
                    data = Convert.ToBase64String(cipher),
                    tag = Convert.ToBase64String(tag)
                };
                string path = Path.Combine(Application.persistentDataPath, FileName);
                string tmp = path + ".tmp";
                File.WriteAllText(tmp, JsonUtility.ToJson(env), Encoding.UTF8);
                if (File.Exists(path)) File.Replace(tmp, path, null);
                else File.Move(tmp, path);
            }
            catch
            {
                // Fail closed: do not crash gameplay on save error.
            }
        }

        public static void UpdateBest(int distance, int coinsEarned)
        {
            var data = Load();
            if (distance > data.bestDistance) data.bestDistance = distance;
            if (coinsEarned > 0) data.totalCoins = SafeAdd(data.totalCoins, coinsEarned);
            Save(data);
        }

        private static SaveData Sanitize(SaveData data)
        {
            if (data == null) data = new SaveData();
            data.version = 1;
            data.selectedCharacter = Mathf.Clamp(data.selectedCharacter, 0, 2);
            data.bestDistance = Mathf.Max(0, data.bestDistance);
            data.totalCoins = Mathf.Clamp(data.totalCoins, 0, 100000000);
            data.musicVolume = Mathf.Clamp01(data.musicVolume);
            data.sfxVolume = Mathf.Clamp01(data.sfxVolume);
            data.swipeSensitivity = Mathf.Clamp(data.swipeSensitivity, 0.5f, 2.0f);
            return data;
        }

        private static int SafeAdd(int a, int b)
        {
            long v = (long)a + b;
            if (v > 100000000) v = 100000000;
            return (int)v;
        }

        private static byte[] GetOrCreateKey()
        {
            if (PlayerPrefs.HasKey(KeyName))
            {
                try
                {
                    string existing = PlayerPrefs.GetString(KeyName, "");
                    if (!string.IsNullOrEmpty(existing))
                    {
                        byte[] k = Convert.FromBase64String(existing);
                        if (k != null && k.Length == 32) return k;
                    }
                }
                catch { /* fallthrough to regenerate */ }
            }
            byte[] key = new byte[32];
            FillRandom(key);
            PlayerPrefs.SetString(KeyName, Convert.ToBase64String(key));
            PlayerPrefs.Save();
            return key;
        }

        private static void FillRandom(byte[] buffer)
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(buffer);
            }
        }

        private static void EncryptAesGcm(byte[] plain, byte[] key, byte[] iv, out byte[] cipher, out byte[] tag)
        {
            cipher = new byte[plain.Length];
            tag = new byte[16];
            using (var aes = new AesGcm(key))
            {
                aes.Encrypt(iv, plain, cipher, tag);
            }
        }

        private static byte[] DecryptAesGcm(byte[] cipher, byte[] key, byte[] iv, byte[] tag)
        {
            try
            {
                byte[] plain = new byte[cipher.Length];
                using (var aes = new AesGcm(key))
                {
                    aes.Decrypt(iv, cipher, tag, plain);
                }
                return plain;
            }
            catch
            {
                return null;
            }
        }
    }
}
