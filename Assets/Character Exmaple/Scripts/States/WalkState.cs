using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class WalkState : IState
    {
        public StateMachine StateMachine { get; set;}
        //Type _owner;
        CharacterController _owner;

        public WalkState(CharacterController owner)
        {
            _owner = owner;
        }

        public void Enter()
        {
            _owner.Animator.Play("Walk");
            _owner.Movement.SetVelocity(x: _owner.ActionReader.MoveAction.x);
        }

        public void Execute()
        {
            if (!_owner.Movement.isGround)
            {
                StateMachine.ChangeState(CharacterStates.FALL.ToString());
                return;
            }

            if (_owner.ActionReader.MoveAction.x == 0)
            {
                StateMachine.ChangeState(CharacterStates.IDLE.ToString());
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

            if (_owner.ActionReader.RunAction)
            {
                StateMachine.ChangeState(CharacterStates.RUN.ToString());
                return;
            }
            _owner.Movement.SetVelocity(x : _owner.characterProperties.walkSpeed * _owner.ActionReader.MoveAction.x);
        }

        public void Exit()
        {

        }
    }
}
