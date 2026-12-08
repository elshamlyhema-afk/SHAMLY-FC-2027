using UnityEngine;

namespace ShamlyFC.Career
{
    public class TrainingManager : MonoBehaviour
    {
        public PlayerCareerData Player { get; private set; }
        private void Awake() { Player = CareerSaveSystem.Load(); }
        public bool CompleteTraining(string attribute)
        {
            if (Player == null || Player.trainingPoints <= 0) return false;
            bool success = Player.Train(attribute);
            if (success) CareerSaveSystem.Save(Player);
            return success;
        }
        public void CompleteMatch(int goals, int assists, int minutesPlayed, bool cleanSheet)
        {
            if (Player == null) return;
            Player.goals += Mathf.Max(0, goals);
            Player.assists += Mathf.Max(0, assists);
            if (minutesPlayed > 0) Player.appearances++;
            Player.AddExperience(25 + goals * 20 + assists * 12 + (cleanSheet ? 8 : 0));
            CareerSaveSystem.Save(Player);
        }
    }
}
