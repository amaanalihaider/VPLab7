using System;
using System.Drawing;
using System.Windows.Forms;

namespace MenuLabProject
{
    public partial class LauncherForm : Form
    {
        public LauncherForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // LauncherForm
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(500, 320);
            this.Name = "LauncherForm";
            this.Text = "Lab 7 Menu Demonstrations";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            
            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Lab 7 - Menu Demonstrations";
            titleLabel.Font = new Font("Arial", 16F, FontStyle.Bold);
            titleLabel.Location = new Point(100, 30);
            titleLabel.Size = new Size(300, 30);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(titleLabel);
            
            // Description Label
            Label descLabel = new Label();
            descLabel.Text = "Choose a demonstration to run:";
            descLabel.Font = new Font("Arial", 10F);
            descLabel.Location = new Point(150, 80);
            descLabel.Size = new Size(200, 20);
            descLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(descLabel);
            
            // Modern Menu Button
            Button modernMenuButton = new Button();
            modernMenuButton.Text = "Modern Menu (MenuStrip)";
            modernMenuButton.Location = new Point(150, 120);
            modernMenuButton.Size = new Size(200, 40);
            modernMenuButton.Click += ModernMenuButton_Click;
            this.Controls.Add(modernMenuButton);
            
            // Programmatic Menu Button
            Button programmaticMenuButton = new Button();
            programmaticMenuButton.Text = "Programmatic Menu";
            programmaticMenuButton.Location = new Point(150, 170);
            programmaticMenuButton.Size = new Size(200, 30);
            programmaticMenuButton.Click += ProgrammaticMenuButton_Click;
            this.Controls.Add(programmaticMenuButton);
            
            // Legacy Menu Button
            Button legacyMenuButton = new Button();
            legacyMenuButton.Text = "Legacy Menu Concepts";
            legacyMenuButton.Location = new Point(150, 210);
            legacyMenuButton.Size = new Size(200, 30);
            legacyMenuButton.Click += LegacyMenuButton_Click;
            this.Controls.Add(legacyMenuButton);
            
            // Exit Button
            Button exitButton = new Button();
            exitButton.Text = "Exit";
            exitButton.Location = new Point(200, 250);
            exitButton.Size = new Size(100, 30);
            exitButton.Click += ExitButton_Click;
            this.Controls.Add(exitButton);
            
            this.ResumeLayout(false);
        }

        private void ModernMenuButton_Click(object sender, EventArgs e)
        {
            MainForm modernForm = new MainForm();
            modernForm.Show();
        }

        private void ProgrammaticMenuButton_Click(object sender, EventArgs e)
        {
            ProgrammaticMenuForm programmaticForm = new ProgrammaticMenuForm();
            programmaticForm.Show();
        }

        private void LegacyMenuButton_Click(object sender, EventArgs e)
        {
            LegacyMenuForm legacyForm = new LegacyMenuForm();
            legacyForm.Show();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}