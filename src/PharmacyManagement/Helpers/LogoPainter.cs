using System.Drawing.Drawing2D;

namespace PharmacyManagement.Helpers
{
    /// <summary>
    /// Draws the application logo (a green pharmacy cross) with GDI+, so the
    /// project needs no image file or resource. Used by the Paint event of
    /// the logo PictureBox on the login form and the dashboard.
    /// </summary>
    public static class LogoPainter
    {
        public static void DrawPharmacyCross(Graphics graphics, Rectangle area)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int size = Math.Min(area.Width, area.Height);
            int margin = size / 8;
            int arm = (size - 2 * margin) / 3;      // thickness of the arms of the cross
            int left = area.Left + (area.Width - size) / 2 + margin;
            int top = area.Top + (area.Height - size) / 2 + margin;

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(0, 150, 100)))
            {
                graphics.FillRectangle(brush, left + arm, top, arm, 3 * arm);       // vertical bar
                graphics.FillRectangle(brush, left, top + arm, 3 * arm, arm);       // horizontal bar
            }
        }
    }
}
