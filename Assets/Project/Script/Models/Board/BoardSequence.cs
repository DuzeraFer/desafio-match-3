using System.Collections.Generic;
using UnityEngine;

namespace Gazeus.DesafioMatch3.Models
{
    public class BoardSequence
    {
        public List<MovedTileInfo> MovedTiles { get; set; }
        public List<AddedTileInfo> AddedTiles { get; set; }
        public List<Vector2Int> MatchedPosition { get; set; }
        public List<AddedTileInfo> SpecialTiles { get; set; }
        public Color MatchColor { get; set; } = Color.white;
        public bool PlayMatchEffects { get; set; } = true;

        public Vector2 MatchCenterPosition
        {
            get
            {
                if (MatchedPosition == null || MatchedPosition.Count == 0)
                    return Vector2.zero;

                Vector2 positionSum = Vector2.zero;
                for (int i = 0; i < MatchedPosition.Count; i++)
                {
                    Vector2Int position = MatchedPosition[i];
                    positionSum += new Vector2(position.x, position.y);
                }

                return positionSum / MatchedPosition.Count;
            }
        }
    }
}
