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

        public static void UpdateBoardAnimation(List<BoardSequence> boardSequences, BoardView boardView, int index, Action<BoardSequence> onMatch = null, Action onComplete = null)
        {
            if (boardSequences == null || boardView == null || index < 0 || index >= boardSequences.Count)
                return;

            BoardSequence boardSequence = boardSequences[index];
            boardView.SynchronizeTiles();

            Sequence sequence = DOTween.Sequence();
            sequence.SetTarget(boardView);
            sequence.SetLink(boardView.gameObject);
            sequence.Append(boardView.DestroyTiles(boardSequence.MatchedPosition, boardSequence.SpecialTiles,
                mergeTiles: boardSequence.PlayMatchEffects, playMatchEffects: boardSequence.PlayMatchEffects));
            sequence.Append(boardView.ReplaceTiles(boardSequence.SpecialTiles));
            sequence.AppendCallback(() =>
            {
                onMatch?.Invoke(boardSequence);
            });

            sequence.Append(boardView.MoveTiles(boardSequence.MovedTiles));
            sequence.Append(boardView.CreateTile(boardSequence.AddedTiles));
            sequence.AppendCallback(boardView.SynchronizeTiles);

            index += 1;
            if (index < boardSequences.Count)
            {
                sequence.onComplete += () =>
                {
                    UpdateBoardAnimation(boardSequences, boardView, index, onMatch, onComplete);
                };
            }
            else
            {
                sequence.onComplete += () =>
                {
                    onComplete?.Invoke();
                };
            }
        }
    }
}
