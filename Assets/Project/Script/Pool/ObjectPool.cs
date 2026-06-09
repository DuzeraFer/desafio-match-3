using System.Collections.Generic;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    [System.Serializable]
    public class ObjectPool<T> where T : MonoBehaviour
    {
        [SerializeField] public T prefab;
        [SerializeField] public int initialSize;
        [SerializeField] public int maxSize;
        [SerializeField] public Transform parent;

        private float lastUsedTime;
        private int currentCount;

        private readonly Queue<T> pool = new();
        private readonly List<T> activeObjects = new();

        public void Initialize()
        {
            // Initialize the pool with objects
            CreateObjects(initialSize);
            lastUsedTime = Time.time;
        }

        public void WarmUp(int amount)
        {
            CreateObjects(amount);
            lastUsedTime = Time.time;
        }

        private void CreateObjects(int amount)
        {
            int maxAllowed = (this.maxSize <= 0) ? int.MaxValue : this.maxSize;

            for (int i = 0; i < amount; i++)
            {
                if (currentCount >= maxAllowed) return;

                T instance = Object.Instantiate(prefab, parent);
                instance.gameObject.SetActive(false);

                pool.Enqueue(instance);
                currentCount++;
            }
        }

        public T Get(Vector3 position, Quaternion rotation)
        {
            int maxAllowed = (this.maxSize <= 0) ? int.MaxValue : this.maxSize;

            if (pool.Count == 0)
            {
                if (currentCount < maxAllowed)
                {
                    CreateObjects(1);
                }
            }

            if(pool.Count > 0)
            {
                T instance = pool.Dequeue();

                if (instance == null)
                    return null;
                
                instance.transform.position = position;
                instance.transform.rotation = rotation;

                instance.gameObject.SetActive(true);
                activeObjects.Add(instance);

                // If the object implements IPoolable, call OnGet() when getting it from the pool
                if (instance is IPoolable<T> poolable)
                {
                    poolable.OnGet(this); // Called when the object is removed
                }

                lastUsedTime = Time.time;

                return instance;
            }

            return null;
        }

        public T Get(Vector3 position) => Get(position, Quaternion.identity);
        public T Get() => Get(Vector3.one * -9999f, Quaternion.identity);
        public T Get(Transform parent)
        {
            T instance = Get(parent.position, parent.rotation);
            
            if (instance != null)
                instance.transform.SetParent(parent);

            return instance;
        }

        public void Release(T instance)
        {
            if (instance == null) return;
            if (instance.gameObject == null) return;
            if (pool.Contains(instance)) return;

            // Remove the object from the asset list when it is released
            activeObjects.Remove(instance);

            instance.gameObject.SetActive(false);
            instance.transform.SetParent(parent);

            // If the object implements IPoolable, call OnRelease() before returning
            if (instance is IPoolable<T> poolable)
            {
                poolable.OnRelease(); // Called when returning the object
            }

            // Finally, return the object to the pool
            pool.Enqueue(instance);

            lastUsedTime = Time.time;
        }

        public void ReleaseAll()
        {
            var toRelease = new List<T>(activeObjects);
            foreach (var instance in toRelease)
            {
                Release(instance);
            }
        }

        public List<T> GetAllActive()
        {
            return new List<T>(activeObjects);
        }

        public void RegisterToPool(T instance, bool getImmediately = true, Transform parentTarget = null)
        {
            if (instance == null) return;

            // Prevent duplicate registration
            if (pool.Contains(instance) || activeObjects.Contains(instance))
                return;

            Transform p = parentTarget != null ? parentTarget : parent;

            instance.transform.SetParent(p);

            IPoolable<T> poolable = instance as IPoolable<T>;

            if (getImmediately)
            {
                instance.gameObject.SetActive(true);
                poolable?.OnGet(this);

                // Add the object to the asset list
                activeObjects.Add(instance);  
            }
            else
            {
                instance.gameObject.SetActive(false);
                poolable?.OnRelease();
                pool.Enqueue(instance);
            }

            lastUsedTime = Time.time;
        }

        public bool CanShrink(float idleTime) => pool.Count > initialSize && (Time.time - lastUsedTime > idleTime);

        public void Shrink(int amount)
        {
            for (int i = 0; i < amount && pool.Count > initialSize; i++)
            {
                Object.Destroy(pool.Dequeue().gameObject);
                currentCount--;
            }
        }
    }
}

