using System;
using UnityEngine;

namespace StateMachines.Obstacles
{
    public class PullSensor : MonoBehaviour
    {
        [SerializeField] public bool havePullable;
        IPullable _pullable;
        public event Action<IPullable> OnPullSensorChanged;
        public void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log(other.gameObject.name);

            if (other.TryGetComponent<IPullable>(out IPullable pullable))
            {
                _pullable = pullable;
                havePullable = true;
                OnPullSensorChanged?.Invoke(_pullable);
            }
        }

        public void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent<IPullable>(out IPullable pullable))
            {
                _pullable = null;
                havePullable = false;
                OnPullSensorChanged?.Invoke(_pullable);
            }
        }

    }
}
