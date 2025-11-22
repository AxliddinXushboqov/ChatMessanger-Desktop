using ChatMessanger.Controlls;
using ChatMessanger.Models;
using Newtonsoft.Json;

namespace ChatMessanger
{
    public partial class Form1 : Form
    {
        List<Models.Message> messages;
        private List<UserChat> userChats;
        private Point lastPoint;
        private bool isDragging;
        public Form1()
        {
            InitializeComponent();
            LoadContacts();
            LoadMessages(null);
            Scroll();

            flowLayoutPanelMessages.WrapContents = false;
            flowLayoutPanelMessages.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelMessages.AutoScroll = true;

            // Gorizontal scrollni kod orqali o'chirish
            flowLayoutPanelMessages.HorizontalScroll.Enabled = false;
            flowLayoutPanelMessages.HorizontalScroll.Visible = false;
            flowLayoutPanelMessages.HorizontalScroll.Maximum = 0;
            flowLayoutPanelMessages.AutoScroll = true;



            // Set up the scrollbar properties
            verticalScrollBar.Minimum = 0;
            verticalScrollBar.LargeChange = 10; // Adjust as needed
            verticalScrollBar.SmallChange = 1; // Adjust as needed

            // Attach event handler for scrollbar
            verticalScrollBar.Scroll += verticalScrollBar_Scroll;
        }

        private void Scroll()
        {
            this.flowLayoutPanelSearch = new System.Windows.Forms.FlowLayoutPanel();
            this.verticalScrollBar = new System.Windows.Forms.VScrollBar();
            this.SuspendLayout();

            // 
            // flowLayoutPanelSearch
            // 
            this.flowLayoutPanelSearch.Location = new System.Drawing.Point(50, 50);
            this.flowLayoutPanelSearch.Name = "flowLayoutPanelSearch";
            this.flowLayoutPanelSearch.Size = new System.Drawing.Size(300, 200);
            this.flowLayoutPanelSearch.TabIndex = 0;
            this.flowLayoutPanelSearch.WrapContents = false; // Adjust other properties as needed

            this.Controls.Add(this.flowLayoutPanelSearch);

            // 
            // verticalScrollBar
            // 
            this.verticalScrollBar.Location = new System.Drawing.Point(360, 50); // Adjust location
            this.verticalScrollBar.Name = "verticalScrollBar";
            this.verticalScrollBar.Size = new System.Drawing.Size(17, 200); // Adjust size
            this.verticalScrollBar.TabIndex = 1;

            this.Controls.Add(this.verticalScrollBar);

            this.Name = "MainForm";
            this.Text = "MainForm";
            this.ResumeLayout(false);
        }


        private void LoadContacts()
        {
            try
            {
                // Load product data from JSON file
                var userChatJson = File.ReadAllText(@"C:\Users\User\Desktop\ChatMessanger\ChatMessanger\UserChat.json");
                userChats = JsonConvert.DeserializeObject<List<UserChat>>(userChatJson);

                // Variable to store the previously selected product control and label
                UserControl previouslySelectedControl = null;
                Label previouslySelectedLabel = null;
                Color originalColor = Color.FromArgb(14, 22, 33);

                foreach (var product in userChats)
                {
                    // Create product control
                    var productControl = new UserControl();
                    productControl.Size = new Size(280, 70);
                    productControl.BackColor = originalColor; // Set the original color

                    // Create PictureBox for product image
                    var pictureBox = new AxliddinCircularPictureBox();
                    pictureBox.Image = Image.FromFile(product.Image);
                    pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                    pictureBox.Size = new Size(70, 60);
                    pictureBox.Location = new Point(20, 10);
                    pictureBox.BorderLineStyle = System.Drawing.Drawing2D.DashStyle.DashDot;
                    pictureBox.BorderSize = 3;

                    // Create Label for product name
                    var nameLabel = new Label();
                    nameLabel.Text = product.Name + " " + product.LastName;
                    nameLabel.AutoSize = false;
                    nameLabel.ForeColor = Color.FromArgb(198, 198, 198);
                    nameLabel.TextAlign = ContentAlignment.MiddleRight;
                    nameLabel.Size = new Size(130, 30);
                    nameLabel.BackColor = originalColor; // Set the original color
                    nameLabel.FlatStyle = FlatStyle.Standard;
                    nameLabel.Location = new Point(100, 15);

                    // Add controls to product control
                    productControl.Controls.Add(pictureBox);
                    productControl.Controls.Add(nameLabel);

                    // Create and add ContextMenuStrip for delete option
                    var contextMenu = new ContextMenuStrip();
                    var deleteMenuItem = new ToolStripMenuItem("Delete");
                    deleteMenuItem.BackColor = Color.FromArgb(14, 22, 33);
                    deleteMenuItem.ForeColor = Color.Silver;
                    deleteMenuItem.Click += (sender, e) => DeleteControl(productControl);

                    EventHandler onClickHandler = (sender, e) =>
                    {
                        // Revert the previously selected control's color
                        if (previouslySelectedControl != null)
                        {
                            previouslySelectedControl.BackColor = originalColor;
                            if (previouslySelectedLabel != null)
                            {
                                previouslySelectedLabel.BackColor = originalColor;
                            }
                        }

                        // Set the new selected control's color
                        productControl.BackColor = Color.FromArgb(43, 82, 120);
                        nameLabel.BackColor = Color.FromArgb(43, 82, 120);
                        previouslySelectedControl = productControl;
                        previouslySelectedLabel = nameLabel;

                        // Handle load messages
                        string jsonFilePath = @"C:\Users\User\Desktop\ChatMessanger\ChatMessanger\Message.json";
                        string json = File.ReadAllText(jsonFilePath);
                        messages = JsonConvert.DeserializeObject<List<Models.Message>>(json);
                        LoadMessages(messages);
                    };

                    // Attach the same click event handler to all relevant controls
                    nameLabel.Click += onClickHandler;
                    pictureBox.Click += onClickHandler;
                    productControl.Click += onClickHandler;

                    contextMenu.Items.Add(deleteMenuItem);
                    productControl.ContextMenuStrip = contextMenu;

                    // Add product control to FlowLayoutPanel
                    flowLayoutPanelSearch.Controls.Add(productControl);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading contacts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteControl(UserControl productControl)
        {
            flowLayoutPanelSearch.Controls.Remove(productControl);
        }

        private void DeletePictureBox(PictureBox pictureBox)
        {
            flowLayoutPanelSearch.Controls.Remove(pictureBox);
        }


        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                lastPoint = e.Location;
                isDragging = true;
            }
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                int dx = e.X - lastPoint.X;
                int dy = e.Y - lastPoint.Y;
                this.Location = new Point(this.Left + dx, this.Top + dy);
            }
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal; // Restore window size
                //button4.Image = Image.FromFile(@"C:\Users\User\Downloads\expand (5).png");
            }
            else
            {
                this.WindowState = FormWindowState.Maximized; // Maximize window
                //button4.Image = Image.FromFile(@"C:\Users\User\Downloads\minimize.png");
            }
            flowLayoutPanelMessages.Focus();
        }

        private void LoadMessages(List<ChatMessanger.Models.Message> messages)
        {
            try
            {
                flowLayoutPanelMessages.Controls.Clear();
                if (messages != null)
                {
                    panel11.Show();
                    panel4.Show();

                    foreach (var message in messages)
                    {
                        var messageControl = new RoundControl
                        {
                            AutoSize = true,
                            MaximumSize = new Size(500, 1000), // Set max width to 80 and allow height to grow
                            BackgroundColor = Color.FromArgb(24, 37, 51), // Adjust background color as needed
                            BorderColor = Color.FromArgb(24, 37, 51), // Adjust border color as needed
                            BorderWidth = 2,
                            Radius = 10,
                            Padding = new Padding(15),
                            Margin = new Padding(40, 0, 550, 20),
                        };

                        // Create and configure Label for username
                        var textLabel = new Label
                        {
                            Text = $"{message.Username} \n{message.Text} \n\n{message.CreatedDate.Hour}:{message.CreatedDate.Minute}",
                            AutoSize = true,
                            ForeColor = Color.White,
                            BackColor = Color.FromArgb(24, 37, 51),
                            TextAlign = ContentAlignment.MiddleLeft,
                            MaximumSize = new Size(400, 800), // Set max width to 70 to fit within messageControl
                            Location = new Point(15, 15)
                        };

                        // Add controls to message control
                        messageControl.Controls.Add(textLabel);

                        var pictureBox = new AxliddinCircularPictureBox
                        {
                            SizeMode = PictureBoxSizeMode.StretchImage,
                            Size = new Size(50, 50), // Adjust size as needed
                            Location = new Point(10, 10), // Adjust position as needed
                            Margin = new Padding(10, 20, 550, 0),
                        };

                        if (message.UserId == 1)
                        {
                            messageControl.BackgroundColor = Color.FromArgb(43, 82, 120);
                            messageControl.BorderColor = Color.FromArgb(43, 82, 120);
                            textLabel.BackColor = Color.FromArgb(43, 82, 120);
                            pictureBox.Image = axliddinCircularPictureBox1.Image;
                        }
                        else
                        {
                            pictureBox.Image = Image.FromFile(@"C:\Users\User\Desktop\images.png");
                        }

                        if (this.WindowState == FormWindowState.Maximized)
                        {
                            pictureBox.Margin = new Padding(10, 20, 800, 0);
                            messageControl.Margin = new Padding(40, 0, 800, 20);
                        }

                        // Create and add ContextMenuStrip
                        var contextMenu = new ContextMenuStrip();
                        var deleteMenuItem = new ToolStripMenuItem("Delete");
                        deleteMenuItem.BackColor = Color.FromArgb(14, 22, 33);
                        deleteMenuItem.ForeColor = Color.Silver;
                        deleteMenuItem.Click += (sender, e) =>
                        {
                            if (messageControl is UserControl)
                                DeleteControl(messageControl as UserControl);

                            if (pictureBox is PictureBox)
                                DeletePictureBox(pictureBox as PictureBox);
                        };

                        var copyMenuItem = new ToolStripMenuItem("Copy Message");
                        copyMenuItem.BackColor = Color.FromArgb(14, 22, 33);
                        copyMenuItem.ForeColor = Color.Silver;
                        copyMenuItem.Click += (sender, e) =>
                        {
                            Clipboard.SetText(message.Text);
                        };

                        contextMenu.Items.Add(deleteMenuItem);
                        contextMenu.Items.Add(copyMenuItem);
                        messageControl.ContextMenuStrip = contextMenu;

                        // Add the pictureBox and messageControl to the flowLayoutPanelMessages
                        flowLayoutPanelMessages.Controls.Add(pictureBox);
                        flowLayoutPanelMessages.Controls.Add(messageControl);
                    }

                    flowLayoutPanelMessages.VerticalScroll.Value = flowLayoutPanelMessages.VerticalScroll.Maximum;
                }
                else
                {
                    panel11.Hide();
                    panel4.Hide();
                    SetPlaceholderText(textBox1, "Type Text...");

                    var messageControl = new RoundControl();
                    messageControl.BackgroundColor = Color.Silver;
                    messageControl.BorderColor = Color.FromArgb(43, 82, 120);
                    messageControl.Size = new Size(200, 80); // Adjust the width and height as needed
                    messageControl.Location = new Point(10, 10);
                    messageControl.AutoSize = true;
                    messageControl.Margin = new Padding(450, 300, 0, 0);
                    messageControl.Padding = new Padding(15);
                    messageControl.AutoSize = true;

                    var textLabel = new Label();
                    textLabel.Text = "Select Chat";
                    textLabel.AutoSize = true;
                    textLabel.ForeColor = Color.FromArgb(43, 82, 120);
                    textLabel.BackColor = Color.Silver;
                    textLabel.TextAlign = ContentAlignment.MiddleLeft;
                    textLabel.MaximumSize = new Size(messageControl.Width - 20, 0); // Maximum width to prevent overflow
                    textLabel.Location = new Point(16, 15);
                    textLabel.AutoSize = true;
                    messageControl.Controls.Add(textLabel);

                    if (this.WindowState == FormWindowState.Maximized)
                        messageControl.Margin = new Padding(700, 500, 0, 0);

                    flowLayoutPanelMessages.Controls.Add(messageControl);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading messages: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetPlaceholderText(TextBox textBox, string placeholderText)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = placeholderText;
                textBox.ForeColor = Color.Gray; // Set the placeholder text color
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            flowLayoutPanelMessages.Focus();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            flowLayoutPanelMessages.Focus();
        }

        private void MinimizerButton_MouseEnter(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                button.BackColor = Color.FromArgb(13, 26, 30);
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                button.BackColor = Color.Transparent; // or set to the original color if different
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            flowLayoutPanelMessages.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                var messageControl = new RoundControl
                {
                    AutoSize = true,
                    MaximumSize = new Size(500, 1000), // Set max width to 80 and allow height to grow
                    BackgroundColor = Color.FromArgb(43, 82, 120),
                    BorderColor = Color.FromArgb(43, 82, 120),
                    BorderWidth = 2,
                    Radius = 10,
                    Padding = new Padding(15),
                    Margin = new Padding(40, 0, 550, 20),
                };

                // Create and configure Label for username
                var textLabel = new Label
                {
                    Text = $"Axliddin \n{textBox1.Text} \n\n{DateTime.Now.Hour}:{DateTime.Now.Minute}",
                    AutoSize = true,
                    Name = textBox1.Text,
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(43, 82, 120),
                    TextAlign = ContentAlignment.MiddleLeft,
                    MaximumSize = new Size(400, 800), // Set max width to 70 to fit within messageControl
                    Location = new Point(15, 15)
                };

                // Add controls to message control
                messageControl.Controls.Add(textLabel);

                var pictureBox = new AxliddinCircularPictureBox
                {
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Image = axliddinCircularPictureBox1.Image,
                    Size = new Size(50, 50), // Adjust size as needed
                    Location = new Point(10, 10), // Adjust position as needed
                    Margin = new Padding(10, 20, 550, 0),
                };

                // Create and add ContextMenuStrip
                var contextMenu = new ContextMenuStrip();
                var deleteMenuItem = new ToolStripMenuItem("Delete");
                deleteMenuItem.BackColor = Color.FromArgb(14, 22, 33);
                deleteMenuItem.ForeColor = Color.Silver;
                deleteMenuItem.Click += (sender, e) =>
                {
                    if (messageControl is UserControl)
                    {
                        DeleteControl(messageControl as UserControl);
                    }
                    if (pictureBox is PictureBox)
                    {
                        DeletePictureBox(pictureBox as PictureBox);
                    }
                };

                var copyMenuItem = new ToolStripMenuItem("Copy Message");
                copyMenuItem.BackColor = Color.FromArgb(14, 22, 33);
                copyMenuItem.ForeColor = Color.Silver;
                copyMenuItem.Click += (sender, e) =>
                {
                    Clipboard.SetText(textLabel.Name);
                };

                contextMenu.Items.Add(deleteMenuItem);
                contextMenu.Items.Add(copyMenuItem);
                messageControl.ContextMenuStrip = contextMenu;

                flowLayoutPanelMessages.Controls.Add(pictureBox);
                flowLayoutPanelMessages.Controls.Add(messageControl);
                flowLayoutPanelMessages.VerticalScroll.Value = flowLayoutPanelMessages.VerticalScroll.Maximum;
                textBox1.Select();
                textBox1.Text = "";
            }
        }

        private void flowLayoutPanelMessages_Paint(object sender, PaintEventArgs e)
        {
            flowLayoutPanelMessages.Focus();
        }

        private void CloseButton_MouseEnter(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                button.BackColor = Color.FromArgb(13, 26, 30);
            }
        }

        private void panel1_Clicked(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal; // Restore window size
            }
            else
            {
                this.WindowState = FormWindowState.Maximized; // Maximize window
            }
            flowLayoutPanelMessages.Focus();
            LoadMessages(messages);
        }

        private void axliddinCircularPictureBox1_Click(object sender, EventArgs e)
        {
            var form2 = new Form2();
            form2.ShowDialog();
            form2.Dock = DockStyle.Fill;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button3_Click(this, new EventArgs());
            }
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Type Text...")
                textBox1.Text = string.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = "c:\\";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;

                    // Check if the file is an image
                    if (IsImageFile(filePath))
                    {
                        var pictureBox = new AxliddinCircularPictureBox
                        {
                            SizeMode = PictureBoxSizeMode.StretchImage,
                            Image = axliddinCircularPictureBox1.Image,
                            Size = new Size(50, 50), // Adjust size as needed
                            Margin = new Padding(10, 20, 650, 0),
                        };

                        // Create PictureBox for the image
                        PictureBox pictureBox1 = new PictureBox
                        {
                            Image = Image.FromFile(filePath),
                            BackColor = Color.FromArgb(43, 82, 120),
                            MaximumSize = new Size(400, 800),
                            Size = new Size(Image.FromFile(filePath).Size.Width, Image.FromFile(filePath).Size.Height),
                            SizeMode = PictureBoxSizeMode.Zoom, // Adjust this as necessary
                            Location = new Point(15, 15)
                        };

                        var messageControl = new RoundControl
                        {
                            AutoSize = true,
                            MaximumSize = new Size(500, 1000), // Set max width to 80 and allow height to grow
                            BackgroundColor = Color.FromArgb(43, 82, 120),
                            BorderColor = Color.FromArgb(43, 82, 120),
                            BorderWidth = 2,
                            Radius = 10,
                            Padding = new Padding(15),
                            Margin = new Padding(40, 0, 550, 20),
                        };

                        messageControl.Controls.Add(pictureBox1);


                        flowLayoutPanelMessages.Controls.Add(pictureBox);
                        flowLayoutPanelMessages.Controls.Add(messageControl);
                    }
                    else
                    {
                        var messageControl = new RoundControl
                        {
                            AutoSize = true,
                            MaximumSize = new Size(500, 1000), // Set max width to 80 and allow height to grow
                            BackgroundColor = Color.FromArgb(43, 82, 120),
                            BorderColor = Color.FromArgb(43, 82, 120),
                            BorderWidth = 2,
                            Radius = 10,
                            Padding = new Padding(15),
                            Margin = new Padding(40, 0, 550, 20),
                        };

                        // Create and configure Label for username
                        var textLabel = new Label
                        {
                            Text = $"Axliddin",
                            AutoSize = true,
                            Name = textBox1.Text,
                            ForeColor = Color.White,
                            BackColor = Color.FromArgb(43, 82, 120),
                            TextAlign = ContentAlignment.MiddleLeft,
                            MaximumSize = new Size(400, 800), // Set max width to 70 to fit within messageControl
                            Location = new Point(15, 15)
                        };

                        var textLabel1 = new Label
                        {
                            Text = $"{Path.GetFileName(filePath)}",
                            AutoSize = true,
                            Name = textBox1.Text,
                            ForeColor = Color.White,
                            BackColor = Color.FromArgb(43, 82, 120),
                            TextAlign = ContentAlignment.MiddleLeft,
                            Location = new Point(70, 60)
                        };

                        var pictureBox2 = new PictureBox
                        {
                            SizeMode = PictureBoxSizeMode.StretchImage,
                            Image = Image.FromFile(@"C:\Users\User\Downloads\file.png"),
                            Size = new Size(60, 60), // Adjust size as needed
                            Location = new Point(15, 40), // Adjust position as needed
                            BackColor = Color.FromArgb(43, 82, 120)
                        };

                        var textLabel2 = new Label
                        {
                            Text = $"{DateTime.Now.Hour} : {DateTime.Now.Minute}",
                            AutoSize = true,
                            Name = textBox1.Text,
                            ForeColor = Color.White,
                            BackColor = Color.FromArgb(43, 82, 120),
                            TextAlign = ContentAlignment.MiddleLeft,
                            Location = new Point(15, 110)
                        };

                        // Add controls to message control
                        messageControl.Controls.Add(textLabel);
                        messageControl.Controls.Add(pictureBox2);
                        messageControl.Controls.Add(textLabel1);
                        messageControl.Controls.Add(textLabel2);

                        var pictureBox = new AxliddinCircularPictureBox
                        {
                            SizeMode = PictureBoxSizeMode.StretchImage,
                            Image = axliddinCircularPictureBox1.Image,
                            Size = new Size(50, 50), // Adjust size as needed
                            Location = new Point(10, 10), // Adjust position as needed
                            Margin = new Padding(10, 20, 550, 0),
                        };

                        // Create and add ContextMenuStrip
                        var contextMenu = new ContextMenuStrip();
                        var deleteMenuItem = new ToolStripMenuItem("Delete");
                        deleteMenuItem.BackColor = Color.FromArgb(14, 22, 33);
                        deleteMenuItem.ForeColor = Color.Silver;
                        deleteMenuItem.Click += (sender, e) =>
                        {
                            if (messageControl is UserControl)
                            {
                                DeleteControl(messageControl as UserControl);
                            }
                            if (pictureBox is PictureBox)
                            {
                                DeletePictureBox(pictureBox as PictureBox);
                            }
                        };

                        var copyMenuItem = new ToolStripMenuItem("Copy Message");
                        copyMenuItem.BackColor = Color.FromArgb(14, 22, 33);
                        copyMenuItem.ForeColor = Color.Silver;
                        copyMenuItem.Click += (sender, e) =>
                        {
                            Clipboard.SetText(textLabel.Name);
                        };

                        contextMenu.Items.Add(deleteMenuItem);
                        contextMenu.Items.Add(copyMenuItem);
                        messageControl.ContextMenuStrip = contextMenu;

                        flowLayoutPanelMessages.Controls.Add(pictureBox);
                        flowLayoutPanelMessages.Controls.Add(messageControl);
                        flowLayoutPanel1.VerticalScroll.Value = flowLayoutPanel1.VerticalScroll.Maximum;
                        flowLayoutPanel1.PerformLayout();
                    }
                }
            }
        }

        private bool IsImageFile(string filePath)
        {
            try
            {
                using (Image img = Image.FromFile(filePath))
                {
                }
                return true;
            }
            catch (OutOfMemoryException)
            {
                // The file is not an image.
                return false;
            }
            catch (FileNotFoundException)
            {
                // The file does not exist.
                return false;
            }
        }

        private void verticalScrollBar_Scroll(object sender, ScrollEventArgs e)
        {
            flowLayoutPanelSearch.VerticalScroll.Value = verticalScrollBar.Value;
        }

        private void axliddinCircularPictureBox1_Click_1(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }
    }
}