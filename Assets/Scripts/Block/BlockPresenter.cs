using System;
using UniRx;
using UnityEngine;

namespace Breaking_Blocks.Block 
{
    public sealed class BlockPresenter : MonoBehaviour
    {
        [SerializeField] private BlockView _view;

        private readonly Subject<BlockPresenter> _broken = new();

        public IObservable<BlockPresenter> OnBroken => _broken;

        public bool IsActive => gameObject.activeSelf;

        private void Awake()
        {
            if (_view == null)
            {
                _view = GetComponent<BlockView>();
            }

            _view.OnHitBall
                .Subscribe(_ => Break())
                .AddTo(this);
        }

        public void Break()
        {
            if (!IsActive) return;

            _view.SetActive(false);
            _broken.OnNext(this);
        }

        public void Respawn()
        {
            _view.SetActive(true);
        }
    }
}