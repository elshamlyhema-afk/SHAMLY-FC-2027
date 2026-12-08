using UnityEngine;

namespace ShamlyFC.Career
{
    public static class CareerSaveSystem
    {
        private const string SaveKey = "SHAMLY_FC_CAREER_V1";

        public static void Save(PlayerCareerData data)
        {
            if (data == null) return;
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        public static PlayerCareerData Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return new PlayerCareerData();
            try { return JsonUtility.FromJson<PlayerCareerData>(PlayerPrefs.GetString(SaveKey)) ?? new PlayerCareerData(); }
            catch { return new PlayerCareerData(); }
        }

        public static void Delete() { PlayerPrefs.DeleteKey(SaveKey); }
    }
}
