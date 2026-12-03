using UnityEngine;

namespace StateMachines.Obstacles
{
    public interface IPushable
    {
        public Transform GetTransform();
        public void GetPush(bool on);
    }
}
