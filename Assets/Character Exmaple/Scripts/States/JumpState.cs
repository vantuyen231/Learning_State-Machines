using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class JumpState : IState
    {
        public StateMachine StateMachine { get; set;}
        CharacterController _owner;

        public JumpState(CharacterController owner)
        {
            _owner = owner;
        }

        public void Enter()
        {
            _owner.Animator.Play("Jump");
            _owner.Movement.SetVelocity(y: _owner.Movement.jumpSpeed);
        }

        public void Execute()
        {
            if (_owner.Movement.Velocity.y <= 0)
            {
                StateMachine.ChangeState(CharacterStates.FALL.ToString());
                return;
            }

            _owner.Movement.SetVelocity(x:
                _owner.ActionReader.MoveAction.x * _owner.Movement.runSpeed);
        }

        public void Exit()
        {

        }
    }
}
