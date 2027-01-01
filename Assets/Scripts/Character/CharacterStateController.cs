using System;
using UnityEngine;

namespace LovelyGame.Character
{
    public class CharacterStateController : MonoBehaviour
    {
        [SerializeField] private CharacterBalance _balance;
        [SerializeField] private GrowthStageData[] _stages;
        [SerializeField] private WeatherData _weather;
        [SerializeField, Min(0.5f)] private float _tickSeconds = 5f;

        private SaveService _saveService;
        private SaveService _save => _saveService ?? (_saveService = new SaveService());
        private float _timer;
        private bool _paused;

        public CharacterSimulation Simulation { get; private set; }

        /// UI подписывается и перечитывает значения из Simulation.
        public event Action StateChanged;

        private static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        // Подписываться на события Simulation из других объектов можно начиная со Start.
        private void Awake()
        {
            if (_balance == null || _stages == null || _stages.Length == 0)
            {
                Debug.LogError("Assign Balance and Stages", this);
                enabled = false;
                return;
            }

            var saved = _save.Load();
            Simulation = new CharacterSimulation(saved ?? new CharacterState(), _balance, _stages,
                                                 new System.Random());
            Simulation.Weather = _weather;
            if (saved == null) Simulation.Begin(Now);
        }

        private void Start()
        {
            if (Simulation == null) return;
            Simulation.ReturnAfterAbsence(Now);
            Commit();
        }

        private void Update()
        {
            _timer += Mathf.Min(Time.unscaledDeltaTime, 1f);   // пауза считается отдельно
            if (_timer < _tickSeconds) return;

            Simulation.Tick(Now, _timer / 3600f);
            _timer = 0f;
            StateChanged?.Invoke();
        }

        private void OnApplicationPause(bool paused)
        {
            if (Simulation == null) return;
            if (paused)
            {
                Simulation.State.LastSeen = Now;
                _save.Save(Simulation.State);
            }
            else if (_paused)
            {
                _timer = 0f;
                Simulation.ReturnAfterAbsence(Now);
                Commit();
            }
            _paused = paused;
        }

        private void OnApplicationQuit()
        {
            if (Simulation == null) return;
            Simulation.State.LastSeen = Now;
            _save.Save(Simulation.State);
        }

        public bool Interact(InteractionData data)
        {
            if (Simulation == null || !Simulation.Interact(data, Now)) return false;
            Commit();
            return true;
        }

        public void SetWeather(WeatherData weather)
        {
            _weather = weather;
            if (Simulation != null) Simulation.Weather = weather;
        }

        private void Commit()
        {
            _save.Save(Simulation.State);
            StateChanged?.Invoke();
        }

        [ContextMenu("Delete Save (then restart Play)")]
        private void DeleteSave()
        {
            _save.Delete();
            Simulation = null;    // чтобы выход из Play не записал файл заново
            enabled = false;
        }
    }
}
