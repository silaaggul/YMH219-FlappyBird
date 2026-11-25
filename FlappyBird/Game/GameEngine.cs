namespace FlappyBird.Game;

/// <summary>
/// Oyun döngüsü, skor, hız ve çarpışma kontrolünü yönetir.
/// </summary>
public sealed class GameEngine
{
    private readonly Random _random = new();
    private readonly HighScoreStore _highScoreStore = new();
    private readonly int _worldWidth;
    private readonly int _worldHeight;
    private readonly int _groundHeight;

    public Bird Player { get; }
    public List<Pipe> Pipes { get; } = new();
    public GameStatus Status { get; private set; } = GameStatus.Ready;
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Speed { get; private set; } = 4;
    public int GroundY => _worldHeight - _groundHeight;

    public GameEngine(int worldWidth, int worldHeight, int groundHeight = 72)
    {
        _worldWidth = worldWidth;
        _worldHeight = worldHeight;
        _groundHeight = groundHeight;
        Player = new Bird(90, worldHeight / 2f);
        HighScore = _highScoreStore.Load();
        CreateInitialPipes();
    }

    public void Start()
    {
        ResetRound();
        Status = GameStatus.Playing;
    }

    public void Restart() => Start();

    public void Flap()
    {
        if (Status == GameStatus.Ready)
        {
            Start();
        }

        if (Status == GameStatus.Playing)
        {
            Player.Flap();
        }
    }

    public void Update()
    {
        if (Status != GameStatus.Playing)
        {
            return;
        }

        Player.ApplyGravity();

        foreach (Pipe pipe in Pipes)
        {
            pipe.Move(Speed);

            if (!pipe.Scored && pipe.X + pipe.Width < Player.X)
            {
                pipe.Scored = true;
                Score++;
                if (Score % 5 == 0)
                {
                    Speed = Math.Min(10, Speed + 1);
                }
            }
        }

        RecyclePipes();

        if (HasCollision())
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        Status = GameStatus.GameOver;
        if (Score > HighScore)
        {
            HighScore = Score;
            _highScoreStore.Save(HighScore);
        }
    }

    private bool HasCollision()
    {
        Rectangle bird = Player.Bounds;

        if (bird.Top <= 0 || bird.Bottom >= GroundY)
        {
            return true;
        }

        foreach (Pipe pipe in Pipes)
        {
            if (bird.IntersectsWith(pipe.TopBounds(_worldHeight)) ||
                bird.IntersectsWith(pipe.BottomBounds(_worldHeight)))
            {
                return true;
            }
        }

        return false;
    }

    private void RecyclePipes()
    {
        int maxX = Pipes.Max(p => p.X);
        foreach (Pipe pipe in Pipes)
        {
            if (pipe.IsOffScreen())
            {
                pipe.Recycle(maxX + 260, RandomGap());
                maxX = pipe.X;
            }
        }
    }

    private void ResetRound()
    {
        Score = 0;
        Speed = 4;
        Player.Reset(90, _worldHeight / 2f);
        Pipes.Clear();
        CreateInitialPipes();
    }

    private void CreateInitialPipes()
    {
        Pipes.Add(new Pipe(420, RandomGap()));
        Pipes.Add(new Pipe(680, RandomGap()));
        Pipes.Add(new Pipe(940, RandomGap()));
    }

    private int RandomGap()
    {
        const int min = 70;
        int max = GroundY - 180;
        return _random.Next(min, Math.Max(min + 1, max));
    }
}
