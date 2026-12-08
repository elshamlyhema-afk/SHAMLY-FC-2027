using System;
using UnityEngine;

namespace ShamlyFC.Career
{
    public enum PlayingPosition { Goalkeeper, CentreBack, FullBack, DefensiveMidfielder, CentralMidfielder, AttackingMidfielder, Winger, Striker }
    public enum PreferredFoot { Right, Left, Both }

    [Serializable]
    public class PlayerCareerData
    {
        public string playerName = "New Player";
        public int age = 18;
        public string nationality = "Egypt";
        public string club = "Free Agent";
        public int shirtNumber = 27;
        public PlayingPosition position = PlayingPosition.Striker;
        public PreferredFoot preferredFoot = PreferredFoot.Right;

        [Range(1, 99)] public int pace = 42;
        [Range(1, 99)] public int shooting = 38;
        [Range(1, 99)] public int passing = 40;
        [Range(1, 99)] public int dribbling = 43;
        [Range(1, 99)] public int defending = 25;
        [Range(1, 99)] public int physical = 39;

        public int trainingPoints;
        public int experience;
        public int level = 1;
        public int goals;
        public int assists;
        public int appearances;
        public int salary;
        public int reputation = 1;

        public int Overall
        {
            get { return Mathf.RoundToInt((pace + shooting + passing + dribbling + defending + physical) / 6f); }
        }

        public void AddExperience(int amount)
        {
            experience += Mathf.Max(0, amount);
            while (experience >= level * 100)
            {
                experience -= level * 100;
                level++;
                trainingPoints += 2;
            }
        }

        public bool Train(string attribute, int points = 1)
        {
            points = Mathf.Max(1, points);
            if (trainingPoints < points) return false;
            int increase = points;
            switch (attribute.ToLowerInvariant())
            {
                case "pace": pace = Mathf.Min(99, pace + increase); break;
                case "shooting": shooting = Mathf.Min(99, shooting + increase); break;
                case "passing": passing = Mathf.Min(99, passing + increase); break;
                case "dribbling": dribbling = Mathf.Min(99, dribbling + increase); break;
                case "defending": defending = Mathf.Min(99, defending + increase); break;
                case "physical": physical = Mathf.Min(99, physical + increase); break;
                default: return false;
            }
            trainingPoints -= points;
            return true;
        }
    }
}
