using UnityEngine;

namespace StateMachines
{
    [CreateAssetMenu(fileName = "CharacterProperties", menuName = "Scriptable Objects/CharacterProperties")]
    public class CharacterProperties : ScriptableObject
    {
        public LayerMask whatIsGround;
        public float distanseGround;
        [Header("Movement Data")]
        public float walkSpeed;
        public float jumpSpeed;
        public float crouchSpeed;
        public float rollSpeed;
    }
}
