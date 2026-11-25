namespace FlappyBird.Game;

/// <summary>
/// Üst ve alt parçadan oluşan, sağdan sola hareket eden engel.
/// </summary>
public sealed class Pipe
{
    public int X { get; set; }
    public int GapY { get; set; }
    public int GapHeight { get; }
    public int Width { get; }
    public bool Scored { get; set; }

    public Pipe(int x, int gapY, int gapHeight = 150, int width = 64)
    {
        X = x;
        GapY = gapY;
        GapHeight = gapHeight;
        Width = width;
        Scored = false;
    }

    public Rectangle TopBounds(int worldHeight) => new(X, 0, Width, GapY);

    public Rectangle BottomBounds(int worldHeight)
    {
        int top = GapY + GapHeight;
        return new Rectangle(X, top, Width, Math.Max(0, worldHeight - top));
    }

    public void Move(int speed)
    {
        X -= speed;
    }

    public bool IsOffScreen() => X + Width < 0;

    public void Recycle(int newX, int newGapY)
    {
        X = newX;
        GapY = newGapY;
        Scored = false;
    }
}
