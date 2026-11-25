namespace FlappyBird.Game;

/// <summary>
/// Oyuncu kuşu: yer çekimi, zıplama ve çarpışma alanı.
/// </summary>
public sealed class Bird
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Velocity { get; set; }
    public int Size { get; }
    public float Gravity { get; }
    public float FlapStrength { get; }

    public Bird(float x, float y, int size = 28, float gravity = 0.55f, float flapStrength = -8.2f)
    {
        X = x;
        Y = y;
        Size = size;
        Gravity = gravity;
        FlapStrength = flapStrength;
        Velocity = 0f;
    }

    public Rectangle Bounds => new((int)X, (int)Y, Size, Size);

    public void Flap()
    {
        Velocity = FlapStrength;
    }

    public void ApplyGravity()
    {
        Velocity += Gravity;
        Y += Velocity;
    }

    public void Reset(float x, float y)
    {
        X = x;
        Y = y;
        Velocity = 0f;
    }
}
