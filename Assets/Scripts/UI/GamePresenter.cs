using Breaking_Blocks.Ball;
using Breaking_Blocks.Block;
using Breaking_Blocks.UI;
using UniRx;
using UnityEngine;

namespace Breaking_Blocks.Game
{
    public sealed class GamePresenter : MonoBehaviour
    {
        [SerializeField] private BallPresenter _ballPresenter;
        [SerializeField] private BlockManager _blockManager;
        [SerializeField] private GameUIView _uiView;

        private bool _isGameFinished;

        private void Start()
        {
            _blockManager.OnAllBlocksBroken
                .Subscribe(_ => GameClear())
                .AddTo(this);

            _ballPresenter.OnDead
                .Subscribe(_ => GameOver())
                .AddTo(this);
        }

        private void GameClear()
        {
            if (_isGameFinished) return;

            _isGameFinished = true;
            _uiView.ShowGameClear();
        }

        private void GameOver()
        {
            if (_isGameFinished) return;

            _isGameFinished = true;
            _uiView.ShowGameOver();
        }
    }
}