using System;
using UnityEngine;

namespace LovelyGame.Character
{
    [Serializable]
    public struct NeedChange
    {
        public NeedType Need;
        public float Amount;
    }

    /// Действие, еда, подарок или предмет.
    [CreateAssetMenu(menuName = "LovelyGame/Interaction")]
    public class InteractionData : ScriptableObject
    {
        public string Id;                 // не менять после релиза: используется в сохранении
        public string DisplayName;
        public string[] Tags;
        public NeedChange[] NeedChanges;
        public float Mood = 5f;
        public float RelationshipPoints = 5f;
    }
}
