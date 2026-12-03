using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class RunState : IState
    {
        public StateMachine StateMachine { get; set;}
        CharacterController _owner;

        public RunState(CharacterController owner)
        {
            _owner = owner;
        }

        public void Enter()
        {
            _owner.Animator.Play("Run");
        }

        public void Execute()
        {
            if (!_owner.Movement.isGround)
            {
                StateMachine.ChangeState(CharacterStates.FALL.ToString());
                return;
            }

            if (!_owner.ActionReader.RunAction)
            {
                StateMachine.ChangeState(CharacterStates.WALK.ToString());
                return;
            }

            if (!_owner.ActionReader.RunAction && _owner.ActionReader.MoveAction.x == 0)
            {
                StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                return;
            }

            if (_owner.ActionReader.JumpAction)
            {
                StateMachine.ChangeState(CharacterStates.JUMP.ToString());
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
