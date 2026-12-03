using System;
using System.Collections.Generic;
using UnityEngine;

namespace StateMachines
{
    public class CrouchSensor : MonoBehaviour
    {
        [SerializeField] List<GameObject> _obstacleColliders;
        [SerializeField] LayerMask layerMask;
        public event Action<List<GameObject>> OnCrouchSensorChanged;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
            {
                _obstacleColliders.Add(other.gameObject);
                OnCrouchSensorChanged?.Invoke(_obstacleColliders);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
            {
                _obstacleColliders.Remove(other.gameObject);
                OnCrouchSensorChanged?.Invoke(_obstacleColliders);
            }
        }
    }
}
