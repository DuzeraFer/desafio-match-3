using System.Collections.Generic;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Models
{
    public class BoardMatchSequence
    {
        public readonly List<Vector2Int> Positions = new();
        public readonly List<GameObject> Tiles = new();
        public Vector3 MergePosition;
        public Color MatchColor;
    }
}
