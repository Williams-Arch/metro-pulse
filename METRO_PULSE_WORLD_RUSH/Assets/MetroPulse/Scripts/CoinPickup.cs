using UnityEngine;

namespace MetroPulse
{
    public class CoinPickup : MonoBehaviour
    {
        [SerializeField] int value = 1;
        [SerializeField] float spinSpeed = 150f;

        void Update()
        {
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponent<RunnerController>()) return;
            GameManager.Instance?.AddCoin(value);
            Destroy(gameObject);
        }
    }
}
