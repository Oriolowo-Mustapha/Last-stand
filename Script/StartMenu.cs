using Godot;

public partial class StartMenu : CanvasLayer
{
    public override void _Ready()
    {
        var startButton = GetNode<Button>("Panel/StartButton");
        startButton.Pressed += OnStartPressed;
        GetTree().Paused = true;
        ProcessMode = ProcessModeEnum.Always;
    }

    private void OnStartPressed()
    {
        GetTree().Paused = false;
        QueueFree();
    }
}
