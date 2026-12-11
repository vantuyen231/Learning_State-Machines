using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class ClimbState : IState
    {
        public StateMachine StateMachine { get; set;}
        CharacterController _owner;

        public ClimbState(CharacterController owner)
        {
            _owner = owner;
        }

        public void Enter()
        {
            _owner.Animator.Play("Climb");
            _owner.Movement.SimulatedRb(false);
            _owner.AnimationEvents.OnEvent1 += AnimateUp;
            _owner.AnimationEvents.OnEvent3 += AnimateUp;
            _owner.AnimationEvents.OnEvent2 += AnimateDown;
            _owner.AnimationEvents.OnEvent4 += AnimateDown;
        }

        public void Execute()
        {
            //if (_owner.Sensor.SensorData.Climbable == null)
            //{
            //    StateMachine.ChangeState(CharacterStates.IDLE.ToString());
            //    return;
            //}
        }

        public void Exit()
        {
            _owner.Movement.SimulatedRb(true);
            _owner.AnimationEvents.OnEvent1 -= AnimateUp;
            _owner.AnimationEvents.OnEvent3 -= AnimateUp;
        }

        public void AnimateUp()
        {
            if (_owner.ActionReader.MoveAction.y > 0)
            {
                _owner.transform.position += 0.5f * Vector3.up;
                
            }
        }

        public void AnimateDown()
        {
            if (_owner.ActionReader.MoveAction.y < 0)
            {
                _owner.transform.position += 0.5f * Vector3.down;

            }
        }
    }
}
