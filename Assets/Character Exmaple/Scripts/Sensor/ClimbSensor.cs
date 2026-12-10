using StateMachines.Obstacles;
using System;
using UnityEngine;

namespace StateMachines.CharacterExample
{
    public class ClimbSensor : MonoBehaviour
    {
        public bool _haveClimbable;
        IClimbable _climbable;
        public event Action<IClimbable> OnClimbableSensorChanged;
        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<IClimbable>(out IClimbable climbable))
            {
                Debug.Log(gameObject.name +":"+ other.gameObject.name);
                _climbable = climbable;
                _haveClimbable = true;
                OnClimbableSensorChanged?.Invoke(_climbable);
            }
        }

        public void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent<IClimbable>(out IClimbable climbable))
            {
                _climbable = null;
                _haveClimbable = false;
                OnClimbableSensorChanged?.Invoke(null);
            }
        }
    }
}
