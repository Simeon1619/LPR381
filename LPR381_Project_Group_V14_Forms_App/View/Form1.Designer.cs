namespace LPR381_Project_Group_V14_Forms_App
{
    partial class frmLP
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLP));
            this.pnlNavBar = new System.Windows.Forms.Panel();
            this.pbxMinimizeWindow = new System.Windows.Forms.PictureBox();
            this.pbxFullScreenWindow = new System.Windows.Forms.PictureBox();
            this.pbxExitWindow = new System.Windows.Forms.PictureBox();
            this.lblMenu = new System.Windows.Forms.Label();
            this.pbxMenu = new System.Windows.Forms.PictureBox();
            this.flpSideBar = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlUploadLP = new System.Windows.Forms.Panel();
            this.btnUpload = new System.Windows.Forms.Button();
            this.pnlDownload = new System.Windows.Forms.Panel();
            this.btnDownload = new System.Windows.Forms.Button();
            this.pnlAlgorithms = new System.Windows.Forms.Panel();
            this.btnAlgorithms = new System.Windows.Forms.Button();
            this.pnlSensitivityAnalysis = new System.Windows.Forms.Panel();
            this.btnSensitivityAnalysis = new System.Windows.Forms.Button();
            this.tmrMenuTransition = new System.Windows.Forms.Timer(this.components);
            this.pnlSubForms = new System.Windows.Forms.Panel();
            this.pnlNavBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxMinimizeWindow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFullScreenWindow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxExitWindow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxMenu)).BeginInit();
            this.flpSideBar.SuspendLayout();
            this.pnlUploadLP.SuspendLayout();
            this.pnlDownload.SuspendLayout();
            this.pnlAlgorithms.SuspendLayout();
            this.pnlSensitivityAnalysis.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlNavBar
            // 
            this.pnlNavBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(7)))), ((int)(((byte)(13)))));
            this.pnlNavBar.Controls.Add(this.pbxMinimizeWindow);
            this.pnlNavBar.Controls.Add(this.pbxFullScreenWindow);
            this.pnlNavBar.Controls.Add(this.pbxExitWindow);
            this.pnlNavBar.Controls.Add(this.lblMenu);
            this.pnlNavBar.Controls.Add(this.pbxMenu);
            this.pnlNavBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNavBar.Location = new System.Drawing.Point(0, 0);
            this.pnlNavBar.MinimumSize = new System.Drawing.Size(1204, 47);
            this.pnlNavBar.Name = "pnlNavBar";
            this.pnlNavBar.Size = new System.Drawing.Size(1204, 47);
            this.pnlNavBar.TabIndex = 0;
            // 
            // pbxMinimizeWindow
            // 
            this.pbxMinimizeWindow.Dock = System.Windows.Forms.DockStyle.Right;
            this.pbxMinimizeWindow.Image = ((System.Drawing.Image)(resources.GetObject("pbxMinimizeWindow.Image")));
            this.pbxMinimizeWindow.Location = new System.Drawing.Point(1052, 0);
            this.pbxMinimizeWindow.Name = "pbxMinimizeWindow";
            this.pbxMinimizeWindow.Size = new System.Drawing.Size(53, 47);
            this.pbxMinimizeWindow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbxMinimizeWindow.TabIndex = 4;
            this.pbxMinimizeWindow.TabStop = false;
            // 
            // pbxFullScreenWindow
            // 
            this.pbxFullScreenWindow.Dock = System.Windows.Forms.DockStyle.Right;
            this.pbxFullScreenWindow.Image = ((System.Drawing.Image)(resources.GetObject("pbxFullScreenWindow.Image")));
            this.pbxFullScreenWindow.Location = new System.Drawing.Point(1105, 0);
            this.pbxFullScreenWindow.Name = "pbxFullScreenWindow";
            this.pbxFullScreenWindow.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.pbxFullScreenWindow.Size = new System.Drawing.Size(51, 47);
            this.pbxFullScreenWindow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbxFullScreenWindow.TabIndex = 3;
            this.pbxFullScreenWindow.TabStop = false;
            // 
            // pbxExitWindow
            // 
            this.pbxExitWindow.Dock = System.Windows.Forms.DockStyle.Right;
            this.pbxExitWindow.Image = ((System.Drawing.Image)(resources.GetObject("pbxExitWindow.Image")));
            this.pbxExitWindow.Location = new System.Drawing.Point(1156, 0);
            this.pbxExitWindow.Name = "pbxExitWindow";
            this.pbxExitWindow.Size = new System.Drawing.Size(48, 47);
            this.pbxExitWindow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbxExitWindow.TabIndex = 2;
            this.pbxExitWindow.TabStop = false;
            this.pbxExitWindow.Click += new System.EventHandler(this.pbxExitWindow_Click);
            this.pbxExitWindow.MouseLeave += new System.EventHandler(this.pbxExitWindow_MouseLeave);
            this.pbxExitWindow.MouseHover += new System.EventHandler(this.pbxExitWindow_MouseHover);
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu.ForeColor = System.Drawing.Color.GhostWhite;
            this.lblMenu.Location = new System.Drawing.Point(135, 9);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(54, 21);
            this.lblMenu.TabIndex = 1;
            this.lblMenu.Text = "Menu";
            // 
            // pbxMenu
            // 
            this.pbxMenu.Image = ((System.Drawing.Image)(resources.GetObject("pbxMenu.Image")));
            this.pbxMenu.Location = new System.Drawing.Point(3, 0);
            this.pbxMenu.Name = "pbxMenu";
            this.pbxMenu.Size = new System.Drawing.Size(52, 44);
            this.pbxMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxMenu.TabIndex = 0;
            this.pbxMenu.TabStop = false;
            this.pbxMenu.Click += new System.EventHandler(this.pbxMenu_Click);
            this.pbxMenu.MouseLeave += new System.EventHandler(this.pbxMenu_MouseLeave);
            this.pbxMenu.MouseHover += new System.EventHandler(this.pbxMenu_MouseHover);
            // 
            // flpSideBar
            // 
            this.flpSideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.flpSideBar.Controls.Add(this.pnlUploadLP);
            this.flpSideBar.Controls.Add(this.pnlAlgorithms);
            this.flpSideBar.Controls.Add(this.pnlSensitivityAnalysis);
            this.flpSideBar.Controls.Add(this.pnlDownload);
            this.flpSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpSideBar.Location = new System.Drawing.Point(0, 47);
            this.flpSideBar.MaximumSize = new System.Drawing.Size(236, 627);
            this.flpSideBar.MinimumSize = new System.Drawing.Size(56, 627);
            this.flpSideBar.Name = "flpSideBar";
            this.flpSideBar.Size = new System.Drawing.Size(66, 627);
            this.flpSideBar.TabIndex = 1;
            // 
            // pnlUploadLP
            // 
            this.pnlUploadLP.Controls.Add(this.btnUpload);
            this.pnlUploadLP.Location = new System.Drawing.Point(3, 3);
            this.pnlUploadLP.MaximumSize = new System.Drawing.Size(233, 52);
            this.pnlUploadLP.MinimumSize = new System.Drawing.Size(52, 46);
            this.pnlUploadLP.Name = "pnlUploadLP";
            this.pnlUploadLP.Size = new System.Drawing.Size(233, 52);
            this.pnlUploadLP.TabIndex = 2;
            this.pnlUploadLP.MouseLeave += new System.EventHandler(this.pnlUploadLP_MouseLeave);
            this.pnlUploadLP.MouseHover += new System.EventHandler(this.pnlUploadLP_MouseHover);
            // 
            // btnUpload
            // 
            this.btnUpload.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnUpload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnUpload.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpload.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.btnUpload.Image = ((System.Drawing.Image)(resources.GetObject("btnUpload.Image")));
            this.btnUpload.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUpload.Location = new System.Drawing.Point(-9, -8);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnUpload.Size = new System.Drawing.Size(253, 72);
            this.btnUpload.TabIndex = 3;
            this.btnUpload.Text = "                          Upload";
            this.btnUpload.UseVisualStyleBackColor = false;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            this.btnUpload.MouseLeave += new System.EventHandler(this.btnUpload_MouseLeave);
            this.btnUpload.MouseHover += new System.EventHandler(this.btnUpload_MouseHover);
            // 
            // pnlDownload
            // 
            this.pnlDownload.Controls.Add(this.btnDownload);
            this.pnlDownload.Location = new System.Drawing.Point(3, 177);
            this.pnlDownload.MaximumSize = new System.Drawing.Size(233, 52);
            this.pnlDownload.MinimumSize = new System.Drawing.Size(52, 46);
            this.pnlDownload.Name = "pnlDownload";
            this.pnlDownload.Size = new System.Drawing.Size(233, 52);
            this.pnlDownload.TabIndex = 5;
            // 
            // btnDownload
            // 
            this.btnDownload.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDownload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnDownload.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDownload.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.btnDownload.Image = ((System.Drawing.Image)(resources.GetObject("btnDownload.Image")));
            this.btnDownload.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDownload.Location = new System.Drawing.Point(-9, -8);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnDownload.Size = new System.Drawing.Size(253, 72);
            this.btnDownload.TabIndex = 3;
            this.btnDownload.Text = "                       Download LP";
            this.btnDownload.UseVisualStyleBackColor = false;
            this.btnDownload.MouseLeave += new System.EventHandler(this.btnDownload_MouseLeave);
            this.btnDownload.MouseHover += new System.EventHandler(this.btnDownload_MouseHover);
            // 
            // pnlAlgorithms
            // 
            this.pnlAlgorithms.Controls.Add(this.btnAlgorithms);
            this.pnlAlgorithms.Location = new System.Drawing.Point(3, 61);
            this.pnlAlgorithms.MaximumSize = new System.Drawing.Size(233, 52);
            this.pnlAlgorithms.MinimumSize = new System.Drawing.Size(52, 46);
            this.pnlAlgorithms.Name = "pnlAlgorithms";
            this.pnlAlgorithms.Size = new System.Drawing.Size(233, 52);
            this.pnlAlgorithms.TabIndex = 5;
            // 
            // btnAlgorithms
            // 
            this.btnAlgorithms.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAlgorithms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnAlgorithms.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlgorithms.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.btnAlgorithms.Image = ((System.Drawing.Image)(resources.GetObject("btnAlgorithms.Image")));
            this.btnAlgorithms.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlgorithms.Location = new System.Drawing.Point(-9, -8);
            this.btnAlgorithms.Name = "btnAlgorithms";
            this.btnAlgorithms.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnAlgorithms.Size = new System.Drawing.Size(253, 72);
            this.btnAlgorithms.TabIndex = 3;
            this.btnAlgorithms.Text = "                        Algorithms";
            this.btnAlgorithms.UseVisualStyleBackColor = false;
            this.btnAlgorithms.MouseLeave += new System.EventHandler(this.btnAlgorithms_MouseLeave);
            this.btnAlgorithms.MouseHover += new System.EventHandler(this.btnAlgorithms_MouseHover);
            // 
            // pnlSensitivityAnalysis
            // 
            this.pnlSensitivityAnalysis.Controls.Add(this.btnSensitivityAnalysis);
            this.pnlSensitivityAnalysis.Location = new System.Drawing.Point(3, 119);
            this.pnlSensitivityAnalysis.MaximumSize = new System.Drawing.Size(233, 52);
            this.pnlSensitivityAnalysis.MinimumSize = new System.Drawing.Size(52, 46);
            this.pnlSensitivityAnalysis.Name = "pnlSensitivityAnalysis";
            this.pnlSensitivityAnalysis.Size = new System.Drawing.Size(233, 52);
            this.pnlSensitivityAnalysis.TabIndex = 4;
            // 
            // btnSensitivityAnalysis
            // 
            this.btnSensitivityAnalysis.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSensitivityAnalysis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnSensitivityAnalysis.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSensitivityAnalysis.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.btnSensitivityAnalysis.Image = ((System.Drawing.Image)(resources.GetObject("btnSensitivityAnalysis.Image")));
            this.btnSensitivityAnalysis.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSensitivityAnalysis.Location = new System.Drawing.Point(-9, -8);
            this.btnSensitivityAnalysis.Name = "btnSensitivityAnalysis";
            this.btnSensitivityAnalysis.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSensitivityAnalysis.Size = new System.Drawing.Size(253, 72);
            this.btnSensitivityAnalysis.TabIndex = 3;
            this.btnSensitivityAnalysis.Text = "                         Sensitivity Analysis";
            this.btnSensitivityAnalysis.UseVisualStyleBackColor = false;
            this.btnSensitivityAnalysis.MouseLeave += new System.EventHandler(this.btnSensitivityAnalysis_MouseLeave);
            this.btnSensitivityAnalysis.MouseHover += new System.EventHandler(this.btnSensitivityAnalysis_MouseHover);
            // 
            // tmrMenuTransition
            // 
            this.tmrMenuTransition.Interval = 9;
            this.tmrMenuTransition.Tick += new System.EventHandler(this.tmrMenuTransition_Tick);
            // 
            // pnlSubForms
            // 
            this.pnlSubForms.AutoSize = true;
            this.pnlSubForms.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSubForms.Location = new System.Drawing.Point(66, 47);
            this.pnlSubForms.MinimumSize = new System.Drawing.Size(968, 627);
            this.pnlSubForms.Name = "pnlSubForms";
            this.pnlSubForms.Size = new System.Drawing.Size(968, 627);
            this.pnlSubForms.TabIndex = 2;
            // 
            // frmLP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1204, 674);
            this.Controls.Add(this.pnlSubForms);
            this.Controls.Add(this.flpSideBar);
            this.Controls.Add(this.pnlNavBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1204, 674);
            this.Name = "frmLP";
            this.Text = "Linear Programming Project Group V14";
            this.pnlNavBar.ResumeLayout(false);
            this.pnlNavBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxMinimizeWindow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFullScreenWindow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxExitWindow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxMenu)).EndInit();
            this.flpSideBar.ResumeLayout(false);
            this.pnlUploadLP.ResumeLayout(false);
            this.pnlDownload.ResumeLayout(false);
            this.pnlAlgorithms.ResumeLayout(false);
            this.pnlSensitivityAnalysis.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlNavBar;
        private System.Windows.Forms.PictureBox pbxMenu;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.FlowLayoutPanel flpSideBar;
        private System.Windows.Forms.Panel pnlUploadLP;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.Panel pnlAlgorithms;
        private System.Windows.Forms.Button btnAlgorithms;
        private System.Windows.Forms.Panel pnlSensitivityAnalysis;
        private System.Windows.Forms.Button btnSensitivityAnalysis;
        private System.Windows.Forms.Panel pnlDownload;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.Timer tmrMenuTransition;
        private System.Windows.Forms.PictureBox pbxExitWindow;
        private System.Windows.Forms.PictureBox pbxFullScreenWindow;
        private System.Windows.Forms.PictureBox pbxMinimizeWindow;
        private System.Windows.Forms.Panel pnlSubForms;
    }
}

