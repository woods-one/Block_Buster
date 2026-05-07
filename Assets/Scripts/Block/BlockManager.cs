using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
namespace Breaking_Blocks.Block
{
    public sealed class BlockManager : MonoBehaviour
    {
        [Header("Prefab")]
        [SerializeField] private BlockPresenter _blockPrefab;

        [Header("Grid")]
        [SerializeField] private int _rowCount = 4;
        [SerializeField] private int _columnCount = 7;
        [SerializeField] private Vector2 _startPosition = new Vector2(-3f, 2f);
        [SerializeField] private Vector2 _spacing = new Vector2(1f, 0.5f);

        [Header("Parent")]
        [SerializeField] private Transform _blockParent;

        private readonly List<BlockPresenter> _blocks = new();
        private readonly ReactiveProperty<int> _activeBlockCount = new();
        private readonly Subject<Unit> _allBlocksBroken = new();

        public IReadOnlyReactiveProperty<int> ActiveBlockCount => _activeBlockCount;
        public IObservable<Unit> OnAllBlocksBroken => _allBlocksBroken;

        private void Start()
        {
            GenerateBlocks();
        }

        public void GenerateBlocks()
        {
            ClearBlocks();

            Transform parent = _blockParent != null ? _blockParent : transform;

            for (int row = 0; row < _rowCount; row++)
            {
                for (int column = 0; column < _columnCount; column++)
                {
                    Vector2 localPosition = new Vector2(
                        _startPosition.x + column * _spacing.x,
                        _startPosition.y - row * _spacing.y
                    );

                    BlockPresenter block = Instantiate(
                        _blockPrefab,
                        parent
                    );

                    block.transform.localPosition = localPosition;
                    block.transform.localRotation = Quaternion.identity;
                    
                    block.OnBroken
                        .Subscribe(_ => OnBlockBroken())
                        .AddTo(this);

                    _blocks.Add(block);
                }
            }

            _activeBlockCount.Value = _blocks.Count;
        }

        public void RespawnAllBlocks()
        {
            foreach (BlockPresenter block in _blocks)
            {
                block.Respawn();
            }

            _activeBlockCount.Value = _blocks.Count;
        }

        public int GetActiveBlockCount()
        {
            return _activeBlockCount.Value;
        }

        private void OnBlockBroken()
        {
            _activeBlockCount.Value--;

            if (_activeBlockCount.Value <= 0)
            {
                _allBlocksBroken.OnNext(Unit.Default);
            }
        }

        private void ClearBlocks()
        {
            foreach (BlockPresenter block in _blocks)
            {
                if (block != null)
                {
                    Destroy(block.gameObject);
                }
            }

            _blocks.Clear();
            _activeBlockCount.Value = 0;
        }
    }
}