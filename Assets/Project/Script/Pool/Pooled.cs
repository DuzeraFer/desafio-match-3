using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public abstract class Pooled<T> : MonoBehaviour, IPoolable<T> where T : Pooled<T>
    {
        private ObjectPool<T> pool;
        public ObjectPool<T> Pool => pool;

        ObjectPool<T> IPoolable<T>.Pool
        {
            get => pool;
            set => pool = value;
        }

        public void OnGet(ObjectPool<T> pool)
        {
            this.pool = pool;
            OnSpawn();
        }

        public void OnRelease()
        {
            OnDespawn();
        }


        public abstract void OnSpawn();
        public abstract void OnDespawn();
    }
}
