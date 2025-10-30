using System;
using System.Drawing;
using System.Windows.Forms;

namespace MenuLabProject
{
    public partial class MainForm : Form
    {
        private MenuStrip menuStrip;
        private ContextMenuStrip contextMenuStrip;
        private Label displayLabel;
        
        // Menu items for color
        private ToolStripMenuItem blackMenuItem;
        private ToolStripMenuItem blueMenuItem;
        private ToolStripMenuItem redMenuItem;
        private ToolStripMenuItem greenMenuItem;
        
        // Menu items for font
        private ToolStripMenuItem timesMenuItem;
        private ToolStripMenuItem courierMenuItem;
        private ToolStripMenuItem comicMenuItem;
        
        // Menu items for style
        private ToolStripMenuItem boldMenuItem;
        private ToolStripMenuItem italicMenuItem;

        public MainForm()
        {
            InitializeComponent();
            CreateMenus();
            CreateContextMenu();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // MainForm
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 600);
            this.Name = "MainForm";
            this.Text = "Lab 7 - Menu Demonstration";
            this.BackColor = Color.LightGray;
            
            // Display Label
            displayLabel = new Label();
            displayLabel.Text = "Sample Text for Font and Color Changes";
            displayLabel.Font = new Font("Times New Roman", 14F, FontStyle.Regular);
            displayLabel.ForeColor = Color.Black;
            displayLabel.Location = new Point(50, 100);
            displayLabel.Size = new Size(400, 50);
            displayLabel.AutoSize = true;
            this.Controls.Add(displayLabel);
            
            this.ResumeLayout(false);
        }

        private void CreateMenus()
        {
            // Create MenuStrip
            menuStrip = new MenuStrip();
            
            // File Menu
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("&File");
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("&New", null, FileNew_Click, Keys.Control | Keys.N));
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("&Open", null, FileOpen_Click, Keys.Control | Keys.O));
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("E&xit", null, FileExit_Click, Keys.Control | Keys.X));
            
            // Format Menu
            ToolStripMenuItem formatMenu = new ToolStripMenuItem("&Format");
            
            // Color submenu
            ToolStripMenuItem colorMenu = new ToolStripMenuItem("&Color");
            blackMenuItem = new ToolStripMenuItem("&Black", null, BlackMenuItem_Click);
            blackMenuItem.Checked = true;
            blueMenuItem = new ToolStripMenuItem("B&lue", null, BlueMenuItem_Click);
            redMenuItem = new ToolStripMenuItem("&Red", null, RedMenuItem_Click);
            greenMenuItem = new ToolStripMenuItem("&Green", null, GreenMenuItem_Click);
            
            colorMenu.DropDownItems.AddRange(new ToolStripItem[] { blackMenuItem, blueMenuItem, redMenuItem, greenMenuItem });
            
            // Font submenu
            ToolStripMenuItem fontMenu = new ToolStripMenuItem("&Font");
            timesMenuItem = new ToolStripMenuItem("&Times New Roman", null, TimesMenuItem_Click);
            timesMenuItem.Checked = true;
            courierMenuItem = new ToolStripMenuItem("&Courier New", null, CourierMenuItem_Click);
            comicMenuItem = new ToolStripMenuItem("Comic &Sans MS", null, ComicMenuItem_Click);
            
            fontMenu.DropDownItems.AddRange(new ToolStripItem[] { timesMenuItem, courierMenuItem, comicMenuItem });
            
            // Style submenu
            ToolStripMenuItem styleMenu = new ToolStripMenuItem("&Style");
            boldMenuItem = new ToolStripMenuItem("&Bold", null, BoldMenuItem_Click);
            italicMenuItem = new ToolStripMenuItem("&Italic", null, ItalicMenuItem_Click);
            
            styleMenu.DropDownItems.AddRange(new ToolStripItem[] { boldMenuItem, italicMenuItem });
            
            formatMenu.DropDownItems.AddRange(new ToolStripItem[] { colorMenu, fontMenu, styleMenu });
            
            // About Menu
            ToolStripMenuItem aboutMenu = new ToolStripMenuItem("&About");
            aboutMenu.DropDownItems.Add(new ToolStripMenuItem("&About", null, About_Click, Keys.F1));
            
            // Add menus to MenuStrip
            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, formatMenu, aboutMenu });
            
            // Add MenuStrip to form
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        private void CreateContextMenu()
        {
            contextMenuStrip = new ContextMenuStrip();
            contextMenuStrip.Items.Add("Bold", null, ContextBold_Click);
            contextMenuStrip.Items.Add("Italic", null, ContextItalic_Click);
            contextMenuStrip.Items.Add("Underline", null, ContextUnderline_Click);
            contextMenuStrip.Items.Add(new ToolStripSeparator());
            contextMenuStrip.Items.Add("Reset Font", null, ContextReset_Click);
            
            this.ContextMenuStrip = contextMenuStrip;
        }

        // Color menu event handlers
        private void ClearColor()
        {
            blackMenuItem.Checked = false;
            blueMenuItem.Checked = false;
            redMenuItem.Checked = false;
            greenMenuItem.Checked = false;
        }

        private void BlackMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            displayLabel.ForeColor = Color.Black;
            blackMenuItem.Checked = true;
        }

        private void BlueMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            displayLabel.ForeColor = Color.Blue;
            blueMenuItem.Checked = true;
        }

        private void RedMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            displayLabel.ForeColor = Color.Red;
            redMenuItem.Checked = true;
        }

        private void GreenMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            displayLabel.ForeColor = Color.Green;
            greenMenuItem.Checked = true;
        }

        // Font menu event handlers
        private void ClearFont()
        {
            timesMenuItem.Checked = false;
            courierMenuItem.Checked = false;
            comicMenuItem.Checked = false;
        }

        private void TimesMenuItem_Click(object sender, EventArgs e)
        {
            ClearFont();
            displayLabel.Font = new Font("Times New Roman", displayLabel.Font.Size, displayLabel.Font.Style);
            timesMenuItem.Checked = true;
        }

        private void CourierMenuItem_Click(object sender, EventArgs e)
        {
            ClearFont();
            displayLabel.Font = new Font("Courier New", displayLabel.Font.Size, displayLabel.Font.Style);
            courierMenuItem.Checked = true;
        }

        private void ComicMenuItem_Click(object sender, EventArgs e)
        {
            ClearFont();
            displayLabel.Font = new Font("Comic Sans MS", displayLabel.Font.Size, displayLabel.Font.Style);
            comicMenuItem.Checked = true;
        }

        // Style menu event handlers
        private void BoldMenuItem_Click(object sender, EventArgs e)
        {
            boldMenuItem.Checked = !boldMenuItem.Checked;
            displayLabel.Font = new Font(displayLabel.Font, displayLabel.Font.Style ^ FontStyle.Bold);
        }

        private void ItalicMenuItem_Click(object sender, EventArgs e)
        {
            italicMenuItem.Checked = !italicMenuItem.Checked;
            displayLabel.Font = new Font(displayLabel.Font, displayLabel.Font.Style ^ FontStyle.Italic);
        }

        // File menu event handlers
        private void FileNew_Click(object sender, EventArgs e)
        {
            MessageBox.Show("New file created!", "Menu Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FileOpen_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Open file dialog would appear here!", "Menu Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // About menu event handler
        private void About_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Lab 7 - Menu Demonstration\nCreated for Windows Forms Menu Lab", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Context menu event handlers
        private void ContextBold_Click(object sender, EventArgs e)
        {
            displayLabel.Font = new Font(displayLabel.Font, displayLabel.Font.Style ^ FontStyle.Bold);
            MessageBox.Show("Bold style toggled!", "Context Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ContextItalic_Click(object sender, EventArgs e)
        {
            displayLabel.Font = new Font(displayLabel.Font, displayLabel.Font.Style ^ FontStyle.Italic);
            MessageBox.Show("Italic style toggled!", "Context Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ContextUnderline_Click(object sender, EventArgs e)
        {
            displayLabel.Font = new Font(displayLabel.Font, displayLabel.Font.Style ^ FontStyle.Underline);
            MessageBox.Show("Underline style toggled!", "Context Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ContextReset_Click(object sender, EventArgs e)
        {
            displayLabel.Font = new Font("Times New Roman", 14F, FontStyle.Regular);
            displayLabel.ForeColor = Color.Black;
            
            // Reset menu checkmarks
            ClearColor();
            blackMenuItem.Checked = true;
            ClearFont();
            timesMenuItem.Checked = true;
            boldMenuItem.Checked = false;
            italicMenuItem.Checked = false;
            
            MessageBox.Show("Font and color reset to defaults!", "Context Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}