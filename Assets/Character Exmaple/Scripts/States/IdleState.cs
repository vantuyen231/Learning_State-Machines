using StateMachines.Obstacles;
using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class IdleState : IState
    {
        public StateMachine StateMachine { get; set;}
        //Type _owner;
        CharacterController _owner;

        public IdleState(CharacterController owner)
        {
            _owner = owner;
        }

        public void Enter()
        {
            _owner.Animator.Play("Idle");
            _owner.Movement.SetVelocity(x: 0);
        }

        public void Execute()
        {
            if (!_owner.Movement.isGround)
            {
                StateMachine.ChangeState(CharacterStates.FALL.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.x != 0)
            {
                StateMachine.ChangeState(CharacterStates.WALK.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.y < 0)
            {
                StateMachine.ChangeState(CharacterStates.CROUCH.ToString());
                return;
            }

            if (_owner.ActionReader.JumpAction)
            {
                StateMachine.ChangeState(CharacterStates.JUMP.ToString());
                return;
            }

            if (_owner.Sensor.SensorData.Climbable != null
                && _owner.ActionReader.MoveAction.y != 0)
            {
                StateMachine.ChangeState(CharacterStates.CLIMB.ToString());
                return;
            }

            IPushable pushable = _owner.Sensor.GetPushable();
            if (_owner.ActionReader.InteractAction && pushable != null)
            {
                StateMachine.ChangeState(CharacterStates.PUSH_PULL_IDLE.ToString());
                return;
            }
        }

        public void Exit()
        {

        }
    }
}
