using UnityEngine;

namespace StateMachines.Obstacles
{
    public interface IClimbable
    {
        public Vector3 GetTopPoint();
        public Vector3 GetBottomPoint();
    }
}
