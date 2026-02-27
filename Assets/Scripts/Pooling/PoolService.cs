using System.Collections.Generic;
using UnityEngine;

namespace Breachline.Pooling
{
    public class PoolService : MonoBehaviour
    {
        private readonly Dictionary<GameObject, Queue<GameObject>> pools = new();

        public GameObject Spawn(GameObject prefab, Vector3 pos, Quaternion rot)
        {
            if (!pools.TryGetValue(prefab, out var queue))
            {
                queue = new Queue<GameObject>();
                pools[prefab] = queue;
            }

            GameObject instance = queue.Count > 0 ? queue.Dequeue() : Instantiate(prefab);
            instance.transform.SetPositionAndRotation(pos, rot);
            instance.SetActive(true);
            return instance;
        }

        public void Despawn(GameObject prefab, GameObject instance)
        {
            if (!pools.TryGetValue(prefab, out var queue))
            {
                queue = new Queue<GameObject>();
                pools[prefab] = queue;
            }

            instance.SetActive(false);
            queue.Enqueue(instance);
        }
    }
}
