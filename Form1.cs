// Name: Luciano Lucatorto
// Activity: Using Visual Studio and GitHub
// Date: 5/23/2026
// Course: CSC 130
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Activity1
{
    public partial class Form1 : Form
    {
        private Label label1;
        private Button button1;
        private Button quitButton;

        public Form1()
        {
            InitializeComponent();

            // Text that shows on the top left of the GUI
            this.Text = "Activity 1 GUI";
            this.Size = new Size(300, 200);
            this.StartPosition = FormStartPosition.CenterScreen;

            // The text that will be shown in the center of the screen
            label1 = new Label();
            label1.Text = "Hello World";
            label1.AutoSize = true;

            // A button labeled "Click Me"
            button1 = new Button();
            button1.Text = "Click Me";
            button1.Size = new Size(100, 30);
            button1.Click += Button1_Click;

            // A button that allows the user to quit the GUI
            quitButton = new Button();
            quitButton.Text = "Quit";
            quitButton.Size = new Size(100, 30);
            quitButton.Visible = false;
            quitButton.Click += (s, e) => Application.Exit();

            // Controls for the label, buttons, and quit buttons
            this.Controls.Add(label1);
            this.Controls.Add(button1);
            this.Controls.Add(quitButton);

            // centers everything on the screen once the form has loaded
            this.Load += (s, e) => CenterControls();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Button clicked!";

            button1.Visible = false;
            quitButton.Visible = true;

            CenterControls();
        }

        private void CenterControls()
        {
            // centers the labels
            label1.Location = new Point(
                (this.ClientSize.Width - label1.PreferredWidth) / 2,
                40
            );

            // centers whichever button is currently visible on the GUI
            Button activeButton = button1.Visible ? button1 : quitButton;

            activeButton.Location = new Point(
                (this.ClientSize.Width - activeButton.Width) / 2,
                80
            );
        }
    }
}