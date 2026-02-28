using Godot;
using System;

public partial class GameManager : Node
{
    [Export] public PackedScene EnemyScene; 
    
    private Node2D _player;
    private RandomNumberGenerator _rng = new RandomNumberGenerator();
    private GameOverUI _gameOverUI;
    private Label _hpLabel;

    public override void _Ready()
    {
        _player = GetTree().GetFirstNodeInGroup("Player") as Node2D;

        var bg = new Background();
        bg.ZIndex = -10;
        CallDeferred(MethodName.AddBackground, bg);

        // Show start menu
        var startMenuScene = GD.Load<PackedScene>("res://Scene/StartMenu.tscn");
        var startMenu = startMenuScene.Instantiate<StartMenu>();
        AddChild(startMenu);

        var gameOverScene = GD.Load<PackedScene>("res://Scene/GameOverUI.tscn");
        _gameOverUI = gameOverScene.Instantiate<GameOverUI>();
        AddChild(_gameOverUI);

        var hud = new CanvasLayer();
        hud.Name = "HUD";
        _hpLabel = new Label();
        _hpLabel.Position = new Vector2(20, 20);
        _hpLabel.AddThemeFontSizeOverride("font_size", 24);
        hud.AddChild(_hpLabel);
        AddChild(hud);

        if (_player is Player player)
        {
            player.HpChanged += OnHpChanged;
            player.PlayerDied += OnPlayerDied;
            _hpLabel.Text = "HP: " + player.Hp + " / " + player.MaxHp;
        }

        Timer spawnTimer = new Timer();
        spawnTimer.WaitTime = 3.0f; 
        spawnTimer.Autostart = true;
        spawnTimer.Timeout += SpawnEnemy; 
        
        AddChild(spawnTimer);
    }

    private void OnHpChanged(int currentHp, int maxHp)
    {
        _hpLabel.Text = "HP: " + currentHp + " / " + maxHp;
    }

    private void OnPlayerDied()
    {
        int score = 0;
        if (_player is Player player)
            score = player.Score;
        _gameOverUI.Show(score);
    }

    private void AddBackground(Node bg)
    {
        GetTree().Root.AddChild(bg);
    }

    private void SpawnEnemy()
    {
        if (_player == null || EnemyScene == null) return;

        var enemy = EnemyScene.Instantiate<CharacterBody2D>();
        GetTree().Root.AddChild(enemy);

        float randomAngle = _rng.RandfRange(0, (float)Math.PI * 2);
        
        float spawnDistance = 1000f; 

        Vector2 spawnDirection = new Vector2((float)Math.Cos(randomAngle), (float)Math.Sin(randomAngle));
        
        enemy.GlobalPosition = _player.GlobalPosition + (spawnDirection * spawnDistance);
    }
}