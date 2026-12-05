using UnityEngine;

namespace StateMachines
{
    public class PullablePoint : MonoBehaviour, IPullable
    {
        [SerializeField] private Rigidbody2D _rigidbody2D;
        [SerializeField] private FixedJoint2D _joint;
        public Transform GetTransform()
        {
            return _rigidbody2D.transform;
        }
        public void GetPull(bool on, Rigidbody2D connectedBody)
        {
            if (on)
            {
                _rigidbody2D.mass = 2;
                _joint.enabled = true;
                _joint.connectedBody = connectedBody;
            }else
            {
                _rigidbody2D.mass = 50;
                _joint.enabled = false;
                _joint.connectedBody = null;
            }
        }
    }
}
