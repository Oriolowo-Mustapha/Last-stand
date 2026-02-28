using Godot;

public partial class EnemyBullet : Area2D
{
    [Export] public float Speed = 400f;
    [Export] public int Damage = 5;
    private Vector2 _direction;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;

        // Draw a red circle as the bullet visual
        var sprite = GetNode<Sprite2D>("Sprite");
        var img = Image.CreateEmpty(16, 16, false, Image.Format.Rgba8);
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 16; y++)
            {
                float dist = new Vector2(x - 8, y - 8).Length();
                if (dist <= 6)
                    img.SetPixel(x, y, new Color(1f, 0.2f, 0.2f));
            }
        }
        var tex = ImageTexture.CreateFromImage(img);
        sprite.Texture = tex;
        sprite.Scale = Vector2.One;
    }

    public void Init(Vector2 direction)
    {
        _direction = direction.Normalized();
        Rotation = _direction.Angle();
    }

    public override void _PhysicsProcess(double delta)
    {
        GlobalPosition += _direction * Speed * (float)delta;

        if (GlobalPosition.X < -2000 || GlobalPosition.X > 3000 || GlobalPosition.Y < -2000 || GlobalPosition.Y > 3000)
            QueueFree();
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Enemy)
            return;

        if (body is Player player)
        {
            player.TakeDamage(Damage);
        }

        QueueFree();
    }
}
