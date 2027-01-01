using System;
using UnityEngine;

namespace LovelyGame.Character
{
    public class NeedsSystem
    {
        private readonly CharacterState _state;
        private readonly CharacterBalance _balance;

        public NeedsSystem(CharacterState state, CharacterBalance balance)
        {
            _state = state;
            _balance = balance;
            foreach (var settings in balance.Needs) Get(settings.Type);
        }

        public NeedValue Get(NeedType type)
        {
            var need = _state.Needs.Find(n => n.Type == type);
            if (need == null) _state.Needs.Add(need = new NeedValue { Type = type });
            return need;
        }

        public void Change(NeedType type, float amount)
        {
            var need = Get(type);
            need.Value = Mathf.Clamp(need.Value + amount, 0f, 100f);
        }

        public void Decay(float hours, float floor = 0f)
        {
            foreach (var settings in _balance.Needs)
            {
                var need = Get(settings.Type);
                // Если значение уже ниже пола, отсутствие не должно его поднимать.
                float min = Math.Min(need.Value, floor);
                need.Value = Mathf.Max(min, need.Value - settings.DecayPerHour * hours);
            }
        }

        public float MoodPenalty()
        {
            float penalty = 0f;
            foreach (var settings in _balance.Needs)
            {
                if (settings.Threshold <= 0f) continue;
                float lack = Mathf.Clamp01((settings.Threshold - Get(settings.Type).Value) / settings.Threshold);
                penalty += lack * settings.MaxMoodPenalty;
            }
            return penalty;
        }
    }
}
