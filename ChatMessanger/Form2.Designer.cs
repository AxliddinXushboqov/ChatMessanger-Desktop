namespace ChatMessanger
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            panel1 = new Panel();
            axliddinCircularPictureBox2 = new Controlls.AxliddinCircularPictureBox();
            button1 = new Button();
            axliddinCircularPictureBox1 = new Controlls.AxliddinCircularPictureBox();
            panel2 = new Panel();
            shadowPanel3 = new Controlls.ShadowPanel();
            label5 = new Label();
            label6 = new Label();
            panel3 = new Panel();
            shadowPanel1 = new Controlls.ShadowPanel();
            label4 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)axliddinCircularPictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)axliddinCircularPictureBox1).BeginInit();
            panel2.SuspendLayout();
            shadowPanel3.SuspendLayout();
            shadowPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(14, 22, 33);
            panel1.Controls.Add(axliddinCircularPictureBox2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(axliddinCircularPictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(471, 169);
            panel1.TabIndex = 0;
            panel1.MouseDown += panel1_MouseDown;
            panel1.MouseMove += panel1_MouseMove;
            panel1.MouseUp += panel1_MouseUp;
            // 
            // axliddinCircularPictureBox2
            // 
            axliddinCircularPictureBox2.BackColor = Color.White;
            axliddinCircularPictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            axliddinCircularPictureBox2.BorderColor = Color.Crimson;
            axliddinCircularPictureBox2.BorderColor2 = Color.DarkOrange;
            axliddinCircularPictureBox2.BorderLineStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            axliddinCircularPictureBox2.BorderSize = 6;
            axliddinCircularPictureBox2.Image = (Image)resources.GetObject("axliddinCircularPictureBox2.Image");
            axliddinCircularPictureBox2.InitialImage = (Image)resources.GetObject("axliddinCircularPictureBox2.InitialImage");
            axliddinCircularPictureBox2.Location = new Point(230, 84);
            axliddinCircularPictureBox2.Name = "axliddinCircularPictureBox2";
            axliddinCircularPictureBox2.Size = new Size(80, 77);
            axliddinCircularPictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            axliddinCircularPictureBox2.TabIndex = 5;
            axliddinCircularPictureBox2.TabStop = false;
            axliddinCircularPictureBox2.Click += axliddinCircularPictureBox2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(14, 22, 33);
            button1.FlatAppearance.BorderColor = Color.FromArgb(14, 22, 33);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(196, 43, 28);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(196, 43, 28);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.FromArgb(32, 43, 54);
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(417, 0);
            button1.Margin = new Padding(0);
            button1.Name = "button1";
            button1.Size = new Size(54, 35);
            button1.TabIndex = 4;
            button1.TabStop = false;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // axliddinCircularPictureBox1
            // 
            axliddinCircularPictureBox1.BackColor = Color.Transparent;
            axliddinCircularPictureBox1.BorderColor = Color.RoyalBlue;
            axliddinCircularPictureBox1.BorderColor2 = Color.HotPink;
            axliddinCircularPictureBox1.BorderLineStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            axliddinCircularPictureBox1.BorderSize = 3;
            axliddinCircularPictureBox1.Image = (Image)resources.GetObject("axliddinCircularPictureBox1.Image");
            axliddinCircularPictureBox1.InitialImage = (Image)resources.GetObject("axliddinCircularPictureBox1.InitialImage");
            axliddinCircularPictureBox1.Location = new Point(141, 3);
            axliddinCircularPictureBox1.Name = "axliddinCircularPictureBox1";
            axliddinCircularPictureBox1.Size = new Size(169, 142);
            axliddinCircularPictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            axliddinCircularPictureBox1.TabIndex = 3;
            axliddinCircularPictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(shadowPanel3);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(shadowPanel1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 169);
            panel2.Name = "panel2";
            panel2.Size = new Size(471, 513);
            panel2.TabIndex = 1;
            // 
            // shadowPanel3
            // 
            shadowPanel3.Controls.Add(label5);
            shadowPanel3.Controls.Add(label6);
            shadowPanel3.Dock = DockStyle.Top;
            shadowPanel3.Location = new Point(0, 76);
            shadowPanel3.Name = "shadowPanel3";
            shadowPanel3.ShadowColor = Color.FromArgb(14, 22, 33);
            shadowPanel3.ShadowOffsetX = 1;
            shadowPanel3.ShadowOffsetY = 1;
            shadowPanel3.ShadowSize = 1;
            shadowPanel3.Size = new Size(471, 53);
            shadowPanel3.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI Semibold", 9F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(285, 20);
            label5.Name = "label5";
            label5.Size = new Size(174, 20);
            label5.TabIndex = 3;
            label5.Text = "@AkhliddinKhushbokov";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI Semibold", 10F);
            label6.ForeColor = Color.White;
            label6.Location = new Point(12, 17);
            label6.Name = "label6";
            label6.Size = new Size(95, 23);
            label6.TabIndex = 3;
            label6.Text = "User Name";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(55, 82, 110);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 48);
            panel3.Name = "panel3";
            panel3.Size = new Size(471, 28);
            panel3.TabIndex = 7;
            // 
            // shadowPanel1
            // 
            shadowPanel1.Controls.Add(label4);
            shadowPanel1.Controls.Add(label3);
            shadowPanel1.Dock = DockStyle.Top;
            shadowPanel1.Location = new Point(0, 0);
            shadowPanel1.Name = "shadowPanel1";
            shadowPanel1.ShadowColor = Color.FromArgb(14, 22, 33);
            shadowPanel1.ShadowOffsetX = 5;
            shadowPanel1.ShadowOffsetY = 5;
            shadowPanel1.ShadowSize = 10;
            shadowPanel1.Size = new Size(471, 48);
            shadowPanel1.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Semibold", 9F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(312, 14);
            label4.Name = "label4";
            label4.Size = new Size(147, 20);
            label4.TabIndex = 2;
            label4.Text = "Axliddin Xushboqov";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 10F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(12, 14);
            label3.Name = "label3";
            label3.Size = new Size(56, 23);
            label3.TabIndex = 2;
            label3.Text = "Name";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(23, 33, 43);
            ClientSize = new Size(471, 682);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(50, 50);
            Name = "Form2";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Form2";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)axliddinCircularPictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)axliddinCircularPictureBox1).EndInit();
            panel2.ResumeLayout(false);
            shadowPanel3.ResumeLayout(false);
            shadowPanel3.PerformLayout();
            shadowPanel1.ResumeLayout(false);
            shadowPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Controlls.AxliddinCircularPictureBox axliddinCircularPictureBox1;
        private Button button1;
        private Controlls.AxliddinCircularPictureBox axliddinCircularPictureBox2;
        private Panel panel2;
        private Panel panel3;
        private Controlls.ShadowPanel shadowPanel1;
        private Label label4;
        private Label label3;
        private Controlls.ShadowPanel shadowPanel3;
        private Label label5;
        private Label label6;
    }
}