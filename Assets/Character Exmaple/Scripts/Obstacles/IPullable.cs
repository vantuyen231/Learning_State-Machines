using UnityEngine;

namespace StateMachines
{
    public interface IPullable
    {
        public Transform GetTransform();
        public void GetPull(bool on, Rigidbody2D connectedBody);

    }
}
