using System;
using UnityEngine;

namespace LovelyGame.Character
{
    public class RelationshipSystem
    {
        private readonly CharacterState _state;
        private readonly CharacterBalance _balance;

        public event Action<int> LevelChanged;

        public RelationshipSystem(CharacterState state, CharacterBalance balance)
        {
            _state = state;
            _balance = balance;
        }

        public int Level
        {
            get
            {
                int level = 0;
                for (int i = 0; i < _balance.LevelThresholds.Length; i++)
                    if (_state.RelationshipPoints >= _balance.LevelThresholds[i]) level = i;
                return level;
            }
        }

        public void Add(float points)
        {
            int before = Level;
            _state.RelationshipPoints = Mathf.Max(0f, _state.RelationshipPoints + points);
            if (Level != before) LevelChanged?.Invoke(Level);
        }

        /// Потеря за отсутствие не опускает ниже начала текущего уровня.
        public void ApplyAbsenceLoss(float points)
        {
            float floor = _balance.LevelThresholds[Level];
            _state.RelationshipPoints = Mathf.Max(floor, _state.RelationshipPoints - points);
        }
    }
}
