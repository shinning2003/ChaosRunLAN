using UnityEngine;

namespace ChaosRun.Utils
{
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int initialSize = 20;
        [SerializeField] private int maxSize = 100;

        private GameObject[] pool;
        private int currentIndex = 0;

        private void Start()
        {
            InitializePool();
        }

        private void InitializePool()
        {
            pool = new GameObject[maxSize];
            for (int i = 0; i < initialSize; i++)
            {
                GameObject obj = Instantiate(prefab, transform);
                obj.SetActive(false);
                pool[i] = obj;
            }
        }

        public GameObject Get(Vector2 position, Quaternion rotation)
        {
            for (int i = 0; i < pool.Length; i++)
            {
                int index = (currentIndex + i) % pool.Length;

                if (pool[index] == null)
                {
                    pool[index] = Instantiate(prefab, transform);
                    pool[index].SetActive(false);
                }

                if (!pool[index].activeInHierarchy)
                {
                    currentIndex = (index + 1) % pool.Length;
                    pool[index].transform.position = position;
                    pool[index].transform.rotation = rotation;
                    pool[index].SetActive(true);
                    return pool[index];
                }
            }

            return Instantiate(prefab, position, rotation);
        }

        public void Return(GameObject obj)
        {
            obj.SetActive(false);
            obj.transform.position = Vector3.zero;
        }

        public void ReturnAll()
        {
            foreach (var obj in pool)
            {
                if (obj != null)
                {
                    obj.SetActive(false);
                }
            }
        }
    }

    public class FPSCounter : MonoBehaviour
    {
        [SerializeField] private float updateInterval = 0.5f;
        [SerializeField] private UnityEngine.UI.Text displayText;

        private float deltaTime;
        private float fps;
        private float updateTimer;

        private void Update()
        {
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
            updateTimer += Time.unscaledDeltaTime;

            if (updateTimer >= updateInterval)
            {
                updateTimer = 0;
                fps = 1.0f / deltaTime;

                if (displayText != null)
                {
                    displayText.text = $"FPS: {fps:F0}";
                }
            }
        }
    }

    public class ParallaxBackground : MonoBehaviour
    {
        [SerializeField] private float parallaxFactor = 0.5f;
        [SerializeField] private Transform followTarget;

        private Vector2 lastPosition;

        private void Start()
        {
            if (followTarget == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) followTarget = player.transform;
            }

            if (followTarget != null)
            {
                lastPosition = followTarget.position;
            }
        }

        private void LateUpdate()
        {
            if (followTarget == null) return;

            Vector2 delta = (Vector2)followTarget.position - lastPosition;
            transform.position += (Vector3)(delta * parallaxFactor);
            lastPosition = followTarget.position;
        }
    }

    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0, 2, -10);
        [SerializeField] private float smoothSpeed = 5f;
        [SerializeField] private bool useSmoothing = true;

        private Vector3 velocity = Vector3.zero;

        private void Start()
        {
            if (target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) target = player.transform;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = target.position + offset;

            if (useSmoothing)
            {
                transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, 1f / smoothSpeed);
            }
            else
            {
                transform.position = desiredPosition;
            }
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }

    public class ParticlePool : MonoBehaviour
    {
        [System.Serializable]
        public class ParticleEntry
        {
            public string name;
            public GameObject prefab;
        }

        [SerializeField] private ParticleEntry[] particles;

        public void Play(string name, Vector2 position)
        {
            foreach (var entry in particles)
            {
                if (entry.name == name && entry.prefab != null)
                {
                    Instantiate(entry.prefab, position, Quaternion.identity);
                    return;
                }
            }
        }

        public void Play(string name, Vector2 position, Quaternion rotation)
        {
            foreach (var entry in particles)
            {
                if (entry.name == name && entry.prefab != null)
                {
                    Instantiate(entry.prefab, position, rotation);
                    return;
                }
            }
        }
    }
}
