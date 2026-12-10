using StateMachines.Obstacles;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

namespace StateMachines.CharacterExample
{
    [Serializable]
    public class SensorData
    {
        [SerializeField] public bool HaveHeadObstacle;
        [SerializeField] public bool HaveClimbable;
        [SerializeField] public RaycastHit2D PushPullHit;
        [SerializeField] public bool HavePushPull;
        [SerializeField] public IPullable Pullable;
        [SerializeField] public IClimbable Climbable;
    }

    [Serializable]
    public class CharacterSensor
    {
        [field: SerializeField] public CharacterController Ower { get; private set; }
        [field: SerializeField] public SensorData SensorData { get; private set; }
        [SerializeField] public CrouchSensor _crouchSensor;
        [SerializeField] public PullSensor _pullSensor;
        [SerializeField] public ClimbSensor _climbSensor;
        [SerializeField] private float pushPullRayLength;
        [SerializeField] private LayerMask obstacles;

        public void OnUpdate()
        {
            SensorData.PushPullHit = Physics2D.Raycast(Ower.transform.position, Ower.Movement.facingDirection * Vector2.right, pushPullRayLength, obstacles);
            if (SensorData.PushPullHit.collider != null)
            {
                SensorData.HavePushPull = true;
            }else
            {
                SensorData.HavePushPull = false;
            }
        }

        public CharacterSensor(CharacterController owner)
        {
            Ower = owner;
            SensorData = new SensorData();
            _crouchSensor = Ower.GetComponentInChildren<CrouchSensor>();
            _pullSensor = Ower.GetComponentInChildren<PullSensor>();
            _climbSensor = Ower.GetComponentInChildren<ClimbSensor>();
            pushPullRayLength = Ower.characterProperties.pushPullRayLength;
            obstacles = Ower.characterProperties.whatIsGround;

            _crouchSensor.OnCrouchSensorChanged += UpdateCrouchSensor;
            _pullSensor.OnPullSensorChanged += UpdatePullSensor;
            _climbSensor.OnClimbableSensorChanged += UpdateClimbSensor;
        }

        private void UpdateCrouchSensor(List<GameObject> _obstacles)
        {
            SensorData.HaveHeadObstacle = _obstacles.Count == 0 ? false: true;
        }

        private void UpdatePullSensor(IPullable pullable)
        {
            SensorData.Pullable = pullable;
        }

        private void UpdateClimbSensor(IClimbable climbable)
        {
            SensorData.Climbable = climbable;
            if (climbable != null)
                SensorData.HaveClimbable = true;
            else 
                SensorData.HaveClimbable = false;
        }

        public IPullable GetPullable()
        {
            return SensorData.Pullable;
        }

        public IPushable GetPushable()
        {
            //my code
            //if (SensorData.PushPullHit.collider != null)
            //{
            //    IPushable iPushable = SensorData.PushPullHit.collider.GetComponent<IPushable>();
            //    if(iPushable ==  null)return null;
            //    return iPushable;
            //}
            //return null;

            //lucas
            IPushable pushableFound = null;
            if (SensorData.PushPullHit)
            {
                SensorData.PushPullHit.collider.TryGetComponent(out pushableFound);
            }
            return pushableFound;
        }

        public void DebugRay()
        {
            if (!Application.isPlaying)
            {
                return;
            }
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(Ower.transform.position, Ower.transform.position + new Vector3(Ower.Movement.facingDirection * pushPullRayLength, 0f, 0f));
        }

        public void OnDisable()
        {
            _crouchSensor.OnCrouchSensorChanged -= UpdateCrouchSensor;
            _pullSensor.OnPullSensorChanged -= UpdatePullSensor;
            _climbSensor.OnClimbableSensorChanged -= UpdateClimbSensor;
        }
    }
}
