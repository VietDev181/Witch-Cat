using System;

public class GameService
{
    public GameStateMachine StateMachine { get; private set; }
    private ScoreModel scoreModel;

    public event Action<int> OnScoreChanged;
    public event Action<int, int> OnGameOver;

    public GameService(int highScore)
    {
        scoreModel = new ScoreModel(highScore);
    }

    public void SetStateMachine(GameStateMachine machine)
    {
        StateMachine = machine;
    }

    public void AddScore(int value)
    {
        scoreModel.AddScore(value);
        OnScoreChanged?.Invoke(scoreModel.CurrentScore);
    }
    
    public void ResetGame()
    {
        scoreModel.Reset();
        OnScoreChanged?.Invoke(scoreModel.CurrentScore);
    }

    public void GameOver()
    {
        OnGameOver?.Invoke(scoreModel.CurrentScore, scoreModel.HighScore);
    }

    public int GetHighScore() => scoreModel.HighScore;
    
    public float GetSpawnInterval()
    {
        float baseInterval = 2f;
        float decrease = scoreModel.CurrentScore * 0.05f;

        return (float)Math.Max(0.5f, baseInterval - decrease);
    }
}