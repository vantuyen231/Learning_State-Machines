using StateMachines.Obstacles;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

namespace StateMachines.CharacterExample
{
    public class ClimbState : IState
    {
        public StateMachine StateMachine { get; set;}
        CharacterController _owner;
        [SerializeField] private Vector3 _topPoint;
        [SerializeField] private Vector3 _bottomPoint;
        [SerializeField] private Vector3 _topOffset;
        public ClimbState(CharacterController owner)
        {
            _owner = owner;
        }

        public void Enter()
        {
            IClimbable climbable = _owner.Sensor.SensorData.Climbable;
            _topPoint = climbable.GetTopPoint();
            _bottomPoint = climbable.GetBottomPoint();
            float distanceTop = Vector3.Distance(_owner.transform.position, _topPoint);
            float distanceBottom = Vector3.Distance(_owner.transform.position,_bottomPoint);
            bool isBottom = distanceBottom < distanceTop;

            if (isBottom)
            {
                if (_owner.ActionReader.MoveAction.y < 0)
                {
                    StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                    return;
                }
            }
            else
            {
                if (_owner.ActionReader.MoveAction.y > 0)
                {
                    StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                    return;
                }
            }

            _topOffset = 1.3f *Vector3.down;

            _owner.Animator.Play("Climb");
            _owner.Movement.SimulatedRb(false);

            _owner.transform.position = isBottom ? _bottomPoint : _topPoint + _topOffset;



            _owner.AnimationEvents.OnEvent1 += AnimateUp;
            _owner.AnimationEvents.OnEvent2 += AnimateDown;
            _owner.AnimationEvents.OnEvent3 += AnimateUp;
            _owner.AnimationEvents.OnEvent4 += AnimateDown;
        }

        public void Execute()
        {
            //if (_owner.Sensor.SensorData.Climbable == null)
            //{
            //    StateMachine.ChangeState(CharacterStates.IDLE.ToString());
            //    return;
            //}
            if (_owner.ActionReader.MoveAction.y == 0)
            {
                _owner.Animator.speed = 0;
            }else
            {
                _owner.Animator.speed = 1;
            }
        }

        public void Exit()
        {
            _owner.Movement.SimulatedRb(true);
            _owner.AnimationEvents.OnEvent1 -= AnimateUp;
            _owner.AnimationEvents.OnEvent2 -= AnimateDown;
            _owner.AnimationEvents.OnEvent3 -= AnimateUp;
            _owner.AnimationEvents.OnEvent4 -= AnimateDown;
        }

        public void AnimateUp()
        {
            if (_owner.ActionReader.MoveAction.y > 0)
            {
                _owner.transform.position += 0.5f * Vector3.up;
                float distance = Vector3.Distance(_owner.transform.position, _topPoint + _topOffset);
                if (distance <= 0.5f)
                {
                    _owner.transform.position = _topPoint;
                    _owner.Movement.SimulatedRb(true);
                    StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                    return;
                }

            }
        }

        public void AnimateDown()
        {
            if (_owner.ActionReader.MoveAction.y < 0)
            {
                _owner.transform.position += 0.5f * Vector3.down;
                float distance = Vector3.Distance(_owner.transform.position, _bottomPoint);
                if (distance <= 0.5f)
                {
                    _owner.transform.position = _bottomPoint;
                    _owner.Movement.SimulatedRb(true);
                    StateMachine.ChangeState(CharacterStates.IDLE.ToString());
                    return;
                }
            }
        }
    }
}
