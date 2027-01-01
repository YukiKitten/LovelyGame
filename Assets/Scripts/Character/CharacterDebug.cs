using UnityEngine;

namespace LovelyGame.Character
{
    /// Временный компонент для проверки без UI. Перед релизом удалить.
    public class CharacterDebug : MonoBehaviour
    {
        [SerializeField] private CharacterStateController _controller;
        [SerializeField] private InteractionData _interaction;
        [SerializeField] private float _hoursAway = 24f;

        private void Start()
        {
            var simulation = _controller.Simulation;
            if (simulation == null) return;
            simulation.Preferences.Appeared += p => Debug.Log($"Appeared: {p.Tag} {p.Value}");
            simulation.Preferences.Changed += p => Debug.Log($"Changed: {p.Tag} {p.Value}");
            simulation.Preferences.Disappeared += p => Debug.Log($"Disappeared: {p.Tag}");
            simulation.Relationship.LevelChanged += level => Debug.Log($"Level: {level}");
            simulation.Grown += stage => Debug.Log($"Grown: {stage.DisplayName}");
        }

        [ContextMenu("Interact")]
        private void Interact()
        {
            if (!_controller.Interact(_interaction)) Debug.Log("Interaction is not available");
            Print();
        }

        [ContextMenu("Simulate Absence")]
        private void SimulateAbsence()
        {
            var state = _controller.Simulation.State;
            long shift = (long)(_hoursAway * 3600f);
            state.LastSeen -= shift;
            state.CreatedAt -= shift;
            _controller.Simulation.ReturnAfterAbsence(System.DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            Print();
        }

        [ContextMenu("Print State")]
        private void Print() => Debug.Log(JsonUtility.ToJson(_controller.Simulation.State, true));
    }
}
