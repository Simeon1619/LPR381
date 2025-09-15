namespace LPR381_Project_Group_V14_Forms_App.View.SubForms
{
    partial class frmUpload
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
            this.lblUploadtxt = new System.Windows.Forms.Label();
            this.rtbInput = new System.Windows.Forms.RichTextBox();
            this.lbltxtExample = new System.Windows.Forms.Label();
            this.lbltxtPreview = new System.Windows.Forms.Label();
            this.lblPath = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblUploadtxt
            // 
            this.lblUploadtxt.AutoSize = true;
            this.lblUploadtxt.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUploadtxt.Location = new System.Drawing.Point(115, 32);
            this.lblUploadtxt.Name = "lblUploadtxt";
            this.lblUploadtxt.Size = new System.Drawing.Size(521, 30);
            this.lblUploadtxt.TabIndex = 0;
            this.lblUploadtxt.Text = "Example of an txt-File format the Systems excepts : ";
            // 
            // rtbInput
            // 
            this.rtbInput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbInput.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbInput.Location = new System.Drawing.Point(149, 242);
            this.rtbInput.Name = "rtbInput";
            this.rtbInput.Size = new System.Drawing.Size(465, 123);
            this.rtbInput.TabIndex = 1;
            this.rtbInput.Text = "";
            // 
            // lbltxtExample
            // 
            this.lbltxtExample.AutoSize = true;
            this.lbltxtExample.BackColor = System.Drawing.Color.Gainsboro;
            this.lbltxtExample.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltxtExample.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(65)))), ((int)(((byte)(97)))));
            this.lbltxtExample.Location = new System.Drawing.Point(208, 77);
            this.lbltxtExample.Name = "lbltxtExample";
            this.lbltxtExample.Size = new System.Drawing.Size(319, 90);
            this.lbltxtExample.TabIndex = 2;
            this.lbltxtExample.Text = "max +2 +3 +3 +5 +2 +4 \r\n+11 +8 +6 +14 +10 +10 <=40 \r\nbin bin bin bin bin bin ";
            // 
            // lbltxtPreview
            // 
            this.lbltxtPreview.AutoSize = true;
            this.lbltxtPreview.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltxtPreview.Location = new System.Drawing.Point(225, 208);
            this.lbltxtPreview.Name = "lbltxtPreview";
            this.lbltxtPreview.Size = new System.Drawing.Size(287, 21);
            this.lbltxtPreview.TabIndex = 3;
            this.lbltxtPreview.Text = "txt-File preview of the uploaded txt: ";
            // 
            // lblPath
            // 
            this.lblPath.AutoSize = true;
            this.lblPath.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPath.ForeColor = System.Drawing.Color.IndianRed;
            this.lblPath.Location = new System.Drawing.Point(128, 389);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(70, 17);
            this.lblPath.TabIndex = 4;
            this.lblPath.Text = "File path: ";
            // 
            // frmUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblPath);
            this.Controls.Add(this.lbltxtPreview);
            this.Controls.Add(this.lbltxtExample);
            this.Controls.Add(this.rtbInput);
            this.Controls.Add(this.lblUploadtxt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmUpload";
            this.Text = "frmUpload";
            this.Load += new System.EventHandler(this.frmUpload_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUploadtxt;
        private System.Windows.Forms.RichTextBox rtbInput;
        private System.Windows.Forms.Label lbltxtExample;
        private System.Windows.Forms.Label lbltxtPreview;
        private System.Windows.Forms.Label lblPath;
    }
}