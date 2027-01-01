using UnityEngine;

namespace LovelyGame.Character
{
    [CreateAssetMenu(menuName = "LovelyGame/Growth Stage")]
    public class GrowthStageData : ScriptableObject
    {
        public string DisplayName;
        public bool CanInteract = true;          // выключить для яйца

        [Header("Условия перехода В эту стадию")]
        public float MinAgeHours;
        public int MinRelationshipLevel;

        [Header("Что происходит со вкусами при переходе")]
        [Min(0)] public int AppearMin;
        [Min(0)] public int AppearMax = 2;
        [Min(0)] public int DisappearMin;
        [Min(0)] public int DisappearMax = 1;
        public string[] NewTags;
        [Range(0f, 1f)] public float CoreChangeChance;
    }
}
