using UnityEngine;

namespace Gazeus.DesafioMatch3
{
    public interface IPoolable<T> where T : MonoBehaviour
    {
        ObjectPool<T> Pool { get; set; }
        void OnGet(ObjectPool<T> pool);
        void OnRelease();
    }
}
