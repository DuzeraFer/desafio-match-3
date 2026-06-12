using Gazeus.DesafioMatch3.Controllers;
using Gazeus.DesafioMatch3.Models;
using Gazeus.DesafioMatch3.Systems;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public class BoardComboView : MonoBehaviour
    {
        [Header("Particle")]
        [SerializeField] private ParticleSystem _particleSystem;

        [Header("Scale")]
        [SerializeField, Min(0f)] private float _minScale = 0.25f;
        [SerializeField, Min(0f)] private float _maxScale = 1.5f;
        [SerializeField, Min(0f)] private float _scaleIncrement = 0.2f;
        [SerializeField, Min(0f)] private float _decaySpeed = 0.5f;

        private float _currentScale;
        private bool _eventsBound;
        private GameController _gameController;
        private float MinScale => Mathf.Min(_minScale, _maxScale);
        private float MaxScale => Mathf.Max(_minScale, _maxScale);

        private void OnEnable()
        {
            ResetParticle();
            BindEvents();
        }

        private void Start()
        {
            BindEvents();
        }

        private void OnDisable()
        {
            UnbindEvents();
        }

        private void OnDestroy()
        {
            UnbindEvents();
        }

        private void Update()
        {
            if (!_eventsBound)
                BindEvents();

            DecayScale();
        }

        private void BindEvents()
        {
            if (_eventsBound || UISystem.GameController == null)
                return;

            _gameController = UISystem.GameController;
            _gameController.OnMatch += OnMatch;
            _gameController.OnGameStarted += ResetParticle;
            _gameController.OnGameFinished += ResetParticle;
            _gameController.OnGameRestarted += ResetParticle;
            _eventsBound = true;
        }

        private void UnbindEvents()
        {
            if (!_eventsBound)
                return;

            if (_gameController != null)
            {
                _gameController.OnMatch -= OnMatch;
                _gameController.OnGameStarted -= ResetParticle;
                _gameController.OnGameFinished -= ResetParticle;
                _gameController.OnGameRestarted -= ResetParticle;
            }

            _gameController = null;
            _eventsBound = false;
        }

        private void OnMatch(BoardSequence boardSequence)
        {
            if (_particleSystem == null || boardSequence == null)
                return;

            _currentScale = Mathf.Clamp(_currentScale + _scaleIncrement, MinScale, MaxScale);
            ApplyScale();

            if (!_particleSystem.isPlaying)
                _particleSystem.Play(true);
        }

        private void DecayScale()
        {
            if (_particleSystem == null || Mathf.Approximately(_currentScale, MinScale))
                return;

            float nextScale = Mathf.MoveTowards(_currentScale, MinScale, _decaySpeed * Time.deltaTime);
            if (Mathf.Approximately(nextScale, _currentScale))
                return;

            _currentScale = nextScale;
            ApplyScale();

            if (Mathf.Approximately(_currentScale, MinScale))
                _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void ResetParticle()
        {
            _currentScale = MinScale;
            ApplyScale();

            if (_particleSystem != null)
                _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void ApplyScale()
        {
            if (_particleSystem == null)
                return;

            _particleSystem.transform.localScale = Vector3.one * _currentScale;
        }
    }
}
