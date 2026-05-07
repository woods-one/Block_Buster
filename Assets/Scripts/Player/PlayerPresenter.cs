using Breaking_Blocks.Input;
using UniRx;
using UnityEngine;

namespace Breaking_Blocks.Player
{
    public sealed class PlayerPresenter : MonoBehaviour
    {
        [SerializeField] private PlayerView _view;
        [SerializeField] private PlayerInputView _inputView;
        [SerializeField] private float _moveSpeed = 8f;

        [Header("Move Limit")]
        [SerializeField] private float _minX = -3.5f;
        [SerializeField] private float _maxX = 3.5f;

        private PlayerModel _model;
        private float _moveInput;

        private void Awake()
        {
            _model = new PlayerModel(_moveSpeed);
        }

        private void Start()
        {
            _inputView.OnMoveInput
                .Subscribe(input =>
                {
                    _moveInput = input;
                })
                .AddTo(this);

            Observable.EveryFixedUpdate()
                .Subscribe(_ => Move())
                .AddTo(this);
        }

        private void Move()
        {
            Vector2 nextPosition = _view.Position;

            nextPosition.x +=
                _moveInput * _model.MoveSpeed.Value * Time.fixedDeltaTime;

            nextPosition.x = Mathf.Clamp(nextPosition.x, _minX, _maxX);

            _view.Move(nextPosition);
        }
    }
}