using System.Drawing;
using System.Drawing.Drawing2D;

public class RotatedText
{
    // Public properties for text, font, angle of rotation, origin point, and text color.
    public string Text { get; set; }
    public Font Font { get; set; }
    public float Angle { get; set; }  // 'Single' in VB = 'float' in C#
    public Point Origin { get; set; }
    public Color TextColor { get; set; } = Color.Black; // Default text color

    // Constructor initializes text, font, rotation angle, and origin point.
    public RotatedText(string text, Font font, float angle, Point origin)
    {
        Text = text;
        Font = font;
        Angle = angle;
        Origin = origin;
    }

    // Print method draws the rotated text.
    public void Print(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.HighQuality;  // Anti-aliasing for smooth rendering
        g.TranslateTransform(Origin.X, Origin.Y); // Moves drawing origin
        g.RotateTransform(Angle); // Rotates text by given angle
        
        using (SolidBrush brush = new SolidBrush(TextColor)) // Ensure proper memory cleanup
        {
            g.DrawString(Text, Font, brush, 0, 0); // Draw text at transformed origin
        }
        
        g.ResetTransform(); // Reset graphics state after drawing
    }
}