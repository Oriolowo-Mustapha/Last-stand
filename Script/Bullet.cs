using Godot;

public partial class Bullet : Area2D
{
    [Export] public float Speed = 800f;
    private Vector2 _direction;

    public override void _Ready()
    {
        
        BodyEntered += OnBodyEntered;
    }

    public void Init(Vector2 direction)
    {
        _direction = direction.Normalized();
        Rotation = _direction.Angle();
    }

    public override void _PhysicsProcess(double delta)
    {
        GlobalPosition += _direction * Speed * (float)delta;
        
    }

    private void OnBodyEntered(Node2D body)
	{
		if (body is Player) 
		{
			return; 
		}

		if (body is Enemy hitEnemy)
		{
			hitEnemy.TakeDamage(1);
		}
		QueueFree();
	}

    private void OnScreenExited()
    {
        QueueFree();
    }

	
}