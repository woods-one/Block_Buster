using System;
using UniRx;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Breaking_Blocks.Input
{    
    public class PlayerInputView : MonoBehaviour
    {
        private readonly Subject<float> _moveInput = new();
        private readonly Subject<Unit> _launchInput = new();

        public IObservable<float> OnMoveInput => _moveInput;
        public IObservable<Unit> OnLaunchInput => _launchInput;

        private void Start()
        {
            Observable.EveryUpdate()
                .Subscribe(_ =>
                {
                    float input = 0f;

                    Keyboard keyboard = Keyboard.current;
                    if (keyboard == null) return;

                    if (keyboard.leftArrowKey.isPressed ||
                        keyboard.aKey.isPressed)
                    {
                        input -= 1f;
                    }

                    if (keyboard.rightArrowKey.isPressed ||
                        keyboard.dKey.isPressed)
                    {
                        input += 1f;
                    }

                    _moveInput.OnNext(input);

                    if (keyboard.spaceKey.wasPressedThisFrame)
                    {
                        _launchInput.OnNext(Unit.Default);
                    }
                })
                .AddTo(this);
        }
    }
}