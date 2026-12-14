using UnityEngine;

namespace MetroPulse
{
    public class WorldPropSpinner : MonoBehaviour
    {
        [SerializeField] Vector3 rotationPerSecond = new Vector3(0f, 25f, 0f);
        [SerializeField] float bobAmplitude = 0.12f;
        [SerializeField] float bobFrequency = 2f;
        Vector3 startPosition;

        void Start() { startPosition = transform.localPosition; }

        void Update()
        {
            transform.Rotate(rotationPerSecond * Time.deltaTime, Space.Self);
            transform.localPosition = startPosition + Vector3.up * (Mathf.Sin(Time.time * bobFrequency) * bobAmplitude);
        }
    }
}
