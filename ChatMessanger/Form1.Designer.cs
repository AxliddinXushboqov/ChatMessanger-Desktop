namespace ChatMessanger
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            button5 = new Button();
            button4 = new Button();
            button1 = new Button();
            panel8 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            flowLayoutPanelSearch = new FlowLayoutPanel();
            verticalScrollBar = new VScrollBar();
            panel6 = new Panel();
            roundedTextBox1 = new ChatMessanger.Controlls.RoundedTextBox();
            panel2 = new Panel();
            button8 = new Button();
            axliddinCircularPictureBox1 = new ChatMessanger.Controlls.AxliddinCircularPictureBox();
            panel3 = new Panel();
            flowLayoutPanelMessages = new FlowLayoutPanel();
            panel11 = new Panel();
            button7 = new Button();
            button6 = new Button();
            panel4 = new Panel();
            panel5 = new Panel();
            textBox1 = new TextBox();
            button3 = new Button();
            button2 = new Button();
            panel1.SuspendLayout();
            panel8.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel6.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)axliddinCircularPictureBox1).BeginInit();
            panel3.SuspendLayout();
            panel11.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(14, 22, 33);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1243, 27);
            panel1.TabIndex = 0;
            panel1.DoubleClick += panel1_Clicked;
            panel1.MouseDown += panel1_MouseDown;
            panel1.MouseMove += panel1_MouseMove;
            panel1.MouseUp += panel1_MouseUp;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(14, 22, 33);
            button5.Dock = DockStyle.Right;
            button5.FlatAppearance.BorderColor = Color.FromArgb(14, 22, 33);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.ForeColor = Color.FromArgb(32, 43, 54);
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.Location = new Point(1102, 0);
            button5.Margin = new Padding(0);
            button5.Name = "button5";
            button5.Size = new Size(46, 27);
            button5.TabIndex = 2;
            button5.TabStop = false;
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(14, 22, 33);
            button4.Dock = DockStyle.Right;
            button4.FlatAppearance.BorderColor = Color.FromArgb(14, 22, 33);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.ForeColor = Color.FromArgb(32, 43, 54);
            button4.Image = (Image)resources.GetObject("button4.Image");
            button4.Location = new Point(1148, 0);
            button4.Margin = new Padding(0);
            button4.Name = "button4";
            button4.Size = new Size(46, 27);
            button4.TabIndex = 1;
            button4.TabStop = false;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            button4.MouseEnter += MinimizerButton_MouseEnter;
            button4.MouseLeave += Button_MouseLeave;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(14, 22, 33);
            button1.Cursor = Cursors.No;
            button1.Dock = DockStyle.Right;
            button1.FlatAppearance.BorderColor = Color.FromArgb(14, 22, 33);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(196, 43, 28);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(196, 43, 28);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.FromArgb(32, 43, 54);
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(1194, 0);
            button1.Margin = new Padding(0);
            button1.Name = "button1";
            button1.Size = new Size(49, 27);
            button1.TabIndex = 0;
            button1.TabStop = false;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            button1.MouseEnter += CloseButton_MouseEnter;
            button1.MouseLeave += Button_MouseLeave;
            // 
            // panel8
            // 
            panel8.BackColor = Color.FromArgb(14, 22, 33);
            panel8.Controls.Add(flowLayoutPanel1);
            panel8.Controls.Add(verticalScrollBar);
            panel8.Controls.Add(panel6);
            panel8.Controls.Add(panel2);
            panel8.Dock = DockStyle.Left;
            panel8.Location = new Point(0, 27);
            panel8.Margin = new Padding(3, 2, 3, 2);
            panel8.Name = "panel8";
            panel8.Size = new Size(299, 530);
            panel8.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(flowLayoutPanelSearch);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(65, 34);
            flowLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(213, 496);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // flowLayoutPanelSearch
            // 
            flowLayoutPanelSearch.Location = new Point(3, 2);
            flowLayoutPanelSearch.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanelSearch.Name = "flowLayoutPanelSearch";
            flowLayoutPanelSearch.Size = new Size(216, 496);
            flowLayoutPanelSearch.TabIndex = 2;
            // 
            // verticalScrollBar
            // 
            verticalScrollBar.Dock = DockStyle.Right;
            verticalScrollBar.Location = new Point(278, 34);
            verticalScrollBar.Name = "verticalScrollBar";
            verticalScrollBar.Size = new Size(21, 496);
            verticalScrollBar.TabIndex = 0;
            verticalScrollBar.Scroll += verticalScrollBar_Scroll;
            // 
            // panel6
            // 
            panel6.Controls.Add(roundedTextBox1);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(65, 0);
            panel6.Margin = new Padding(3, 2, 3, 2);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(13, 11, 13, 11);
            panel6.Size = new Size(234, 34);
            panel6.TabIndex = 1;
            // 
            // roundedTextBox1
            // 
            roundedTextBox1.BackColor = Color.FromArgb(14, 22, 33);
            roundedTextBox1.BackgroundColor = Color.FromArgb(32, 43, 54);
            roundedTextBox1.BorderColor = Color.Gray;
            roundedTextBox1.BorderRadius = 15;
            roundedTextBox1.Location = new Point(4, 2);
            roundedTextBox1.Margin = new Padding(3, 2, 3, 2);
            roundedTextBox1.Name = "roundedTextBox1";
            roundedTextBox1.Padding = new Padding(4);
            roundedTextBox1.Size = new Size(224, 28);
            roundedTextBox1.TabIndex = 0;
            roundedTextBox1.TextColor = Color.Black;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(32, 43, 54);
            panel2.Controls.Add(button8);
            panel2.Controls.Add(axliddinCircularPictureBox1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(65, 530);
            panel2.TabIndex = 0;
            // 
            // button8
            // 
            button8.Dock = DockStyle.Bottom;
            button8.FlatAppearance.BorderColor = Color.FromArgb(14, 22, 33);
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 22, 33);
            button8.FlatAppearance.MouseOverBackColor = Color.FromArgb(14, 22, 33);
            button8.FlatStyle = FlatStyle.Flat;
            button8.Image = (Image)resources.GetObject("button8.Image");
            button8.Location = new Point(0, 492);
            button8.Margin = new Padding(3, 2, 3, 2);
            button8.Name = "button8";
            button8.Size = new Size(65, 38);
            button8.TabIndex = 1;
            button8.UseVisualStyleBackColor = true;
            // 
            // axliddinCircularPictureBox1
            // 
            axliddinCircularPictureBox1.BorderColor = Color.RoyalBlue;
            axliddinCircularPictureBox1.BorderColor2 = Color.HotPink;
            axliddinCircularPictureBox1.BorderLineStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            axliddinCircularPictureBox1.BorderSize = 2;
            axliddinCircularPictureBox1.Image = (Image)resources.GetObject("axliddinCircularPictureBox1.Image");
            axliddinCircularPictureBox1.Location = new Point(0, 0);
            axliddinCircularPictureBox1.Margin = new Padding(3, 2, 3, 2);
            axliddinCircularPictureBox1.Name = "axliddinCircularPictureBox1";
            axliddinCircularPictureBox1.Size = new Size(61, 52);
            axliddinCircularPictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            axliddinCircularPictureBox1.TabIndex = 0;
            axliddinCircularPictureBox1.TabStop = false;
            axliddinCircularPictureBox1.Click += axliddinCircularPictureBox1_Click_1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(32, 43, 54);
            panel3.Controls.Add(flowLayoutPanelMessages);
            panel3.Controls.Add(panel11);
            panel3.Controls.Add(panel4);
            panel3.Dock = DockStyle.Fill;
            panel3.ForeColor = Color.FromArgb(32, 43, 54);
            panel3.Location = new Point(299, 27);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(944, 530);
            panel3.TabIndex = 2;
            // 
            // flowLayoutPanelMessages
            // 
            flowLayoutPanelMessages.AutoScroll = true;
            flowLayoutPanelMessages.AutoScrollMinSize = new Size(-1, -1);
            flowLayoutPanelMessages.AutoSize = true;
            flowLayoutPanelMessages.BackColor = Color.FromArgb(32, 43, 54);
            flowLayoutPanelMessages.Dock = DockStyle.Fill;
            flowLayoutPanelMessages.Location = new Point(0, 34);
            flowLayoutPanelMessages.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanelMessages.Name = "flowLayoutPanelMessages";
            flowLayoutPanelMessages.Size = new Size(944, 458);
            flowLayoutPanelMessages.TabIndex = 3;
            flowLayoutPanelMessages.Tag = "Type Text....";
            flowLayoutPanelMessages.Paint += flowLayoutPanelMessages_Paint;
            // 
            // panel11
            // 
            panel11.BackColor = Color.FromArgb(23, 33, 43);
            panel11.Controls.Add(button7);
            panel11.Controls.Add(button6);
            panel11.Dock = DockStyle.Top;
            panel11.Location = new Point(0, 0);
            panel11.Margin = new Padding(3, 2, 3, 2);
            panel11.Name = "panel11";
            panel11.Size = new Size(944, 34);
            panel11.TabIndex = 2;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(23, 33, 43);
            button7.Dock = DockStyle.Right;
            button7.FlatAppearance.BorderColor = Color.FromArgb(23, 33, 43);
            button7.FlatStyle = FlatStyle.Flat;
            button7.ForeColor = Color.LightGray;
            button7.Image = (Image)resources.GetObject("button7.Image");
            button7.Location = new Point(872, 0);
            button7.Margin = new Padding(3, 2, 3, 2);
            button7.Name = "button7";
            button7.Size = new Size(36, 34);
            button7.TabIndex = 1;
            button7.TabStop = false;
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(23, 33, 43);
            button6.Dock = DockStyle.Right;
            button6.FlatAppearance.BorderColor = Color.FromArgb(23, 33, 43);
            button6.FlatStyle = FlatStyle.Flat;
            button6.ForeColor = Color.LightSkyBlue;
            button6.Image = (Image)resources.GetObject("button6.Image");
            button6.Location = new Point(908, 0);
            button6.Margin = new Padding(3, 2, 3, 2);
            button6.Name = "button6";
            button6.Size = new Size(36, 34);
            button6.TabIndex = 0;
            button6.TabStop = false;
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(14, 22, 33);
            panel4.Controls.Add(panel5);
            panel4.Controls.Add(button3);
            panel4.Controls.Add(button2);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 492);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(944, 38);
            panel4.TabIndex = 0;
            // 
            // panel5
            // 
            panel5.Controls.Add(textBox1);
            panel5.Dock = DockStyle.Bottom;
            panel5.Location = new Point(51, 15);
            panel5.Margin = new Padding(3, 2, 3, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(844, 23);
            panel5.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(14, 22, 33);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Dock = DockStyle.Top;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.ForeColor = Color.Gray;
            textBox1.Location = new Point(0, 0);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Name = "textBox1";
            textBox1.RightToLeft = RightToLeft.No;
            textBox1.Size = new Size(844, 18);
            textBox1.TabIndex = 0;
            textBox1.Tag = "Type Text....";
            textBox1.Click += textBox1_Click;
            textBox1.KeyDown += textBox1_KeyDown;
            // 
            // button3
            // 
            button3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button3.BackColor = Color.FromArgb(14, 22, 33);
            button3.Dock = DockStyle.Right;
            button3.FlatAppearance.BorderColor = Color.FromArgb(14, 22, 33);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.Location = new Point(895, 0);
            button3.Margin = new Padding(3, 2, 3, 2);
            button3.Name = "button3";
            button3.Size = new Size(49, 38);
            button3.TabIndex = 2;
            button3.TabStop = false;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button2.BackColor = Color.FromArgb(14, 22, 33);
            button2.Dock = DockStyle.Left;
            button2.FlatAppearance.BorderColor = Color.FromArgb(14, 22, 33);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(0, 0);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(51, 38);
            button2.TabIndex = 1;
            button2.TabStop = false;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1243, 557);
            Controls.Add(panel3);
            Controls.Add(panel8);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel8.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)axliddinCircularPictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel11.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel8;
        private Panel panel3;
        private Button button1;
        private Panel panel4;
        private TextBox textBox1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Panel panel5;
        private Controlls.AxliddinCircularPictureBox axliddinCircularPictureBox1;
        private FlowLayoutPanel flowLayoutPanelMessages;
        private Panel panel11;
        private Button button6;
        private Button button7;
        private Panel panel2;
        private Button button8;
        private Panel panel6;
        private Controlls.RoundedTextBox roundedTextBox1;
        private FlowLayoutPanel flowLayoutPanelSearch;
        private VScrollBar verticalScrollBar;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
