using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace LovelyGame.Character
{
    public class PreferenceSystem
    {
        private readonly CharacterState _state;
        private readonly CharacterBalance _balance;
        private readonly Random _random;

        public event Action<Preference> Appeared;
        public event Action<Preference> Changed;       // только заметная смена: например, 0 -> 1
        public event Action<Preference> Disappeared;

        public PreferenceSystem(CharacterState state, CharacterBalance balance, Random random)
        {
            _state = state;
            _balance = balance;
            _random = random;
        }

        public Preference Find(string tag) => _state.Preferences.Find(p => p.Tag == tag);

        public void CreateCore()
        {
            var pool = new List<string>(_balance.CoreTags);
            for (int i = 0; i < _balance.CorePreferenceCount && pool.Count > 0; i++)
                Add(TakeRandom(pool), RandomValue(), 1f, true, 0);
        }

        /// Средняя оценка известных тегов: от -2 до 2.
        public float Score(string[] tags)
        {
            if (tags == null) return 0f;
            float sum = 0f;
            int count = 0;
            foreach (var tag in tags)
            {
                var preference = Find(tag);
                if (preference == null) continue;
                sum += preference.Value;
                count++;
            }
            return count == 0 ? 0f : sum / count;
        }

        public void Experience(string[] tags, bool goodMood, int repeats, long day)
        {
            if (tags == null) return;
            StartDay(day);
            foreach (var tag in tags)
            {
                var preference = Find(tag);
                if (preference == null) Collect(tag, goodMood, day);
                else Reinforce(preference, goodMood, repeats, day);
            }
        }

        /// Угасание считается по дням, когда игрок заходил. Пропущенные дни не накапливаются.
        public void StartDay(long day)
        {
            if (day <= _state.PreferenceDay) return;
            _state.PreferenceDay = day;
            _state.ChangesToday = 0;

            for (int i = _state.Preferences.Count - 1; i >= 0; i--)
            {
                var preference = _state.Preferences[i];
                if (preference.IsCore || preference.LastReinforcedDay >= day - 1) continue;
                preference.Strength -= _balance.StrengthDecayPerDay;
                if (preference.Strength <= 0f) Remove(preference);
            }
        }

        /// Скачок при взрослении: дневной лимит здесь не действует.
        public void Grow(GrowthStageData stage)
        {
            int disappear = _random.Next(stage.DisappearMin, Math.Max(stage.DisappearMin, stage.DisappearMax) + 1);
            var removed = new HashSet<string>();
            for (int i = 0; i < disappear; i++)
            {
                var victim = PickWeak();
                if (victim == null) break;
                removed.Add(victim.Tag);
                Remove(victim);
            }

            foreach (var preference in _state.Preferences)
            {
                if (!preference.IsCore || _random.NextDouble() >= stage.CoreChangeChance) continue;
                preference.Value = RandomValue();
                Changed?.Invoke(preference);
            }

            var pool = new List<string>(stage.NewTags ?? Array.Empty<string>());
            pool.RemoveAll(tag => Find(tag) != null || removed.Contains(tag));

            int appear = _random.Next(stage.AppearMin, Math.Max(stage.AppearMin, stage.AppearMax) + 1);
            for (int i = 0; i < appear && pool.Count > 0 && HasRoom(); i++)
                Add(TakeRandom(pool), RandomValue(), 0.6f, false, _state.PreferenceDay);
        }

        private void Collect(string tag, bool goodMood, long day)
        {
            var candidate = _state.Candidates.Find(c => c.Tag == tag);
            if (candidate == null) _state.Candidates.Add(candidate = new Candidate { Tag = tag });

            candidate.Exposures++;
            candidate.Score += goodMood ? 1 : -1;

            if (candidate.Exposures < _balance.ExposuresToAppear || candidate.Score == 0) return;
            if (!HasRoom() || _state.ChangesToday >= _balance.DailyNoticeableChanges) return;

            _state.ChangesToday++;
            Add(tag, candidate.Score > 0 ? 1f : -1f, 0.4f, false, day);
        }

        private void Reinforce(Preference preference, bool goodMood, int repeats, long day)
        {
            bool bored = preference.Value > 0f && repeats >= _balance.BoredomAfterRepeats;
            float delta = bored ? -_balance.BoredomStep : (goodMood ? _balance.LearnStep : -_balance.LearnStep);
            if (preference.IsCore) delta *= _balance.CoreLearnMultiplier;

            int before = preference.Category;
            float next = Mathf.Clamp(preference.Value + delta, -2f, 2f);
            int after = (int)Math.Round(next, MidpointRounding.AwayFromZero);

            preference.Strength = Mathf.Clamp01(preference.Strength + _balance.ReinforceStrength);
            preference.LastReinforcedDay = day;

            if (after != before && _state.ChangesToday >= _balance.DailyNoticeableChanges) return;

            preference.Value = next;
            if (after == before) return;
            _state.ChangesToday++;
            Changed?.Invoke(preference);
        }

        private bool HasRoom() => _state.Preferences.FindAll(p => !p.IsCore).Count < _balance.MaxAcquired;

        private void Add(string tag, float value, float strength, bool isCore, long day)
        {
            var preference = new Preference
            {
                Tag = tag, Value = value, Strength = strength, IsCore = isCore, LastReinforcedDay = day
            };
            _state.Preferences.Add(preference);
            _state.Candidates.RemoveAll(c => c.Tag == tag);
            Appeared?.Invoke(preference);
        }

        private void Remove(Preference preference)
        {
            _state.Preferences.Remove(preference);
            Disappeared?.Invoke(preference);
        }

        // Чем слабее вкус, тем выше шанс, что его выберут.
        private Preference PickWeak()
        {
            var acquired = _state.Preferences.FindAll(p => !p.IsCore);
            double total = 0;
            foreach (var p in acquired) total += 1.1 - p.Strength;
            double roll = _random.NextDouble() * total;
            foreach (var p in acquired)
            {
                roll -= 1.1 - p.Strength;
                if (roll <= 0) return p;
            }
            return null;
        }

        private float RandomValue()
        {
            float[] values = { -2f, -1f, 1f, 2f };
            return values[_random.Next(values.Length)];
        }

        private string TakeRandom(List<string> pool)
        {
            int index = _random.Next(pool.Count);
            string item = pool[index];
            pool.RemoveAt(index);
            return item;
        }
    }
}
