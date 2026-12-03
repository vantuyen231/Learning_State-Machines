using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class CrouchState : IState
    {
        public StateMachine StateMachine { get; set;}
        CharacterController _owner;

        public CrouchState(CharacterController owner)
        {
            _owner = owner;
        }

        public void Enter()
        {
            _owner.Animator.Play("Crouch.Crouch Idle");
            _owner.Movement.SetCrouch(true);
            _owner.Movement.SetVelocity(x: 0);
        }

        public void Execute()
        {
            if (!_owner.Movement.isGround)
            {
                StateMachine.ChangeState(CharacterStates.FALL.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.y >= 0 &&
                _owner.ActionReader.MoveAction.x == 0 &&
                !_owner.Sensor.SensorData.HaveHeadObstacle)
            {
                StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.y >= 0 &&
                _owner.ActionReader.MoveAction.x != 0 &&
                !_owner.Sensor.SensorData.HaveHeadObstacle)
            {
                StateMachine.ChangeState(CharacterStates.WALK.ToString());
                return;
            }

            if (_owner.ActionReader.RollAction &&
                _owner.Movement.Velocity.x != 0)
            {
                StateMachine.ChangeState(CharacterStates.ROLL.ToString());
                return;
            }
           
            if (_owner.ActionReader.MoveAction.x != 0)
            {
                _owner.Animator.Play("Crouch.CrouchWalk");
                _owner.Movement.SetVelocity(x: _owner.ActionReader.MoveAction.x * _owner.Movement.crouchSpeed);
            }else
            {
                _owner.Animator.Play("Crouch.Crouch Idle");
            }
        }

        public void Exit()
        {
            _owner.Movement.SetCrouch(false);
        }
    }
}
