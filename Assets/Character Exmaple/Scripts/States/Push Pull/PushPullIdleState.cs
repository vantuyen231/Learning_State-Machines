using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class PushPullIdleState : IState
    {
        public StateMachine StateMachine { get; set;}
        CharacterController _owner;

        public PushPullIdleState(CharacterController owner)
        {
            _owner = owner;
        }

        public void Enter()
        {
            _owner.Animator.Play("Push Pull.Push Pull Idle");
            Vector2 warpPosition = 
                _owner.Sensor.SensorData.PushPullHit.point 
                + _owner.Movement.facingDirection * Vector2.left * 0.65f;
            _owner.transform.position = warpPosition;
        }

        public void Execute()
        {
            if (_owner.ActionReader.InteractAction)
            {
                StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.x == -_owner.Movement.facingDirection
                && _owner.Sensor.GetPullable() != null)
            {
                StateMachine.ChangeState(CharacterStates.PULL.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.x == -_owner.Movement.facingDirection
                && _owner.Sensor.GetPullable() == null)
            {
                StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                return;
            }

            if (_owner.Sensor.GetPushable() == null)
            {
                StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.x == _owner.Movement.facingDirection)
            {
                StateMachine.ChangeState(CharacterStates.PUSH.ToString());
                return;
            }
        }

        public void Exit()
        {

        }
    }
}
