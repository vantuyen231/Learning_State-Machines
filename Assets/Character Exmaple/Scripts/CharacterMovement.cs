using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace StateMachines.CharacterExample
{
    [Serializable]
    public class CharacterMovement
    {
        [Header("Information Speed")]
        [field: SerializeField] public float walkSpeed          { get; private set; }
        [field: SerializeField] public float jumpSpeed          { get; private set; }
        [field: SerializeField] public float crouchSpeed        { get; private set; }
        [field: SerializeField] public float rollSpeed          { get; private set; }
        [field: SerializeField] public float runSpeed           { get; private set; }
        [field: SerializeField] public float pushSpeed { get; private set; }

        [Header("Information Physic Char")]
        [field: SerializeField] public Vector2 Velocity { get; private set; }
        [field: SerializeField] public Rigidbody2D Rigidbody    { get; private set; }
        [SerializeField] private CapsuleCollider2D capsuleCollider;
        [field: SerializeField] public float facingDirection { get; private set; }
        [field: SerializeField] public GameObject _handCollider { get; private set; }

        [Header("Information Bool")]
        [field: SerializeField] public bool isFlip = false;
        [field: SerializeField] public bool isGround            { get; private set; }

        [Header("Information Distanse")]
        [SerializeField] protected float distanseGround;
        [SerializeField] protected float pushPullRayLength;
        [SerializeField] protected LayerMask whatIsGround;

        public CharacterMovement(CharacterProperties characterProperties, Rigidbody2D rigidbody, GameObject handCollider)
        {
            walkSpeed       = characterProperties.walkSpeed;
            jumpSpeed       = characterProperties.jumpSpeed;
            crouchSpeed     = characterProperties.crouchSpeed;
            rollSpeed       = characterProperties.rollSpeed;
            runSpeed        = characterProperties.runSpeed;
            pushSpeed       = characterProperties.pushSpeed;
            distanseGround  = characterProperties.distanseGround;
            pushPullRayLength = characterProperties.pushPullRayLength;
            whatIsGround    = characterProperties.whatIsGround;
            Rigidbody       = rigidbody;
            facingDirection = 1;
            capsuleCollider = Rigidbody.GetComponent<CapsuleCollider2D>();
            _handCollider   = handCollider;
        }

        #region Code Lucas
        public void OnUpdate()
        {
            isGround = Physics2D.Raycast(Rigidbody.transform.position, Vector2.down, distanseGround, whatIsGround);
            Velocity = Rigidbody.linearVelocity;
        }

        public void SetVelocity(float x, float y, bool ignoreFlip = false)
        {
            if (x > 0)
            {
                if (!ignoreFlip)
                {
                    Rigidbody.transform.localScale = new Vector3(1, 1, 1);
                    facingDirection = 1;
                }
            }
            else if (x < 0)
            {
                if (!ignoreFlip)
                {
                    Rigidbody.transform.localScale = new Vector3(-1, 1, 1);
                    facingDirection = -1;
                }
            }
            Rigidbody.linearVelocity = new Vector2(x, y);
        }

        public void SetVelocity(float? x = null, float? y = null, bool? ignoreFlip = false)
        {
            Vector2 currentVelocity = Rigidbody.linearVelocity;
            float newX = x ?? currentVelocity.x;
            float newY = y ?? currentVelocity.y;
            bool ignoreSpriteFlip = ignoreFlip ?? false;

            this.SetVelocity(newX, newY, ignoreSpriteFlip);
        }

        public void SetHandsCollision(bool enable)
        {
            _handCollider.SetActive(enable);
        }

        public void SimulatedRb(bool simulated)
        {
            Rigidbody.simulated = simulated;
        }

        public void SetCrouch(bool isCrouch)
        {
            if (isCrouch)
            {
                capsuleCollider.offset = new Vector2(0, -0.3f);
                capsuleCollider.size = new Vector2(0.6f, 1.1f);
            }
            else
            {
                capsuleCollider.offset = new Vector2( 0, 0);
                capsuleCollider.size = new Vector2( 0.6f, 1.8f);
            }
        }
        public void DrawRay()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(Rigidbody.transform.position, Rigidbody.transform.position + new Vector3(0, -distanseGround));
        }
        #endregion

        #region MyCode
        //public void SetVelocity(float x, float y)
        //{
        //    this.HandFlip(x);

        //    Rigidbody.linearVelocity = new Vector2(x, y);
        //}

        //public void HandFlip(float x)
        //{
        //    if (x > 0 && isFlip == true)
        //    {
        //        this.Flip();
        //    }
        //    else if (x < 0 && isFlip == false)
        //    {
        //        this.Flip();
        //    }
        //}

        //public void Flip()
        //{
        //    Rigidbody.transform.Rotate(0, 180, 0);
        //    isFlip = !isFlip;
        //}
        #endregion
    }
}
