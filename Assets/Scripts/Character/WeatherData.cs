using UnityEngine;

namespace LovelyGame.Character
{
    [CreateAssetMenu(menuName = "LovelyGame/Weather")]
    public class WeatherData : ScriptableObject
    {
        public string Id;
        public string[] Tags;
        public float MoodModifier;
    }
}
