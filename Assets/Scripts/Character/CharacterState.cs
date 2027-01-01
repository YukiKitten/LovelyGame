using System;
using System.Collections.Generic;

namespace LovelyGame.Character
{
    [Serializable]
    public class NeedValue
    {
        public NeedType Type;
        public float Value = 80f;
    }

    [Serializable]
    public class Preference
    {
        public string Tag;
        public float Value;        // -2 .. 2
        public float Strength;     // 0 .. 1
        public bool IsCore;
        public long LastReinforcedDay;

        public int Category => (int)Math.Round(Value, MidpointRounding.AwayFromZero);
    }

    [Serializable]
    public class Candidate
    {
        public string Tag;
        public int Exposures;
        public int Score;
    }

    [Serializable]
    public class RecentUse
    {
        public string Id;
        public long Time;
    }

    /// Всё, что сохраняется. Только поля: так требует JsonUtility.
    [Serializable]
    public class CharacterState
    {
        public List<NeedValue> Needs = new List<NeedValue>();
        public float Mood = 50f;
        public float RelationshipPoints;
        public List<Preference> Preferences = new List<Preference>();
        public List<Candidate> Candidates = new List<Candidate>();
        public List<RecentUse> Recent = new List<RecentUse>();
        public int StageIndex;
        public long CreatedAt;
        public long LastSeen;
        public long PreferenceDay;
        public int ChangesToday;
    }
}
