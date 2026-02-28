using Godot;

public partial class Background : Node2D
{
    private const int GridSize = 64;
    private const int GridExtent = 4000;
    private Color _bgColor = new Color(0.15f, 0.15f, 0.2f);
    private Color _lineColor = new Color(0.25f, 0.25f, 0.35f);

    public override void _Draw()
    {
        // Draw background fill
        DrawRect(new Rect2(-GridExtent, -GridExtent, GridExtent * 2, GridExtent * 2), _bgColor);

        // Draw vertical grid lines
        for (int x = -GridExtent; x <= GridExtent; x += GridSize)
        {
            DrawLine(new Vector2(x, -GridExtent), new Vector2(x, GridExtent), _lineColor, 1.0f);
        }

        // Draw horizontal grid lines
        for (int y = -GridExtent; y <= GridExtent; y += GridSize)
        {
            DrawLine(new Vector2(-GridExtent, y), new Vector2(GridExtent, y), _lineColor, 1.0f);
        }
    }
}
