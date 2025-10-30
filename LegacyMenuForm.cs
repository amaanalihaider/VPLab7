using System;
using System.Drawing;
using System.Windows.Forms;

namespace MenuLabProject
{
    // This demonstrates the legacy MainMenu approach from the lab examples
    // Note: This is for educational purposes - modern applications should use MenuStrip
    public partial class LegacyMenuForm : Form
    {
        private Label displayLabel;

        public LegacyMenuForm()
        {
            InitializeComponent();
            CreateLegacyMenuExample();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(600, 400);
            this.Name = "LegacyMenuForm";
            this.Text = "Legacy Menu Example (Educational)";
            this.BackColor = Color.Indigo;
            
            // Display Label
            displayLabel = new Label();
            displayLabel.Text = "This demonstrates legacy menu concepts from the lab";
            displayLabel.Font = new Font("Times New Roman", 12F, FontStyle.Regular);
            displayLabel.ForeColor = Color.White;
            displayLabel.Location = new Point(50, 100);
            displayLabel.Size = new Size(500, 100);
            displayLabel.AutoSize = false;
            displayLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(displayLabel);
            
            this.ResumeLayout(false);
        }

        private void CreateLegacyMenuExample()
        {
            // This shows the conceptual approach from the lab
            // In modern .NET, we use MenuStrip instead of MainMenu
            
            // Create MenuStrip (modern equivalent of MainMenu)
            MenuStrip menuStrip = new MenuStrip();
            
            // File Menu equivalent to: MenuItem File = mainMenu.MenuItems.Add("&File");
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("&File");
            
            // Add menu items equivalent to: File.MenuItems.Add(new MenuItem("&New"));
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("&New", null, (s, e) => 
                MessageBox.Show("New", "MENU_CREATION", MessageBoxButtons.OK, MessageBoxIcon.Information)));
            
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("&Open", null, (s, e) => 
                MessageBox.Show("Open", "MENU_CREATION", MessageBoxButtons.OK, MessageBoxIcon.Information)));
            
            fileMenu.DropDownItems.Add(new ToolStripSeparator()); // Equivalent to new MenuItem("-")
            
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("E&xit", null, (s, e) => this.Close()));
            
            // About Menu
            ToolStripMenuItem aboutMenu = new ToolStripMenuItem("&About");
            aboutMenu.DropDownItems.Add(new ToolStripMenuItem("&About", null, (s, e) => 
                MessageBox.Show("Legacy Menu Demonstration\nLab 7 Educational Example", "About", MessageBoxButtons.OK, MessageBoxIcon.Information)));
            
            // Add to MenuStrip
            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(aboutMenu);
            
            // Equivalent to: this.Menu = mainMenu;
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
            
            // Context Menu equivalent to the lab's ContextMenu approach
            ContextMenuStrip contextMenu = new ContextMenuStrip();
            
            ToolStripMenuItem boldItem = new ToolStripMenuItem("Bold");
            ToolStripMenuItem italicItem = new ToolStripMenuItem("Italic");
            ToolStripMenuItem underlineItem = new ToolStripMenuItem("Underline");
            
            // Set initial state
            boldItem.Checked = true;
            
            // Add event handlers
            boldItem.Click += (s, e) => ToggleStyle(boldItem, italicItem, underlineItem, "Bold");
            italicItem.Click += (s, e) => ToggleStyle(italicItem, boldItem, underlineItem, "Italic");
            underlineItem.Click += (s, e) => ToggleStyle(underlineItem, boldItem, italicItem, "Underline");
            
            contextMenu.Items.AddRange(new ToolStripItem[] { boldItem, italicItem, underlineItem });
            
            // Equivalent to: this.ContextMenu = popUpMenu;
            this.ContextMenuStrip = contextMenu;
        }

        private void ToggleStyle(ToolStripMenuItem selected, ToolStripMenuItem other1, ToolStripMenuItem other2, string styleName)
        {
            // Clear all checks (equivalent to currentCheck.Checked = false)
            selected.Checked = false;
            other1.Checked = false;
            other2.Checked = false;
            
            // Set the selected one (equivalent to currentCheck = checkBold; currentCheck.Checked = true)
            selected.Checked = true;
            
            MessageBox.Show(styleName, "Context Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            // Update display
            displayLabel.Text = $"Selected style: {styleName}\n\nThis demonstrates the legacy menu concepts\nfrom Lab 7 using modern MenuStrip equivalents.";
        }
    }
}