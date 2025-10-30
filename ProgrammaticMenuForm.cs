using System;
using System.Drawing;
using System.Windows.Forms;

namespace MenuLabProject
{
    // Example of creating menus programmatically using MenuStrip (modern approach)
    public partial class ProgrammaticMenuForm : Form
    {
        private MenuStrip mainMenuStrip;
        private ContextMenuStrip popUpMenu;
        private ToolStripMenuItem currentCheck;
        private ToolStripMenuItem checkBold;
        private ToolStripMenuItem checkItalic;
        private ToolStripMenuItem checkUnderline;

        public ProgrammaticMenuForm()
        {
            InitializeComponent();
            CreateProgrammaticMenus();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(600, 400);
            this.Name = "ProgrammaticMenuForm";
            this.Text = "Programmatic Menu Creation Example";
            this.BackColor = Color.Indigo;
            
            this.ResumeLayout(false);
        }

        private void CreateProgrammaticMenus()
        {
            // Create main menu programmatically using MenuStrip
            mainMenuStrip = new MenuStrip();
            
            // Create File menu
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("&File");
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("&New", null, FileNew_Clicked, Keys.Control | Keys.N));
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("&Open", null, FileOpen_Clicked, Keys.Control | Keys.O));
            fileMenu.DropDownItems.Add(new ToolStripSeparator()); // Separator
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("E&xit", null, FileExit_Clicked, Keys.Control | Keys.X));
            
            // Create About menu
            ToolStripMenuItem aboutMenu = new ToolStripMenuItem("&About");
            aboutMenu.DropDownItems.Add(new ToolStripMenuItem("&About", null, About_Clicked, Keys.F1));
            
            // Add menus to MenuStrip
            mainMenuStrip.Items.Add(fileMenu);
            mainMenuStrip.Items.Add(aboutMenu);
            
            // Assign main menu to form
            this.MainMenuStrip = mainMenuStrip;
            this.Controls.Add(mainMenuStrip);
            
            // Create context menu programmatically
            popUpMenu = new ContextMenuStrip();
            popUpMenu.Items.Add("Bold", null, Popup_Clicked);
            popUpMenu.Items.Add("Italic", null, Popup_Clicked);
            popUpMenu.Items.Add("Underline", null, Popup_Clicked);
            
            // Assign context menu to form
            this.ContextMenuStrip = popUpMenu;
            
            // Set up checkable menu items
            checkBold = (ToolStripMenuItem)this.ContextMenuStrip.Items[0];
            checkItalic = (ToolStripMenuItem)this.ContextMenuStrip.Items[1];
            checkUnderline = (ToolStripMenuItem)this.ContextMenuStrip.Items[2];
            
            currentCheck = checkBold;
            currentCheck.Checked = true;
        }

        // Event handlers for main menu
        private void FileNew_Clicked(object sender, EventArgs e)
        {
            MessageBox.Show("New", "MENU_CREATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FileOpen_Clicked(object sender, EventArgs e)
        {
            MessageBox.Show("Open", "MENU_CREATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FileExit_Clicked(object sender, EventArgs e)
        {
            this.Close();
        }

        private void About_Clicked(object sender, EventArgs e)
        {
            MessageBox.Show("Programmatic Menu Example\nLab 7 Demonstration", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Event handler for context menu
        private void Popup_Clicked(object sender, EventArgs e)
        {
            currentCheck.Checked = false;
            ToolStripMenuItem miClicked = (ToolStripMenuItem)sender;
            string item = miClicked.Text;
            
            if (item == "Bold")
            {
                currentCheck = checkBold;
                MessageBox.Show("Bold", "Context Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (item == "Italic")
            {
                currentCheck = checkItalic;
                MessageBox.Show("Italic", "Context Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (item == "Underline")
            {
                currentCheck = checkUnderline;
                MessageBox.Show("Underline", "Context Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            currentCheck.Checked = true;
            Invalidate();
        }
    }
}