using System;
using Breaking_Blocks.Ball;
using UniRx;
using UnityEngine;

namespace Breaking_Blocks.Block
{
    public sealed class BlockView : MonoBehaviour
    {
        private readonly Subject<Unit> _hitBall = new();

        public IObservable<Unit> OnHitBall => _hitBall;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent<BallView>(out _) ||
                collision.gameObject.GetComponentInParent<BallView>() != null)
            {
                _hitBall.OnNext(Unit.Default);
            }
        }

        public void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }
    }
}