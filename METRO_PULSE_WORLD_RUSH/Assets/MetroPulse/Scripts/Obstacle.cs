using UnityEngine;

namespace MetroPulse
{
    public class Obstacle : MonoBehaviour
    {
        [SerializeField] bool lowBarrier;
        public bool IsLowBarrier => lowBarrier;

        public void Configure(bool isLow)
        {
            lowBarrier = isLow;
        }
    }
}
