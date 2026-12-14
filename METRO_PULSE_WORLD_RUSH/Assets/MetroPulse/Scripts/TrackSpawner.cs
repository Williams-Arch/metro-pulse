using UnityEngine;
using System.Collections.Generic;

namespace MetroPulse
{
    public class TrackSpawner : MonoBehaviour
    {
        [SerializeField] Transform player;
        [SerializeField] float segmentLength = 32f;
        [SerializeField] int keepAhead = 7;
        [SerializeField] int keepBehind = 2;
        [SerializeField] float laneWidth = 3f;

        readonly Queue<GameObject> segments = new Queue<GameObject>();
        float nextZ;

        public void Initialize(Transform runner)
        {
            player = runner;
            for (int i = 0; i < keepAhead; i++) SpawnSegment(i < 2);
        }

        void Update()
        {
            if (!player) return;
            while (player.position.z + (keepAhead - 2) * segmentLength > nextZ)
                SpawnSegment(false);

            while (segments.Count > keepAhead + keepBehind)
                Destroy(segments.Dequeue());
        }

        void SpawnSegment(bool safe)
        {
            GameObject root = new GameObject("Track Segment");
            root.transform.position = new Vector3(0f, 0f, nextZ);
            root.transform.SetParent(transform);

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Runway";
            floor.transform.SetParent(root.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.35f, segmentLength * 0.5f);
            floor.transform.localScale = new Vector3(10f, 0.7f, segmentLength);
            SetColor(floor, new Color(0.08f, 0.16f, 0.22f));

            for (int lane = 0; lane < 3; lane++)
            {
                float x = (lane - 1) * laneWidth;
                GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stripe.name = "Lane Glow";
                stripe.transform.SetParent(root.transform, false);
                stripe.transform.localPosition = new Vector3(x, 0.015f, segmentLength * 0.5f);
                stripe.transform.localScale = new Vector3(0.045f, 0.025f, segmentLength - 1f);
                SetColor(stripe, new Color(0.05f, 0.75f, 0.95f));
                Destroy(stripe.GetComponent<Collider>());
            }

            if (!safe) PopulateSegment(root.transform);

            segments.Enqueue(root);
            nextZ += segmentLength;
        }

        void PopulateSegment(Transform root)
        {
            int obstacleLane = Random.Range(0, 3);
            float obstacleZ = Random.Range(8f, segmentLength - 5f);
            bool overhead = Random.value > 0.5f;

            GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obstacle.name = overhead ? "Slide Under Barrier" : "Jump Barrier";
            obstacle.transform.SetParent(root, false);
            obstacle.transform.localPosition = new Vector3((obstacleLane - 1) * laneWidth,
                overhead ? 2.25f : 0.55f, obstacleZ);
            obstacle.transform.localScale = overhead ? new Vector3(2.2f, 0.55f, 0.65f) : new Vector3(1.7f, 1.1f, 0.8f);
            obstacle.GetComponent<Renderer>().material.color = overhead
                ? new Color(1f, 0.35f, 0.12f) : new Color(1f, 0.75f, 0.12f);
            obstacle.AddComponent<Obstacle>().Configure(overhead);

            int coinLane = (obstacleLane + Random.Range(1, 3)) % 3;
            for (int i = 0; i < 5; i++)
            {
                GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                coin.name = "Pulse Coin";
                coin.transform.SetParent(root, false);
                coin.transform.localPosition = new Vector3((coinLane - 1) * laneWidth, 1.25f, obstacleZ - 3f + i * 1.25f);
                coin.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                coin.transform.localScale = new Vector3(0.55f, 0.12f, 0.55f);
                coin.GetComponent<Renderer>().material.color = new Color(1f, 0.78f, 0.08f);
                Collider c = coin.GetComponent<Collider>();
                c.isTrigger = true;
                coin.AddComponent<CoinPickup>();
            }
        }

        static void SetColor(GameObject obj, Color color)
        {
            Renderer r = obj.GetComponent<Renderer>();
            if (r) r.material.color = color;
        }
    }
}
