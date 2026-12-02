using System;
using UnityEngine;

namespace StateMachines.CharacterExample
{
    [Serializable]
    public class SensorData
    {
        [SerializeField] public bool isCrouchSensor;
    }

    [Serializable]
    public class CharacterSensor
    {
        CharacterController _owner;
        public CharacterSensor(CharacterController owner)
        {
            _owner = owner;
            
        }
    }
}
