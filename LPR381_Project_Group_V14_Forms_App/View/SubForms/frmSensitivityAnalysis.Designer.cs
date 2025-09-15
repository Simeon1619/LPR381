namespace LPR381_Project_Group_V14_Forms_App.View.SubForms
{
    partial class frmSensitivityAnalysis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSensitivityAnalysis));
            this.btnSave = new System.Windows.Forms.Button();
            this.lblCalculateLP = new System.Windows.Forms.Label();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.lblAddConstraint = new System.Windows.Forms.Label();
            this.txtSenAddConstraint = new System.Windows.Forms.TextBox();
            this.btnAddConstraint = new System.Windows.Forms.Button();
            this.lblNewValue = new System.Windows.Forms.Label();
            this.btnSenChanges = new System.Windows.Forms.Button();
            this.txtSenChangesValue = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbSenChangesColumn = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbSenChangesRow = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnSenRanges = new System.Windows.Forms.Button();
            this.cmbSenRangesColumn = new System.Windows.Forms.ComboBox();
            this.cmbSenRangesRow = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnSenShadowPrices = new System.Windows.Forms.Button();
            this.cmbSenShadowPrices = new System.Windows.Forms.ComboBox();
            this.btnDuality = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(658, 23);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(118, 32);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "    Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblCalculateLP
            // 
            this.lblCalculateLP.AutoSize = true;
            this.lblCalculateLP.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalculateLP.Location = new System.Drawing.Point(10, 131);
            this.lblCalculateLP.Name = "lblCalculateLP";
            this.lblCalculateLP.Size = new System.Drawing.Size(129, 21);
            this.lblCalculateLP.TabIndex = 23;
            this.lblCalculateLP.Text = "Solution notes :";
            // 
            // rtbOutput
            // 
            this.rtbOutput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbOutput.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbOutput.Location = new System.Drawing.Point(14, 155);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.Size = new System.Drawing.Size(529, 250);
            this.rtbOutput.TabIndex = 23;
            this.rtbOutput.Text = "";
            // 
            // lblAddConstraint
            // 
            this.lblAddConstraint.AutoSize = true;
            this.lblAddConstraint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddConstraint.Location = new System.Drawing.Point(216, 75);
            this.lblAddConstraint.Name = "lblAddConstraint";
            this.lblAddConstraint.Size = new System.Drawing.Size(156, 15);
            this.lblAddConstraint.TabIndex = 0;
            this.lblAddConstraint.Text = "Add a constraint to the LP: ";
            // 
            // txtSenAddConstraint
            // 
            this.txtSenAddConstraint.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSenAddConstraint.Location = new System.Drawing.Point(214, 93);
            this.txtSenAddConstraint.Name = "txtSenAddConstraint";
            this.txtSenAddConstraint.Size = new System.Drawing.Size(166, 23);
            this.txtSenAddConstraint.TabIndex = 1;
            // 
            // btnAddConstraint
            // 
            this.btnAddConstraint.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddConstraint.Location = new System.Drawing.Point(386, 93);
            this.btnAddConstraint.Name = "btnAddConstraint";
            this.btnAddConstraint.Size = new System.Drawing.Size(38, 23);
            this.btnAddConstraint.TabIndex = 2;
            this.btnAddConstraint.Text = "Add";
            this.btnAddConstraint.UseVisualStyleBackColor = true;
            this.btnAddConstraint.Click += new System.EventHandler(this.btnAddConstraint_Click);
            // 
            // lblNewValue
            // 
            this.lblNewValue.AutoSize = true;
            this.lblNewValue.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewValue.Location = new System.Drawing.Point(553, 101);
            this.lblNewValue.Name = "lblNewValue";
            this.lblNewValue.Size = new System.Drawing.Size(65, 15);
            this.lblNewValue.TabIndex = 33;
            this.lblNewValue.Text = "New value:";
            // 
            // btnSenChanges
            // 
            this.btnSenChanges.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSenChanges.Location = new System.Drawing.Point(711, 94);
            this.btnSenChanges.Name = "btnSenChanges";
            this.btnSenChanges.Size = new System.Drawing.Size(59, 23);
            this.btnSenChanges.TabIndex = 11;
            this.btnSenChanges.Text = "Change";
            this.btnSenChanges.UseVisualStyleBackColor = true;
            this.btnSenChanges.Click += new System.EventHandler(this.btnSenChanges_Click);
            // 
            // txtSenChangesValue
            // 
            this.txtSenChangesValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSenChangesValue.Location = new System.Drawing.Point(628, 94);
            this.txtSenChangesValue.Name = "txtSenChangesValue";
            this.txtSenChangesValue.Size = new System.Drawing.Size(77, 23);
            this.txtSenChangesValue.TabIndex = 14;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label13.Location = new System.Drawing.Point(553, 165);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(49, 15);
            this.label13.TabIndex = 40;
            this.label13.Text = "Column";
            // 
            // cmbSenChangesColumn
            // 
            this.cmbSenChangesColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSenChangesColumn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSenChangesColumn.FormattingEnabled = true;
            this.cmbSenChangesColumn.Location = new System.Drawing.Point(610, 161);
            this.cmbSenChangesColumn.Name = "cmbSenChangesColumn";
            this.cmbSenChangesColumn.Size = new System.Drawing.Size(149, 24);
            this.cmbSenChangesColumn.TabIndex = 16;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(553, 131);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(30, 15);
            this.label9.TabIndex = 38;
            this.label9.Text = "Row";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(552, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(181, 21);
            this.label6.TabIndex = 37;
            this.label6.Text = "Apply Variable Changes";
            // 
            // cmbSenChangesRow
            // 
            this.cmbSenChangesRow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSenChangesRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSenChangesRow.FormattingEnabled = true;
            this.cmbSenChangesRow.Location = new System.Drawing.Point(610, 123);
            this.cmbSenChangesRow.Name = "cmbSenChangesRow";
            this.cmbSenChangesRow.Size = new System.Drawing.Size(149, 24);
            this.cmbSenChangesRow.TabIndex = 15;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label12.Location = new System.Drawing.Point(553, 249);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(49, 15);
            this.label12.TabIndex = 46;
            this.label12.Text = "Column";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label11.Location = new System.Drawing.Point(553, 219);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(30, 15);
            this.label11.TabIndex = 45;
            this.label11.Text = "Row";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(549, 192);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(118, 21);
            this.label7.TabIndex = 44;
            this.label7.Text = "Range Analysis";
            // 
            // btnSenRanges
            // 
            this.btnSenRanges.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSenRanges.Location = new System.Drawing.Point(710, 192);
            this.btnSenRanges.Name = "btnSenRanges";
            this.btnSenRanges.Size = new System.Drawing.Size(60, 21);
            this.btnSenRanges.TabIndex = 17;
            this.btnSenRanges.Text = "Analyze";
            this.btnSenRanges.UseVisualStyleBackColor = true;
            this.btnSenRanges.Click += new System.EventHandler(this.btnSenRanges_Click);
            // 
            // cmbSenRangesColumn
            // 
            this.cmbSenRangesColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSenRangesColumn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSenRangesColumn.FormattingEnabled = true;
            this.cmbSenRangesColumn.Location = new System.Drawing.Point(610, 246);
            this.cmbSenRangesColumn.Name = "cmbSenRangesColumn";
            this.cmbSenRangesColumn.Size = new System.Drawing.Size(149, 24);
            this.cmbSenRangesColumn.TabIndex = 19;
            // 
            // cmbSenRangesRow
            // 
            this.cmbSenRangesRow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSenRangesRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSenRangesRow.FormattingEnabled = true;
            this.cmbSenRangesRow.Location = new System.Drawing.Point(610, 216);
            this.cmbSenRangesRow.Name = "cmbSenRangesRow";
            this.cmbSenRangesRow.Size = new System.Drawing.Size(149, 24);
            this.cmbSenRangesRow.TabIndex = 18;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(553, 285);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(108, 21);
            this.label8.TabIndex = 49;
            this.label8.Text = "Shadow Price";
            // 
            // btnSenShadowPrices
            // 
            this.btnSenShadowPrices.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSenShadowPrices.Location = new System.Drawing.Point(710, 285);
            this.btnSenShadowPrices.Name = "btnSenShadowPrices";
            this.btnSenShadowPrices.Size = new System.Drawing.Size(60, 22);
            this.btnSenShadowPrices.TabIndex = 20;
            this.btnSenShadowPrices.Text = "Calc";
            this.btnSenShadowPrices.UseVisualStyleBackColor = true;
            this.btnSenShadowPrices.Click += new System.EventHandler(this.btnSenShadowPrices_Click);
            // 
            // cmbSenShadowPrices
            // 
            this.cmbSenShadowPrices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSenShadowPrices.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSenShadowPrices.FormattingEnabled = true;
            this.cmbSenShadowPrices.Location = new System.Drawing.Point(610, 313);
            this.cmbSenShadowPrices.Name = "cmbSenShadowPrices";
            this.cmbSenShadowPrices.Size = new System.Drawing.Size(149, 24);
            this.cmbSenShadowPrices.TabIndex = 21;
            // 
            // btnDuality
            // 
            this.btnDuality.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnDuality.Location = new System.Drawing.Point(610, 357);
            this.btnDuality.Name = "btnDuality";
            this.btnDuality.Size = new System.Drawing.Size(111, 27);
            this.btnDuality.TabIndex = 22;
            this.btnDuality.Text = "Determine Duality";
            this.btnDuality.UseVisualStyleBackColor = true;
            this.btnDuality.Click += new System.EventHandler(this.btnDuality_Click);
            // 
            // frmSensitivityAnalysis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDuality);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnSenShadowPrices);
            this.Controls.Add(this.cmbSenShadowPrices);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnSenRanges);
            this.Controls.Add(this.cmbSenRangesColumn);
            this.Controls.Add(this.cmbSenRangesRow);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.cmbSenChangesColumn);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbSenChangesRow);
            this.Controls.Add(this.lblNewValue);
            this.Controls.Add(this.btnSenChanges);
            this.Controls.Add(this.txtSenChangesValue);
            this.Controls.Add(this.btnAddConstraint);
            this.Controls.Add(this.txtSenAddConstraint);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblCalculateLP);
            this.Controls.Add(this.rtbOutput);
            this.Controls.Add(this.lblAddConstraint);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSensitivityAnalysis";
            this.Text = "frmSensitivityAnalysis";
            this.Load += new System.EventHandler(this.frmSensitivityAnalysis_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblCalculateLP;
        private System.Windows.Forms.RichTextBox rtbOutput;
        private System.Windows.Forms.Label lblAddConstraint;
        private System.Windows.Forms.TextBox txtSenAddConstraint;
        private System.Windows.Forms.Button btnAddConstraint;
        private System.Windows.Forms.Label lblNewValue;
        private System.Windows.Forms.Button btnSenChanges;
        private System.Windows.Forms.TextBox txtSenChangesValue;
        public System.Windows.Forms.Label label13;
        public System.Windows.Forms.ComboBox cmbSenChangesColumn;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbSenChangesRow;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnSenRanges;
        private System.Windows.Forms.ComboBox cmbSenRangesColumn;
        private System.Windows.Forms.ComboBox cmbSenRangesRow;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnSenShadowPrices;
        private System.Windows.Forms.ComboBox cmbSenShadowPrices;
        private System.Windows.Forms.Button btnDuality;
    }
}