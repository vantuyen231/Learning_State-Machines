using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class RollState : IState
    {
        public StateMachine StateMachine { get; set;}
        CharacterController _owner;

        public RollState(CharacterController owner)
        {
            _owner = owner;
        }

        public void Enter()
        {
            _owner.Animator.Play("Crouch.Roll");
        }

        public void Execute()
        {
            if (!_owner.Movement.isGround)
            {
                StateMachine.ChangeState(CharacterStates.FALL.ToString());
                return;
            }

            AnimatorStateInfo stateInfo = _owner.Animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.IsName("Roll") && stateInfo.normalizedTime >= 0.95f)
            {
                StateMachine.ChangeState(CharacterStates.CROUCH.ToString());
            }

            _owner.Movement.SetVelocity(x: _owner.ActionReader.MoveAction.x * _owner.Movement.rollSpeed);
        }

        public void Exit()
        {

        }
    }
}
