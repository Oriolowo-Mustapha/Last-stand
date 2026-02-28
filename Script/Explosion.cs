using Godot;

public partial class Explosion : Node2D
{
    private float _lifetime = 0.4f;
    private float _elapsed = 0f;
    private Color _color = new Color(1f, 0.6f, 0.1f);

    public override void _Process(double delta)
    {
        _elapsed += (float)delta;
        if (_elapsed >= _lifetime)
        {
            QueueFree();
            return;
        }
        QueueRedraw();
    }

    public override void _Draw()
    {
        float progress = _elapsed / _lifetime;

        // Outer explosion ring
        float outerRadius = Mathf.Lerp(5f, 50f, progress);
        float outerAlpha = 1f - progress;
        DrawCircle(Vector2.Zero, outerRadius, new Color(1f, 0.4f, 0f, outerAlpha * 0.5f));

        // Inner bright flash
        float innerRadius = Mathf.Lerp(3f, 25f, progress);
        float innerAlpha = 1f - (progress * progress);
        DrawCircle(Vector2.Zero, innerRadius, new Color(1f, 0.9f, 0.3f, innerAlpha));

        // Core white flash
        if (progress < 0.3f)
        {
            float coreRadius = Mathf.Lerp(2f, 15f, progress / 0.3f);
            float coreAlpha = 1f - (progress / 0.3f);
            DrawCircle(Vector2.Zero, coreRadius, new Color(1f, 1f, 1f, coreAlpha));
        }

        // Particles / sparks
        for (int i = 0; i < 8; i++)
        {
            float angle = (Mathf.Tau / 8) * i;
            float dist = Mathf.Lerp(5f, 40f, progress);
            float sparkAlpha = 1f - progress;
            float sparkSize = Mathf.Lerp(3f, 1f, progress);
            Vector2 pos = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * dist;
            DrawCircle(pos, sparkSize, new Color(1f, 0.7f, 0.2f, sparkAlpha));
        }
    }
}
