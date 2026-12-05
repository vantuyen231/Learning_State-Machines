using UnityEngine;

namespace StateMachines
{
    [CreateAssetMenu(fileName = "CharacterProperties", menuName = "Scriptable Objects/CharacterProperties")]
    public class CharacterProperties : ScriptableObject
    {
        public LayerMask whatIsGround;

        [Header("Movement Data")]
        public float walkSpeed;
        public float jumpSpeed;
        public float crouchSpeed;
        public float rollSpeed;
        public float runSpeed;
        public float pushSpeed;

        [Header("Sensor Data")]
        public float distanseGround;
        public float pushPullRayLength;
    }
}
