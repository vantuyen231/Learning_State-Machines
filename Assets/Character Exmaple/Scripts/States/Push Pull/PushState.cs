using StateMachines.Obstacles;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

namespace StateMachines.CharacterExample
{
    public class PushState : IState
    {
        public StateMachine StateMachine { get; set;}
        CharacterController _owner;

        [SerializeField] private float _enteringDirection;
        [SerializeField] private IPushable _pushableObstacle;

        public PushState(CharacterController owner)
        {
            _owner = owner;
        }

        public void Enter()
        {
            _enteringDirection = _owner.Movement.facingDirection;
            _pushableObstacle = _owner.Sensor.GetPushable();

            if (_pushableObstacle == null)
            {
                StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                _owner.Movement.SetHandsCollision(false);
                return;
            }

            _owner.Animator.Play("Push Pull.Push");
            _pushableObstacle.GetPush(true);
            _owner.Movement.SetHandsCollision(true);
        }

        public void Execute()
        {
            if (_owner.Sensor.GetPushable() == null)
            {
                StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.x == -_enteringDirection)
            {
                StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.x == 0)
            {
                StateMachine.ChangeState(CharacterStates.PUSH_PULL_IDLE.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.x == _enteringDirection)
            {
                _owner.Movement.SetVelocity(x: _owner.ActionReader.MoveAction.x * _owner.Movement.pushSpeed);
                return;
            }
        }

        public void Exit()
        {
            _pushableObstacle.GetPush(false);
            _owner.Movement.SetHandsCollision(false);
        }
    }
}
