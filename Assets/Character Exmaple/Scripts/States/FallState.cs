using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class FallState : IState
    {
        public StateMachine StateMachine { get; set;}
        CharacterController _owner;

        public FallState(CharacterController onwer)
        {
            _owner = onwer;
        }

        public void Enter()
        {
            _owner.Animator.Play("Fall");
        }

        public void Execute()
        {
            if (_owner.Movement.isGround && _owner.ActionReader.MoveAction.x == 0)
            {
                StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                return;
            }

            if (_owner.Movement.isGround && _owner.ActionReader.MoveAction.x != 0)
            {
                StateMachine.ChangeState(CharacterStates.WALK.ToString());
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
