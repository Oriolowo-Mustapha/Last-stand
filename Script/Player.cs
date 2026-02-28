using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 300f;
    [Export] public float FireRate = 0.2f;
    [Export] public int MaxHp = 100;

    private PackedScene _bulletScene;
    private float _fireCooldown = 0f;
    private Marker2D _Muzzle;
    private int _hp = 100;
    private float _damageCooldown = 1.0f;
    private bool _isDead = false;

    public int Hp => _hp;
    public int Score { get; set; } = 0;

    [Signal] public delegate void HpChangedEventHandler(int currentHp, int maxHp);
    [Signal] public delegate void PlayerDiedEventHandler();

    public override void _Ready()
    {
        _hp = MaxHp;
        _bulletScene = GD.Load<PackedScene>("res://Scene/Bullet.tscn");
        _Muzzle = GetNode<Marker2D>("Muzzle");

        var hurtArea = GetNode<Area2D>("HurtArea");
        hurtArea.BodyEntered += OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead) return;

        Vector2 direction = Vector2.Zero;
        if (Input.IsKeyPressed(Key.W)) direction.Y -= 1;
        if (Input.IsKeyPressed(Key.S)) direction.Y += 1;
        if (Input.IsKeyPressed(Key.A)) direction.X -= 1;
        if (Input.IsKeyPressed(Key.D)) direction.X += 1;

        Velocity = direction.Normalized() * Speed;
        MoveAndSlide();

        LookAt(GetGlobalMousePosition());

        _fireCooldown -= (float)delta;
        if (Input.IsMouseButtonPressed(MouseButton.Left) && _fireCooldown <= 0f)
        {
            Shoot();
            _fireCooldown = FireRate;
        }

        if (_damageCooldown > 0f)
            _damageCooldown -= (float)delta;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (_isDead) return;
        if (body is Enemy && _damageCooldown <= 0f)
        {
            TakeDamage(10);
            _damageCooldown = 0.5f;
        }
    }

    public void TakeDamage(int amount)
    {
        _hp -= amount;
        if (_hp < 0) _hp = 0;
        EmitSignal(SignalName.HpChanged, _hp, MaxHp);

        if (_hp <= 0)
        {
            _isDead = true;
            EmitSignal(SignalName.PlayerDied);
        }
    }

    private void Shoot()
    {
        var bullet = _bulletScene.Instantiate<Bullet>();
        GetTree().Root.AddChild(bullet);

        bullet.GlobalPosition = _Muzzle.GlobalPosition;

        bullet.Init(GetGlobalMousePosition() - _Muzzle.GlobalPosition);

        SoundManager.Instance?.PlayShoot();
    }
}