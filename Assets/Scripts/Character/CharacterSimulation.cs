using System;
using UnityEngine;
using Random = System.Random;

namespace LovelyGame.Character
{
    /// Правила игры без MonoBehaviour: время передаётся снаружи, поэтому логику легко тестировать.
    public class CharacterSimulation
    {
        private readonly CharacterBalance _balance;
        private readonly GrowthStageData[] _stages;

        public CharacterState State { get; }
        public NeedsSystem Needs { get; }
        public RelationshipSystem Relationship { get; }
        public PreferenceSystem Preferences { get; }
        public WeatherData Weather { get; set; }
        public GrowthStageData Stage => _stages[State.StageIndex];

        public event Action<GrowthStageData> Grown;

        public CharacterSimulation(CharacterState state, CharacterBalance balance,
                                   GrowthStageData[] stages, Random random)
        {
            State = state;
            _balance = balance;
            _stages = stages;
            State.StageIndex = Mathf.Clamp(State.StageIndex, 0, stages.Length - 1);
            Needs = new NeedsSystem(state, balance);
            Relationship = new RelationshipSystem(state, balance);
            Preferences = new PreferenceSystem(state, balance, random);
        }

        public void Begin(long now)
        {
            State.CreatedAt = State.LastSeen = now;
            State.Mood = _balance.BaseMood;
            Preferences.CreateCore();
        }

        public void Tick(long now, float hours)
        {
            if (Stage.CanInteract)
            {
                Needs.Decay(hours);
                DriftMood(hours);
            }
            State.LastSeen = now;
            TryGrow(now);
        }

        public void ReturnAfterAbsence(long now)
        {
            // Перевод часов назад даёт 0, а не отрицательное время.
            float away = Mathf.Max(0f, (now - State.LastSeen) / 3600f);
            float hours = Mathf.Min(away, _balance.MaxAbsenceHours);

            if (Stage.CanInteract)
            {
                float moodFloor = Mathf.Min(State.Mood, _balance.AbsenceMoodFloor);
                Needs.Decay(hours, _balance.AbsenceNeedFloor);
                DriftMood(hours);

                if (away > _balance.LongingAfterHours)
                {
                    float longing = Mathf.InverseLerp(_balance.LongingAfterHours, _balance.MaxAbsenceHours, away);
                    ChangeMood(-longing * _balance.MaxLongingPenalty);
                }
                State.Mood = Mathf.Max(State.Mood, moodFloor);

                float lostDays = Mathf.Min(away - _balance.RelationshipGraceHours, _balance.MaxAbsenceHours) / 24f;
                if (lostDays > 0f) Relationship.ApplyAbsenceLoss(lostDays * _balance.RelationshipLossPerDay);
            }

            State.LastSeen = now;
            Preferences.StartDay(Day(now));
            TryGrow(now);
        }

        public bool Interact(InteractionData data, long now)
        {
            if (data == null || !Stage.CanInteract) return false;

            long window = (long)(_balance.RepeatWindowHours * 3600f);
            State.Recent.RemoveAll(r => now - r.Time > window);
            int repeats = State.Recent.FindAll(r => r.Id == data.Id).Count;
            State.Recent.Add(new RecentUse { Id = data.Id, Time = now });

            float score = Preferences.Score(data.Tags);
            float taste = Mathf.Max(0f, 1f + score * 0.5f);
            float repeat = Mathf.Pow(_balance.RepeatFalloff, repeats);

            float mood = data.Mood * taste + score * _balance.LikeBonus;
            if (mood > 0f) mood *= repeat;   // повторы ослабляют только приятный эффект

            if (data.NeedChanges != null)
                foreach (var change in data.NeedChanges) Needs.Change(change.Need, change.Amount);

            ChangeMood(mood);

            float moodMultiplier = Mathf.Lerp(0.5f, 1.5f, State.Mood / 100f);
            Relationship.Add(data.RelationshipPoints * moodMultiplier * taste * repeat);

            bool good = State.Mood >= _balance.BaseMood && score > -1.5f;
            Preferences.Experience(data.Tags, good, repeats, Day(now));

            TryGrow(now);
            return true;
        }

        public float TargetMood()
        {
            float target = _balance.BaseMood - Needs.MoodPenalty();
            if (Weather != null)
                target += Weather.MoodModifier + Preferences.Score(Weather.Tags) * _balance.WeatherPreferenceBonus;
            return Mathf.Clamp(target, 0f, 100f);
        }

        private void DriftMood(float hours) =>
            State.Mood = Mathf.MoveTowards(State.Mood, TargetMood(), _balance.MoodDriftPerHour * hours);

        private void ChangeMood(float amount) => State.Mood = Mathf.Clamp(State.Mood + amount, 0f, 100f);

        private void TryGrow(long now)
        {
            // После долгого отсутствия можно пройти сразу несколько стадий.
            while (State.StageIndex + 1 < _stages.Length)
            {
                var next = _stages[State.StageIndex + 1];
                float age = (now - State.CreatedAt) / 3600f;
                if (age < next.MinAgeHours || Relationship.Level < next.MinRelationshipLevel) return;

                State.StageIndex++;
                Preferences.Grow(next);
                Grown?.Invoke(next);
            }
        }

        private static long Day(long unixSeconds) =>
            DateTimeOffset.FromUnixTimeSeconds(unixSeconds).ToLocalTime().Date.Ticks / TimeSpan.TicksPerDay;
    }
}
