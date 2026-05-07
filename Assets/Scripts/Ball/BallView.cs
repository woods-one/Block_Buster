using System;
using UniRx;
using UnityEngine;

namespace Breaking_Blocks.Ball
{
    /// <summary>
    /// BallのViewクラス
    /// </summary>
    public sealed class BallView : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rigidbody2D;

        private readonly Subject<Collision2D> _collisionEntered = new();
        private readonly Subject<Unit> _bottomWallHit = new();

        public IObservable<Collision2D> OnCollisionEntered => _collisionEntered;
        public IObservable<Unit> OnBottomWallHit => _bottomWallHit;

        public Vector2 Position => _rigidbody2D.position;

        private void Awake()
        {
            if (_rigidbody2D == null)
            {
                _rigidbody2D = GetComponent<Rigidbody2D>();
            }

            _rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
            _rigidbody2D.gravityScale = 0f;
            _rigidbody2D.freezeRotation = true;
            _rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        public void Move(Vector2 nextPosition)
        {
            _rigidbody2D.MovePosition(nextPosition);
        }

        public void SetPosition(Vector2 position)
        {
            _rigidbody2D.position = position;
        }

        public void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("WallBottom"))
            {
                _bottomWallHit.OnNext(Unit.Default);
                return;
            }

            _collisionEntered.OnNext(collision);
        }
    }
}