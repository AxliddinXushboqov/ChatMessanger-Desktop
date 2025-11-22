using System.Drawing.Drawing2D;

namespace ChatMessanger.Controlls
{
    public class RoundedTextBox : UserControl
    {
        private TextBox textBox;
        private Color borderColor = Color.Gray;
        private Color backgroundColor = Color.White;
        private Color textColor = Color.Black;
        private int borderRadius = 15;

        public RoundedTextBox()
        {
            textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Location = new Point(5, 5),
                Width = this.Width - 10,
                Height = this.Height - 10,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = textColor,
                BackColor = backgroundColor
            };

            this.Controls.Add(textBox);
            this.Padding = new Padding(5);
            this.BackColor = Color.Transparent;
            this.Size = new Size(200, 30);
        }

        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        public Color BackgroundColor
        {
            get => backgroundColor;
            set { backgroundColor = value; textBox.BackColor = value; Invalidate(); }
        }

        public Color TextColor
        {
            get => textColor;
            set { textColor = value; textBox.ForeColor = value; Invalidate(); }
        }

        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw the rounded rectangle
            using (GraphicsPath path = GetRoundedRectPath(this.ClientRectangle, borderRadius))
            {
                using (SolidBrush brush = new SolidBrush(backgroundColor))
                {
                    e.Graphics.FillPath(brush, path);
                }
                using (Pen pen = new Pen(borderColor, 2))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            textBox.Width = this.Width - 10;
            textBox.Height = this.Height - 10;
            this.Invalidate();
        }

        public override string Text
        {
            get => textBox.Text;
            set => textBox.Text = value;
        }
    }
}