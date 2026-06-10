using UnityEngine;

namespace Gazeus.DesafioMatch3.Views
{
    public class TileView : MonoBehaviour
    {
        [SerializeField] private int _id;
        [SerializeField] private Color _color = Color.white;
        [SerializeField] private TrailObject _trail;

        public int ID => _id;
        public Color Color => _color;

        private void Awake()
        {
            if (_trail != null)
            {
                _trail.SetEnabled(false);
            }
        }

        public void OnTileStartMatch()
        {
            if (_trail != null)
            {
                _trail.SetEnabled(true);
                _trail.SetColors(_color);
            }
        }
    }
}
