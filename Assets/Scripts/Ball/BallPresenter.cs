using System;
using UniRx;
using UnityEngine;
using Breaking_Blocks.Input;

namespace Breaking_Blocks.Ball
{
    public class BallPresenter : MonoBehaviour
    {
        [SerializeField] private BallView _view;
        [SerializeField] private float _initialSpeed = 5f;
        [SerializeField] private Transform _startPoint;
        
        [SerializeField] private PlayerInputView _inputView;

        private BallModel _model;
        private bool _isMoving;
        
        private readonly Subject<Unit> _dead = new();

        public IObservable<Unit> OnDead => _dead;

        private void Awake()
        {
            _model = new BallModel(_initialSpeed, Vector2.up);

            Bind();
        }

        private void Start()
        {
            ResetBall();

            Observable.EveryFixedUpdate()
                .Where(_ => _isMoving)
                .Subscribe(_ => Move())
                .AddTo(this);
            
            _inputView.OnLaunchInput
                .Subscribe(_ =>
                {
                    if (_isMoving) return;

                    Launch(new Vector2(1f, 1f));
                })
                .AddTo(this);

            _view.OnBottomWallHit
                .Subscribe(_ =>
                {
                    _isMoving = false;
                    _view.SetActive(false);
                    
                    _dead.OnNext(Unit.Default);

                    // あとでGamePresenterなどに通知するならここからさらに流す
                })
                .AddTo(this);
        }

        private void Bind()
        {
            _view.OnCollisionEntered
                .Subscribe(OnCollision)
                .AddTo(this);
        }

        public void ResetBall()
        {
            _isMoving = false;

            _model.Direction.Value = Vector2.up;

            _view.SetPosition(_startPoint.position);
        }

        public void Launch(Vector2 direction)
        {
            _model.Direction.Value = direction.normalized;
            _isMoving = true;
        }

        private void Move()
        {
            Vector2 velocity = _model.Direction.Value * _model.Speed.Value;

            Vector2 nextPosition =
                _view.Position + velocity * Time.fixedDeltaTime;

            _view.Move(nextPosition);
        }

        private void OnCollision(Collision2D collision)
        {
            ContactPoint2D contact = collision.contacts[0];

            Vector2 reflected =
                Vector2.Reflect(_model.Direction.Value, contact.normal);

            _model.Direction.Value = reflected.normalized;
        }
    }

}