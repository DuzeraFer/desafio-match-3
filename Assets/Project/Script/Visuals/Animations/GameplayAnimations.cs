using System.Collections.Generic;
using Gazeus.DesafioMatch3.Models;
using Gazeus.DesafioMatch3.Views;
using DG.Tweening;
using System;

namespace Gazeus.DesafioMatch3
{
    public static class GameplayAnimations
    {
        private static AnimationsConfigsSO _configs;
        public static AnimationsConfigsSO Configs => _configs;

        public static void Initialize(AnimationsConfigsSO configs)
        {
            _configs = configs;
        }

        public static void UpdateBoardAnimation(List<BoardSequence> boardSequences, BoardView boardView, int index, Action<BoardSequence> onSingleComplete = null, Action onComplete = null)
        {
            BoardSequence boardSequence = boardSequences[index];

            Sequence sequence = DOTween.Sequence();
            sequence.Append(boardView.DestroyTiles(boardSequence.MatchedPosition));
            sequence.Append(boardView.MoveTiles(boardSequence.MovedTiles));
            sequence.Append(boardView.CreateTile(boardSequence.AddedTiles));

            index += 1;
            if (index < boardSequences.Count)
            {
                sequence.onComplete += () =>
                {
                    UpdateBoardAnimation(boardSequences, boardView, index, onSingleComplete, onComplete);
                    onSingleComplete?.Invoke(boardSequence);
                };
            }
            else
            {
                sequence.onComplete += () =>
                {
                    onSingleComplete?.Invoke(boardSequence);
                    onComplete?.Invoke();
                };
            }
        }
    }
}
