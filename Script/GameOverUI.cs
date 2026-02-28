using Godot;

public partial class GameOverUI : CanvasLayer
{
    private Label _scoreLabel;
    private Label _gameOverLabel;
    private Button _restartButton;
    private Panel _panel;

    public override void _Ready()
    {
        _panel = GetNode<Panel>("Panel");
        _gameOverLabel = GetNode<Label>("Panel/GameOverLabel");
        _scoreLabel = GetNode<Label>("Panel/ScoreLabel");
        _restartButton = GetNode<Button>("Panel/RestartButton");

        _restartButton.Pressed += OnRestartPressed;
        _panel.Visible = false;
    }

    public void Show(int score)
    {
        _scoreLabel.Text = "Score: " + score;
        _panel.Visible = true;
        GetTree().Paused = true;
        ProcessMode = ProcessModeEnum.Always;
    }

    private void OnRestartPressed()
    {
        GetTree().Paused = false;

        // Clean up all nodes added to root (enemies, bullets, background)
        var root = GetTree().Root;
        foreach (var child in root.GetChildren())
        {
            if (child is Enemy || child is Bullet || child is EnemyBullet || child is Background || child is Explosion)
            {
                child.QueueFree();
            }
        }

        GetTree().ReloadCurrentScene();
    }
}
