using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class CharacterController : MonoBehaviour
    {
        [field: SerializeField] public CharacterProperties characterProperties { get; private set; }
        [field: SerializeField] public CharacterActionReader ActionReader { get; private set; }
        [field: SerializeField] public CharacterMovement Movement { get; private set; }
        [field: SerializeField] public CharacterSensor Sensor { get; private set; }
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public CharacterAnimationEvents AnimationEvents { get; private set; }

        [field: SerializeField] public StateMachine StateMachine { get; private set; }
        [SerializeField] private bool showRayLine;
        [SerializeField] private GameObject PushCollider;

        private void Awake()
        {
            Movement = new CharacterMovement(characterProperties, GetComponent<Rigidbody2D>(), PushCollider);
            Sensor = new CharacterSensor(this);
            StateMachine = new StateMachine();

            StateMachine.AddState(CharacterStates.IDLE.ToString(), new IdleState(this));
            StateMachine.AddState(CharacterStates.WALK.ToString(), new WalkState(this));
            StateMachine.AddState(CharacterStates.JUMP.ToString(), new JumpState(this));
            StateMachine.AddState(CharacterStates.FALL.ToString(), new FallState(this));
            StateMachine.AddState(CharacterStates.CROUCH.ToString(), new CrouchState(this));
            StateMachine.AddState(CharacterStates.ROLL.ToString(), new RollState(this));
            StateMachine.AddState(CharacterStates.RUN.ToString(), new RunState(this));
            StateMachine.AddState(CharacterStates.PUSH_PULL_IDLE.ToString(), new PushPullIdleState(this));
            StateMachine.AddState(CharacterStates.PUSH.ToString(), new PushState(this));
            StateMachine.AddState(CharacterStates.PULL.ToString(), new PullState(this));
            StateMachine.AddState(CharacterStates.CLIMB.ToString(), new ClimbState(this));
        }

        private void Start()
        {
            StateMachine.ChangeState(CharacterStates.IDLE.ToString());
        }
        private void OnEnable()
        {
            ActionReader.OnEnable();
        }

        private void Update()
        {
            ActionReader.OnUpdate();
            Movement.OnUpdate();
            Sensor.OnUpdate();
            StateMachine.Update();
            //if (ActionReader.MoveAction.x == 0)
            //{
            //    Animator.Play("Idle");
            //}else
            //{
            //    Animator.Play("Walk");
            //}

            //Movement.SetVelocity(x: ActionReader.MoveAction.x);
        }

        private void OnDisable()
        {
            ActionReader.OnDisable();
            Sensor.OnDisable();
        }

        private void OnDrawGizmos()
        {
            if(!showRayLine) return;
            Movement.DrawRay();
            Sensor.DebugRay();
        }
    }
}