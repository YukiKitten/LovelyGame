using System;
using UnityEngine;

namespace LovelyGame.Character
{
    public enum NeedType { Satiety, Energy, Attention, Cleanliness }

    [Serializable]
    public class NeedSettings
    {
        public NeedType Type;
        public float DecayPerHour = 4f;
        public float Threshold = 40f;        // ниже порога потребность портит настроение
        public float MaxMoodPenalty = 15f;
    }

    [CreateAssetMenu(menuName = "LovelyGame/Character Balance")]
    public class CharacterBalance : ScriptableObject
    {
        [Header("Потребности")]
        public NeedSettings[] Needs =
        {
            new NeedSettings { Type = NeedType.Satiety, DecayPerHour = 5f },
            new NeedSettings { Type = NeedType.Energy, DecayPerHour = 3f },
            new NeedSettings { Type = NeedType.Attention, DecayPerHour = 6f },
            new NeedSettings { Type = NeedType.Cleanliness, DecayPerHour = 2f }
        };

        [Header("Настроение")]
        public float BaseMood = 50f;
        public float MoodDriftPerHour = 12f;
        public float WeatherPreferenceBonus = 7f;
        public float LikeBonus = 4f;

        [Header("Отношения: очки для каждого уровня, по возрастанию, первый 0")]
        public int[] LevelThresholds = { 0, 100, 250, 500, 900, 1500 };

        [Header("Повторы")]
        public float RepeatWindowHours = 3f;
        [Range(0f, 1f)] public float RepeatFalloff = 0.7f;

        [Header("Отсутствие игрока")]
        public float MaxAbsenceHours = 48f;
        public float AbsenceNeedFloor = 15f;   // мягкое наказание: ниже не падает
        public float AbsenceMoodFloor = 20f;   // отсутствие не опускает настроение ниже
        public float LongingAfterHours = 8f;
        public float MaxLongingPenalty = 20f;
        public float RelationshipGraceHours = 72f;
        public float RelationshipLossPerDay = 5f;

        [Header("Предпочтения")]
        public string[] CoreTags = { "sweet", "fruit", "flowers", "rain", "sun", "hugs" };
        public int CorePreferenceCount = 3;
        public int MaxAcquired = 8;
        public int ExposuresToAppear = 3;
        public int DailyNoticeableChanges = 1;
        public float LearnStep = 0.15f;
        public float CoreLearnMultiplier = 0.3f;
        public float BoredomStep = 0.25f;
        public int BoredomAfterRepeats = 3;
        public float ReinforceStrength = 0.15f;
        public float StrengthDecayPerDay = 0.05f;
    }
}
