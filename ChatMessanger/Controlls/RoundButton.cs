using System.Drawing.Drawing2D;

namespace ChatMessanger.Controlls
{
        public class RoundButton : Button
        {
            public RoundButton()
            {
                this.FlatStyle = FlatStyle.Flat;
                this.FlatAppearance.BorderSize = 0;
                this.BackColor = Color.LightBlue;
                this.ForeColor = Color.White;
                this.Size = new Size(100, 100); // Default size, can be adjusted
            }

            protected override void OnPaint(PaintEventArgs pevent)
            {
                base.OnPaint(pevent);

                // Make the graphics object smoother
                pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Draw shadow
                DrawShadow(pevent.Graphics);

                // Draw the button
                DrawButton(pevent.Graphics);
            }

            private void DrawShadow(Graphics g)
            {
                int shadowSize = 5;
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(new Rectangle(
                        shadowSize, shadowSize, this.Width - shadowSize * 2, this.Height - shadowSize * 2));
                    using (PathGradientBrush brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Color.FromArgb(180, Color.Black);
                        brush.SurroundColors = new Color[] { Color.Transparent };
                        brush.FocusScales = new PointF(0.9f, 0.9f);
                        g.FillPath(brush, path);
                    }
                }
            }

            private void DrawButton(Graphics g)
            {
                int shadowSize = 5;
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(new Rectangle(
                        shadowSize, shadowSize, this.Width - shadowSize * 2, this.Height - shadowSize * 2));
                    using (SolidBrush brush = new SolidBrush(this.BackColor))
                    {
                        g.FillPath(brush, path);
                    }
                    using (Pen pen = new Pen(this.ForeColor, 2))
                    {
                        g.DrawPath(pen, path);
                    }
                }

                // Draw the text
                TextRenderer.DrawText(g, this.Text, this.Font, this.ClientRectangle, this.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            protected override void OnResize(EventArgs e)
            {
                base.OnResize(e);
                this.Invalidate();
            }
        }

        public class MainForm : Form
        {
            public MainForm()
            {
                var roundButton = new RoundButton
                {
                    Text = "Click Me",
                    Size = new Size(100, 100),
                    Location = new Point(50, 50)
                };

                this.Controls.Add(roundButton);

                this.Text = "Round Button Example";
                this.Size = new Size(200, 200);
            }
        }
}