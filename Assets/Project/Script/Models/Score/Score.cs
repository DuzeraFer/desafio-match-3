using System;

namespace Gazeus.DesafioMatch3.Models
{
    public class Score
    {
        public int CurrentScore { get; private set; }

        public event Action<int> OnScoreChanged;

        public void ResetScore() => SetScore(0);

        public void AddScore(int amount)
        {
            if (amount <= 0)
                return;

            SetScore(CurrentScore + amount);
        }

        public void RemoveScore(int amount)
        {
            SetScore(CurrentScore -= amount);
        }

        public void SetScore(int score)
        {
            if (CurrentScore == score)
                return;

            CurrentScore = score;
            OnScoreChanged?.Invoke(CurrentScore);
        }

        public void NotifyCurrentState()
        {
            OnScoreChanged?.Invoke(CurrentScore);
        }
    }
}
