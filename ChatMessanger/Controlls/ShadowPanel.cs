using System.Drawing.Drawing2D;

namespace ChatMessanger.Controlls
{
    public class ShadowPanel : Panel
    {
        private int shadowSize = 10;
        private Color shadowColor = Color.Black;
        private int shadowOffsetX = 5;
        private int shadowOffsetY = 5;

        public int ShadowSize
        {
            get { return shadowSize; }
            set { shadowSize = value; Invalidate(); }
        }

        public Color ShadowColor
        {
            get { return shadowColor; }
            set { shadowColor = value; Invalidate(); }
        }

        public int ShadowOffsetX
        {
            get { return shadowOffsetX; }
            set { shadowOffsetX = value; Invalidate(); }
        }

        public int ShadowOffsetY
        {
            get { return shadowOffsetY; }
            set { shadowOffsetY = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Draw the shadow
            DrawShadow(e.Graphics, this.ClientRectangle);
        }

        private void DrawShadow(Graphics g, Rectangle rect)
        {
            Rectangle shadowRect = new Rectangle(
                rect.X + shadowOffsetX,
                rect.Y + shadowOffsetY,
                rect.Width,
                rect.Height);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddRectangle(shadowRect);

                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(0, shadowColor);
                    brush.SurroundColors = new Color[] { shadowColor };
                    brush.FocusScales = new PointF(0.0f, 0.0f);

                    g.FillRectangle(brush, shadowRect);
                }
            }
        }
    }
}