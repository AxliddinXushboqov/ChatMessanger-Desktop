using System.Runtime.InteropServices;

namespace ChatMessanger
{
    public partial class Form2 : Form
    {
        private Form3 overlay;
        private Point lastPoint;
        private bool isDragging;

        public Form2()
        {
            InitializeComponent();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyDropShadow();
        }

        private void ApplyDropShadow()
        {
            const int CS_DROPSHADOW = 0x00020000;
            const int GCL_STYLE = -26;

            int classStyle = GetClassLong(this.Handle, GCL_STYLE);
            SetClassLong(this.Handle, GCL_STYLE, classStyle | CS_DROPSHADOW);
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetClassLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SetClassLong(IntPtr hWnd, int nIndex, int dwNewLong);

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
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

        // Assuming you have already defined axliddinCircularPictureBox1 and axliddinCircularPictureBox2 somewhere in your Form
        private void axliddinCircularPictureBox2_Click(object sender, EventArgs e)
        {
            // Create an OpenFileDialog to select the image
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select an Image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"; // You can add more formats if needed

                // Show the dialog and check if the user selected a file
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Get the selected file's path
                    string selectedFilePath = openFileDialog.FileName;

                    // Load the image and set it to axliddinCircularPictureBox1
                    try
                    {
                        Image selectedImage = Image.FromFile(selectedFilePath);
                        axliddinCircularPictureBox1.Image = selectedImage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading image: " + ex.Message);
                    }
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            var form3 = new Form3();
            form3.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel1.Focus();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}