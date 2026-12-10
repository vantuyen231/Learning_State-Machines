using UnityEngine;

namespace StateMachines.Obstacles
{
    public class PushableBox : MonoBehaviour, IPushable
    {
        [SerializeField] private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        public Transform GetTransform()
        {
            return transform;
        }
        public void GetPush(bool on)
        {
            rb.mass = on? 2 : 50;
        }
    }
}
