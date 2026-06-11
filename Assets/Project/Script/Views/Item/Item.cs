using Gazeus.DesafioMatch3.ScriptableObjects;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Views
{
    public abstract class Item : MonoBehaviour
    {
        public virtual ItemSO Data { get; }
        public virtual int ID { get; }
        public virtual Color Color { get; }

        public virtual void Initialize(ItemSO data) { }
        public virtual void OnSpawn() { }
        public virtual void OnMoving() { }
        public virtual void OnMatch() { }
    }
}
