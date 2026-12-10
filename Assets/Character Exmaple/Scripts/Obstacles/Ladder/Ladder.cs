using UnityEngine;

namespace StateMachines.Obstacles
{
    public class Ladder : MonoBehaviour, IClimbable
    {
        public Transform _topPoint;
        public Transform _bottomPoint;

        public Vector3 GetBottomPoint()
        {
            return _bottomPoint.position;
        }

        public Vector3 GetTopPoint()
        {
            return _topPoint.position;
        }

        public void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(_bottomPoint.position, 0.2f);

            Gizmos.color = Color.green;
            Gizmos.DrawSphere(_topPoint.position, 0.2f);
        }
    }
}
