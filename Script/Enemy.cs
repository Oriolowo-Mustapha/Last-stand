using Godot;

public partial class Enemy : CharacterBody2D
{
    [Export] public float Speed = 50f; 
    [Export] public int Health = 2;
    [Export] public float FireRate = 2.0f;

    private Node2D _player;
    private PackedScene _bulletScene;
    private float _fireCooldown = 0f;

    public override void _Ready()
    {
        _player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
        _bulletScene = GD.Load<PackedScene>("res://Scene/EnemyBullet.tscn");
        _fireCooldown = FireRate;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_player == null || !IsInstanceValid(_player) || !_player.IsInsideTree())
            return;

        Vector2 direction = (_player.GlobalPosition - GlobalPosition).Normalized();
        
        Velocity = direction * Speed;
        MoveAndSlide();

        LookAt(_player.GlobalPosition);

        _fireCooldown -= (float)delta;
        if (_fireCooldown <= 0f)
        {
            Shoot();
            _fireCooldown = FireRate;
        }
    }

    private void Shoot()
    {
        if (_player == null || !IsInstanceValid(_player) || _bulletScene == null)
            return;

        var bullet = _bulletScene.Instantiate<EnemyBullet>();
        GetTree().Root.AddChild(bullet);
        bullet.GlobalPosition = GlobalPosition;

        Vector2 direction = (_player.GlobalPosition - GlobalPosition).Normalized();
        bullet.Init(direction);
    }

    public void TakeDamage(int damageAmount)
    {
        Health -= damageAmount;
        
        if (Health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        var player = GetTree().GetFirstNodeInGroup("Player") as Player;
        if (player != null)
            player.Score += 10;
        SoundManager.Instance?.PlayEnemyDeath();

        var explosion = new Explosion();
        explosion.GlobalPosition = GlobalPosition;
        explosion.ZIndex = 10;
        GetTree().Root.AddChild(explosion);

        QueueFree();
    }
}