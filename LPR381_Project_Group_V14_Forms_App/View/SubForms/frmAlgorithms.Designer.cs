namespace LPR381_Project_Group_V14_Forms_App.View.SubForms
{
    partial class frmAlgorithms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAlgorithms));
            this.lblSellectAnLP = new System.Windows.Forms.Label();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.lblCalculateLP = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.cmbAlgorithm = new System.Windows.Forms.ComboBox();
            this.btnSolve = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblSellectAnLP
            // 
            this.lblSellectAnLP.AutoSize = true;
            this.lblSellectAnLP.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellectAnLP.Location = new System.Drawing.Point(120, 38);
            this.lblSellectAnLP.Name = "lblSellectAnLP";
            this.lblSellectAnLP.Size = new System.Drawing.Size(501, 30);
            this.lblSellectAnLP.TabIndex = 5;
            this.lblSellectAnLP.Text = "Please select an algorithm to solve the LP-model: ";
            // 
            // rtbOutput
            // 
            this.rtbOutput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbOutput.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbOutput.Location = new System.Drawing.Point(125, 154);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.Size = new System.Drawing.Size(529, 250);
            this.rtbOutput.TabIndex = 6;
            this.rtbOutput.Text = "";
            // 
            // lblCalculateLP
            // 
            this.lblCalculateLP.AutoSize = true;
            this.lblCalculateLP.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalculateLP.Location = new System.Drawing.Point(121, 130);
            this.lblCalculateLP.Name = "lblCalculateLP";
            this.lblCalculateLP.Size = new System.Drawing.Size(129, 21);
            this.lblCalculateLP.TabIndex = 8;
            this.lblCalculateLP.Text = "Solution notes :";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(658, 22);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(118, 32);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "    Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cmbAlgorithm
            // 
            this.cmbAlgorithm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(224)))), ((int)(((byte)(243)))));
            this.cmbAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgorithm.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAlgorithm.FormattingEnabled = true;
            this.cmbAlgorithm.Items.AddRange(new object[] {
            "Primal Simplex",
            "Dual Simplex",
            "Branch & Bound",
            "Cutting Plane",
            "Knapsack - Branch & Bound"});
            this.cmbAlgorithm.Location = new System.Drawing.Point(125, 95);
            this.cmbAlgorithm.Name = "cmbAlgorithm";
            this.cmbAlgorithm.Size = new System.Drawing.Size(476, 24);
            this.cmbAlgorithm.TabIndex = 11;
            // 
            // btnSolve
            // 
            this.btnSolve.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSolve.Image = ((System.Drawing.Image)(resources.GetObject("btnSolve.Image")));
            this.btnSolve.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSolve.Location = new System.Drawing.Point(607, 86);
            this.btnSolve.Name = "btnSolve";
            this.btnSolve.Size = new System.Drawing.Size(92, 37);
            this.btnSolve.TabIndex = 12;
            this.btnSolve.Text = "        Solve";
            this.btnSolve.UseVisualStyleBackColor = true;
            this.btnSolve.Click += new System.EventHandler(this.btnSolve_Click);
            // 
            // frmAlgorithms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSolve);
            this.Controls.Add(this.cmbAlgorithm);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblCalculateLP);
            this.Controls.Add(this.rtbOutput);
            this.Controls.Add(this.lblSellectAnLP);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmAlgorithms";
            this.Text = "frmAlgorithms";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSellectAnLP;
        private System.Windows.Forms.RichTextBox rtbOutput;
        private System.Windows.Forms.Label lblCalculateLP;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbAlgorithm;
        private System.Windows.Forms.Button btnSolve;
    }
}