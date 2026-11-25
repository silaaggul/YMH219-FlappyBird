using FlappyBird.Game;

namespace FlappyBird.Forms;

public sealed class GameForm : Form
{
    private readonly GameEngine _engine;
    private readonly System.Windows.Forms.Timer _gameTimer;
    private readonly Button _restartButton;
    private readonly Label _hudLabel;

    public GameForm()
    {
        Text = "YMH219 Flappy Bird";
        ClientSize = new Size(480, 640);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        DoubleBuffered = true;
        KeyPreview = true;
        BackColor = Color.FromArgb(120, 200, 230);
        StartPosition = FormStartPosition.CenterScreen;

        _engine = new GameEngine(ClientSize.Width, ClientSize.Height);

        _hudLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 36,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            BackColor = Color.FromArgb(30, 30, 50),
            ForeColor = Color.White,
            Text = "Skor: 0"
        };

        _restartButton = new Button
        {
            Text = "Yeni Oyun",
            Width = 140,
            Height = 36,
            Visible = false,
            BackColor = Color.FromArgb(255, 196, 67),
            FlatStyle = FlatStyle.Flat
        };
        _restartButton.Click += (_, _) =>
        {
            _engine.Restart();
            Focus();
        };

        Controls.Add(_restartButton);
        Controls.Add(_hudLabel);

        _gameTimer = new System.Windows.Forms.Timer { Interval = 20 };
        _gameTimer.Tick += (_, _) =>
        {
            _engine.Update();
            Invalidate();
            UpdateHud();
        };
        _gameTimer.Start();

        Resize += (_, _) => PositionRestartButton();
        PositionRestartButton();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up)
        {
            _engine.Flap();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Enter && _engine.Status == GameStatus.GameOver)
        {
            _engine.Restart();
        }

        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        DrawBackground(g);
        DrawPipes(g);
        DrawGround(g);
        DrawBird(g);
        DrawOverlay(g);

        base.OnPaint(e);
    }

    private void DrawBackground(Graphics g)
    {
        using var sky = new SolidBrush(Color.FromArgb(135, 206, 235));
        g.FillRectangle(sky, ClientRectangle);

        using var cloud = new SolidBrush(Color.FromArgb(220, 255, 255, 255));
        g.FillEllipse(cloud, 40, 70, 90, 40);
        g.FillEllipse(cloud, 280, 110, 110, 48);
        g.FillEllipse(cloud, 160, 40, 70, 30);
    }

    private void DrawPipes(Graphics g)
    {
        using var pipeBrush = new SolidBrush(Color.FromArgb(70, 170, 70));
        using var capBrush = new SolidBrush(Color.FromArgb(50, 140, 50));

        foreach (Pipe pipe in _engine.Pipes)
        {
            Rectangle top = pipe.TopBounds(ClientSize.Height);
            Rectangle bottom = pipe.BottomBounds(ClientSize.Height);
            g.FillRectangle(pipeBrush, top);
            g.FillRectangle(pipeBrush, bottom);
            g.FillRectangle(capBrush, top.X - 4, top.Bottom - 18, top.Width + 8, 18);
            g.FillRectangle(capBrush, bottom.X - 4, bottom.Y, bottom.Width + 8, 18);
        }
    }

    private void DrawGround(Graphics g)
    {
        int groundY = _engine.GroundY;
        using var ground = new SolidBrush(Color.FromArgb(222, 184, 90));
        using var grass = new SolidBrush(Color.FromArgb(90, 170, 60));
        g.FillRectangle(ground, 0, groundY, ClientSize.Width, ClientSize.Height - groundY);
        g.FillRectangle(grass, 0, groundY, ClientSize.Width, 14);
    }

    private void DrawBird(Graphics g)
    {
        Rectangle b = _engine.Player.Bounds;
        using var body = new SolidBrush(Color.Gold);
        using var wing = new SolidBrush(Color.Orange);
        using var eye = new SolidBrush(Color.White);
        using var pupil = new SolidBrush(Color.Black);
        using var beak = new SolidBrush(Color.OrangeRed);

        g.FillEllipse(body, b);
        g.FillEllipse(wing, b.X + 2, b.Y + 12, 16, 10);
        g.FillEllipse(eye, b.Right - 14, b.Y + 6, 10, 10);
        g.FillEllipse(pupil, b.Right - 10, b.Y + 9, 4, 4);
        Point[] beakPoints =
        {
            new(b.Right - 2, b.Y + 14),
            new(b.Right + 10, b.Y + 16),
            new(b.Right - 2, b.Y + 20)
        };
        g.FillPolygon(beak, beakPoints);
    }

    private void DrawOverlay(Graphics g)
    {
        if (_engine.Status == GameStatus.Ready)
        {
            DrawCenteredText(g, "SPACE veya YUKARI ile başla", Height / 2);
        }
        else if (_engine.Status == GameStatus.GameOver)
        {
            using var overlay = new SolidBrush(Color.FromArgb(140, 0, 0, 0));
            g.FillRectangle(overlay, ClientRectangle);
            DrawCenteredText(g, "GAME OVER", Height / 2 - 30);
            DrawCenteredText(g, $"Skor: {_engine.Score}   Rekor: {_engine.HighScore}", Height / 2 + 10);
        }

        _restartButton.Visible = _engine.Status is GameStatus.GameOver or GameStatus.Ready;
    }

    private static void DrawCenteredText(Graphics g, string text, int y)
    {
        using var font = new Font("Segoe UI", 16, FontStyle.Bold);
        using var brush = new SolidBrush(Color.White);
        SizeF size = g.MeasureString(text, font);
        g.DrawString(text, font, brush, (g.VisibleClipBounds.Width - size.Width) / 2f, y);
    }

    private void UpdateHud()
    {
        _hudLabel.Text = $"Skor: {_engine.Score}   Rekor: {_engine.HighScore}   Hız: {_engine.Speed}   Durum: {_engine.Status}";
    }

    private void PositionRestartButton()
    {
        _restartButton.Location = new Point((ClientSize.Width - _restartButton.Width) / 2, ClientSize.Height - 120);
    }
}
