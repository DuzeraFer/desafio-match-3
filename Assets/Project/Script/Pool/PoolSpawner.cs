using System.Collections.Generic;
using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public abstract class PoolSpawner<T> : MonoBehaviour where T : MonoBehaviour, IPoolable<T>
    {
        [SerializeField] private ObjectPool<T> objectPool;

        private void Start()
        {
            objectPool.Initialize();
        }

        protected T PoolGet(Vector3 position, Quaternion rotation)
        {
            return objectPool.Get(position, rotation);
        }

        protected List<T> PoolGetAllActive()
        {
             return objectPool.GetAllActive();
        }

        protected void PoolReleaseAll()
        {
            objectPool.ReleaseAll();
        }
    }
}
