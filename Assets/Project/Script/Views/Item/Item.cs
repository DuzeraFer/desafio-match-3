using Gazeus.DesafioMatch3.ScriptableObjects;
using UnityEngine;
using UnityEngine.UI;

namespace Gazeus.DesafioMatch3.Views
{
    public abstract class Item : MonoBehaviour
    {
        [SerializeField] protected Image _image;

        protected Sprite _sprite;

        public virtual ItemSO Data { get; }
        public virtual int ID { get; }
        public virtual Color Color { get; }

        public virtual void Initialize(ItemSO data) { }
        public virtual void OnSpawn() { }
        public virtual void OnMoving() { }
        public virtual void OnMatch() { }
    }
}
