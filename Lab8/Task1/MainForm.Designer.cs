namespace PlatonicSolids
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem projectionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem perspectiveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem axonometricToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modelsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tetrahedronToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hexahedronToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem octahedronToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem icosahedronToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dodecahedronToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.projectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.perspectiveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.axonometricToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tetrahedronToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hexahedronToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.octahedronToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.icosahedronToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dodecahedronToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hexahedronToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tetrahedronToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.icosahedronToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.octahedronToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.dodecahedronToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.modelsToolStripMenuItem,
            this.addToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1067, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(135, 22);
            this.openToolStripMenuItem.Text = "Open OBJ...";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(135, 22);
            this.saveToolStripMenuItem.Text = "Save OBJ...";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(135, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.projectionToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "View";
            // 
            // projectionToolStripMenuItem
            // 
            this.projectionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.perspectiveToolStripMenuItem,
            this.axonometricToolStripMenuItem});
            this.projectionToolStripMenuItem.Name = "projectionToolStripMenuItem";
            this.projectionToolStripMenuItem.Size = new System.Drawing.Size(128, 22);
            this.projectionToolStripMenuItem.Text = "Projection";
            // 
            // perspectiveToolStripMenuItem
            // 
            this.perspectiveToolStripMenuItem.Name = "perspectiveToolStripMenuItem";
            this.perspectiveToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.perspectiveToolStripMenuItem.Text = "Perspective";
            this.perspectiveToolStripMenuItem.Click += new System.EventHandler(this.perspectiveToolStripMenuItem_Click);
            // 
            // axonometricToolStripMenuItem
            // 
            this.axonometricToolStripMenuItem.Name = "axonometricToolStripMenuItem";
            this.axonometricToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.axonometricToolStripMenuItem.Text = "Axonometric";
            this.axonometricToolStripMenuItem.Click += new System.EventHandler(this.axonometricToolStripMenuItem_Click);
            // 
            // modelsToolStripMenuItem
            // 
            this.modelsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hexahedronToolStripMenuItem,
            this.tetrahedronToolStripMenuItem,
            this.icosahedronToolStripMenuItem,
            this.octahedronToolStripMenuItem,
            this.dodecahedronToolStripMenuItem});
            this.modelsToolStripMenuItem.Name = "modelsToolStripMenuItem";
            this.modelsToolStripMenuItem.Size = new System.Drawing.Size(58, 20);
            this.modelsToolStripMenuItem.Text = "Models";
            // 
            // tetrahedronToolStripMenuItem
            // 
            this.tetrahedronToolStripMenuItem.Name = "tetrahedronToolStripMenuItem";
            this.tetrahedronToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.tetrahedronToolStripMenuItem.Text = "Tetrahedron";
            this.tetrahedronToolStripMenuItem.Click += new System.EventHandler(this.tetrahedronToolStripMenuItem_Click);
            // 
            // hexahedronToolStripMenuItem
            // 
            this.hexahedronToolStripMenuItem.Name = "hexahedronToolStripMenuItem";
            this.hexahedronToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.hexahedronToolStripMenuItem.Text = "Hexahedron";
            this.hexahedronToolStripMenuItem.Click += new System.EventHandler(this.hexahedronToolStripMenuItem_Click);
            // 
            // octahedronToolStripMenuItem
            // 
            this.octahedronToolStripMenuItem.Name = "octahedronToolStripMenuItem";
            this.octahedronToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.octahedronToolStripMenuItem.Text = "Octahedron";
            this.octahedronToolStripMenuItem.Click += new System.EventHandler(this.octahedronToolStripMenuItem_Click);
            // 
            // icosahedronToolStripMenuItem
            // 
            this.icosahedronToolStripMenuItem.Name = "icosahedronToolStripMenuItem";
            this.icosahedronToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.icosahedronToolStripMenuItem.Text = "Icosahedron";
            this.icosahedronToolStripMenuItem.Click += new System.EventHandler(this.icosahedronToolStripMenuItem_Click);
            // 
            // dodecahedronToolStripMenuItem
            // 
            this.dodecahedronToolStripMenuItem.Name = "dodecahedronToolStripMenuItem";
            this.dodecahedronToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.dodecahedronToolStripMenuItem.Text = "Dodecahedron";
            this.dodecahedronToolStripMenuItem.Click += new System.EventHandler(this.dodecahedronToolStripMenuItem_Click);
            // 
            // addToolStripMenuItem
            // 
            this.addToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hexahedronToolStripMenuItem1,
            this.tetrahedronToolStripMenuItem1,
            this.icosahedronToolStripMenuItem1,
            this.octahedronToolStripMenuItem1,
            this.dodecahedronToolStripMenuItem1});
            this.addToolStripMenuItem.Name = "addToolStripMenuItem";
            this.addToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.addToolStripMenuItem.Text = "Add";
            // 
            // hexahedronToolStripMenuItem1
            // 
            this.hexahedronToolStripMenuItem1.Name = "hexahedronToolStripMenuItem1";
            this.hexahedronToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.hexahedronToolStripMenuItem1.Text = "Hexahedron";
            this.hexahedronToolStripMenuItem1.Click += new System.EventHandler(this.hexahedronToolStripMenuItem1_Click);
            // 
            // tetrahedronToolStripMenuItem1
            // 
            this.tetrahedronToolStripMenuItem1.Name = "tetrahedronToolStripMenuItem1";
            this.tetrahedronToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.tetrahedronToolStripMenuItem1.Text = "Tetrahedron";
            this.tetrahedronToolStripMenuItem1.Click += new System.EventHandler(this.tetrahedronToolStripMenuItem1_Click);
            // 
            // icosahedronToolStripMenuItem1
            // 
            this.icosahedronToolStripMenuItem1.Name = "icosahedronToolStripMenuItem1";
            this.icosahedronToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.icosahedronToolStripMenuItem1.Text = "Icosahedron";
            this.icosahedronToolStripMenuItem1.Click += new System.EventHandler(this.icosahedronToolStripMenuItem1_Click);
            // 
            // octahedronToolStripMenuItem1
            // 
            this.octahedronToolStripMenuItem1.Name = "octahedronToolStripMenuItem1";
            this.octahedronToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.octahedronToolStripMenuItem1.Text = "Octahedron";
            this.octahedronToolStripMenuItem1.Click += new System.EventHandler(this.octahedronToolStripMenuItem1_Click);
            // 
            // dodecahedronToolStripMenuItem1
            // 
            this.dodecahedronToolStripMenuItem1.Name = "dodecahedronToolStripMenuItem1";
            this.dodecahedronToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.dodecahedronToolStripMenuItem1.Text = "Dodecahedron";
            this.dodecahedronToolStripMenuItem1.Click += new System.EventHandler(this.dodecahedronToolStripMenuItem1_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1067, 738);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MainForm";
            this.Text = "Platonic Solids Viewer";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.MainForm_Paint);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hexahedronToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem tetrahedronToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem icosahedronToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem octahedronToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem dodecahedronToolStripMenuItem1;
    }
}