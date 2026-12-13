using UnityEngine;

namespace DSA
{
    public class SquareMover : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;

        private void Update()
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveY = Input.GetAxisRaw("Vertical");

            Vector3 movement = new Vector3(moveX, moveY, 0f).normalized;
            transform.position += movement * (moveSpeed * Time.deltaTime);
        }
    }
}
