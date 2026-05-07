using UniRx;

namespace Breaking_Blocks.Player
{

    public sealed class PlayerModel
    {
        public ReactiveProperty<float> MoveSpeed { get; }

        public PlayerModel(float moveSpeed)
        {
            MoveSpeed = new ReactiveProperty<float>(moveSpeed);
        }
    }
}