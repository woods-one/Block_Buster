using UniRx;
using UnityEngine;

namespace Breaking_Blocks.Ball
{
    /// <summary>
    /// BallのModelクラス
    /// </summary>
    public sealed class BallModel
    {
        public ReactiveProperty<float> Speed { get; }
        public ReactiveProperty<Vector2> Direction { get; }

        public BallModel(float speed, Vector2 direction)
        {
            Speed = new ReactiveProperty<float>(speed);
            Direction = new ReactiveProperty<Vector2>(direction.normalized);
        }
    }
}
