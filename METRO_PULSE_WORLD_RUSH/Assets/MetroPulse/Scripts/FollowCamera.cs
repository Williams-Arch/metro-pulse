using UnityEngine;

namespace MetroPulse
{
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector3 offset = new Vector3(0f, 5.5f, -8f);
        [SerializeField] float smooth = 7f;
        [SerializeField] float lookAhead = 7f;

        public void SetTarget(Transform value) => target = value;

        void LateUpdate()
        {
            if (!target) return;
            Vector3 desired = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
            transform.LookAt(target.position + Vector3.up * 1.5f + Vector3.forward * lookAhead);
        }
    }
}
