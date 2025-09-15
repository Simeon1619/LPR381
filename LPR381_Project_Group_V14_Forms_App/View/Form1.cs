using LPR381_Project;
using LPR381_Project_Group_V14_Forms_App.View.SubForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LPR381_Project_Group_V14_Forms_App
{
    public partial class frmLP : Form
    {
        frmUpload uploadForm;
        frmDownload downloadForm;
        frmAlgorithms algorithmsForm;
        frmSensitivityAnalysis sensitivityAnalysisForm;

        private LinearProgrammingModel model;
        private double[,] initialtableau;
        private double[,] finalTable;
        private string filePath;
        private string givenLP = "";
        public string FilePath
        { get => filePath; set => filePath = value; }
        public string GivenLP
        { get => givenLP; set => givenLP = value; }

        // Define a delegate Form 1's data
        public delegate void SetLPCallback(bool IsMax, List<double> zCoefficients, List<List<double>> Constraints, List<double> RightHandSides, List<string> ConstraintSigns, List<string> VariableTypes, double[,] initialtableau, double[,] finalTable);
        public delegate void SetInputFileCallback(string filename);

        // Define an event based on the delegate Form 1's data
        public event SetLPCallback OnSetLP;
        public event SetInputFileCallback OnSetInputFile;
        public frmLP()
        {
            InitializeComponent();

            // Wire clicks on BOTH the buttons and their panels (and children)
            AttachClick(pnlDownload, btnDownload_Click);
            AttachClick(btnDownload, btnDownload_Click);

            AttachClick(pnlAlgorithms, btnAlgorithms_Click);
            AttachClick(btnAlgorithms, btnAlgorithms_Click);

            AttachClick(pnlSensitivityAnalysis, btnSensitivityAnalysis_Click);
            AttachClick(btnSensitivityAnalysis, btnSensitivityAnalysis_Click);
        }
        public void LoadInput(string path, string content)
        {
            if (IsDisposed) return;


            var lbl = this.Controls.Find("lblPath", true).FirstOrDefault() as Label;
            var rtb = this.Controls.Find("rtbInput", true).FirstOrDefault() as RichTextBox;

            if (lbl != null && !string.IsNullOrWhiteSpace(path))
                lbl.Text = "File Path: " + path;

            if (rtb != null)
                rtb.Text = content ?? string.Empty;
        }
        public void LoadAlgorithms(string path, string content)
        {
            if (IsDisposed) return;


            var lbl = this.Controls.Find("lblPath", true).FirstOrDefault() as Label;
            var rtb = this.Controls.Find("rtbInput", true).FirstOrDefault() as RichTextBox;

            if (lbl != null && !string.IsNullOrWhiteSpace(path))
                lbl.Text = "File Path: " + path;

            if (rtb != null)
                rtb.Text = content ?? string.Empty;
        }
        bool SidebarExpand = false;

        //Sidebar functionality
        private void tmrMenuTransition_Tick(object sender, EventArgs e)
        {
            if (SidebarExpand == false)
            {
                flpSideBar.Width += 5;
                if (flpSideBar.Width >= 236)
                {
                    SidebarExpand = true;
                    tmrMenuTransition.Stop();
                    pnlUploadLP.Width = flpSideBar.Width;
                    pnlAlgorithms.Width = flpSideBar.Width;
                    pnlSensitivityAnalysis.Width = flpSideBar.Width;
                    pnlDownload.Width = flpSideBar.Width;
                }
            }
            else
            {
                flpSideBar.Width -= 5;
                if (flpSideBar.Width <= 66)
                {
                    SidebarExpand = false;
                    tmrMenuTransition.Stop();
                }
            }
        }

        private void pbxMenu_Click(object sender, EventArgs e)
        {
            tmrMenuTransition.Start();
            if (lblMenu.ForeColor == Color.GhostWhite)
            {
                lblMenu.ForeColor = Color.FromArgb(249, 54, 86);
            }
            else
            {
                lblMenu.ForeColor = Color.GhostWhite;
            }
        }

        private void pbxExitWindow_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pbxMenu_MouseHover(object sender, EventArgs e)
        {
            if (lblMenu.ForeColor == Color.GhostWhite)
            {
                lblMenu.ForeColor = Color.FromArgb(249, 54, 86);
            }
        }

        private void pbxMenu_MouseLeave(object sender, EventArgs e)
        {
            lblMenu.ForeColor = Color.GhostWhite;
        }

        private void pbxExitWindow_MouseHover(object sender, EventArgs e)
        {
            pbxExitWindow.BackColor = Color.DarkRed;
        }

        private void pbxExitWindow_MouseLeave(object sender, EventArgs e)
        {
            pbxExitWindow.BackColor = Color.FromArgb(3, 7, 13);
        }

        private void btnUpload_MouseHover(object sender, EventArgs e)
        {
            if (btnUpload.BackColor == Color.FromArgb(40, 40, 40))
            {
                btnUpload.BackColor = Color.FromArgb(98, 65, 97);
            }
            else
            {
                btnUpload.BackColor = Color.FromArgb(40, 40, 40);
            }
        }

        //Please dont remove these empty methods, they are needed for the Form to work
        private void pnlUploadLP_MouseHover(object sender, EventArgs e)
        {

        }

        private void pnlUploadLP_MouseLeave(object sender, EventArgs e)
        {

        }
        //Empty controllers end here

        private void btnUpload_MouseLeave(object sender, EventArgs e)
        {
            btnUpload.BackColor = Color.FromArgb(40, 40, 40);
        }

        private void btnDownload_MouseHover(object sender, EventArgs e)
        {
            if (btnDownload.BackColor == Color.FromArgb(40, 40, 40))
            {
                btnDownload.BackColor = Color.FromArgb(98, 65, 97);
            }
            else
            {
                btnDownload.BackColor = Color.FromArgb(40, 40, 40);
            }
        }

        private void btnAlgorithms_MouseHover(object sender, EventArgs e)
        {
            if (btnAlgorithms.BackColor == Color.FromArgb(40, 40, 40))
            {
                btnAlgorithms.BackColor = Color.FromArgb(98, 65, 97);
            }
            else
            {
                btnAlgorithms.BackColor = Color.FromArgb(40, 40, 40);
            }
        }

        private void btnDownload_MouseLeave(object sender, EventArgs e)
        {
            btnDownload.BackColor = Color.FromArgb(40, 40, 40);
        }

        private void btnAlgorithms_MouseLeave(object sender, EventArgs e)
        {
            btnAlgorithms.BackColor = Color.FromArgb(40, 40, 40);
        }

        private void btnSensitivityAnalysis_MouseHover(object sender, EventArgs e)
        {
            if (btnSensitivityAnalysis.BackColor == Color.FromArgb(40, 40, 40))
            {
                btnSensitivityAnalysis.BackColor = Color.FromArgb(98, 65, 97);
            }
            else
            {
                btnSensitivityAnalysis.BackColor = Color.FromArgb(40, 40, 40);
            }
        }

        private void btnSensitivityAnalysis_MouseLeave(object sender, EventArgs e)
        {
            btnSensitivityAnalysis.BackColor = Color.FromArgb(40, 40, 40);
        }

        ////*********************Handeling SubForms*************************////
        private void btnUpload_Click(object sender, EventArgs e)
        {
            // Visual cue
            btnUpload.ForeColor = Color.DarkRed;

            var openFileDialog = new OpenFileDialog { Filter = "Text File|*.txt" };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // 1) Completely reset state so previous example doesn't "stick"
                ResetExample();
                // 2) Load the new file
                filePath = openFileDialog.FileName;
                givenLP = File.ReadAllText(filePath);
                model = FileHandler.ReadInputFile(filePath);
                // 3) Create a fresh Upload form and inject the content
                uploadForm = new frmUpload();
                // Also directly populate the form (recommended)
                uploadForm.LoadInput(filePath, givenLP);
                // 4) Show it
                OpenSubForm(uploadForm);
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (downloadForm == null || downloadForm.IsDisposed)
                downloadForm = new frmDownload();
            SaveFileDialog file = new SaveFileDialog();
            file.FileName = "Output.txt";
            file.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (file.ShowDialog() == DialogResult.OK)
            {
                var outputPath = file.FileName;
                // Get the path to the user's Downloads folder
                string downloadsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Downloads"
                );
                // Define the full path for the output file
                string DownloadedPath = Path.Combine(downloadsPath, "Output.txt");
                // Optionally, notify the user that the file was saved
                MessageBox.Show($"File saved to {DownloadedPath}", "Save Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            OpenSubForm(downloadForm);
        }

        private void btnAlgorithms_Click(object sender, EventArgs e)
        {
            if (algorithmsForm == null || algorithmsForm.IsDisposed)
            {
                algorithmsForm = new frmAlgorithms();
                // Subscribe the InputFile event 
                this.OnSetInputFile += new SetInputFileCallback(algorithmsForm.SetInputFile);
                // Subsribe the LP event
                this.OnSetLP += new SetLPCallback(algorithmsForm.SetLP);
            }
            OnSetInputFile?.Invoke(filePath);
            OnSetLP?.Invoke(model.IsMaximization, model.ObjectiveCoefficients, model.Constraints, model.RightHandSides, model.ConstraintSigns, model.VariableTypes, initialtableau, finalTable);
            OpenSubForm(algorithmsForm);
        }

        private void btnSensitivityAnalysis_Click(object sender, EventArgs e)
        {
            if (sensitivityAnalysisForm == null || sensitivityAnalysisForm.IsDisposed)
            { 
                sensitivityAnalysisForm = new frmSensitivityAnalysis();
                // Subscribe the InputFile event
                this.OnSetInputFile += new SetInputFileCallback(sensitivityAnalysisForm.SetInputFile);
                // Subsribe the LP event
                this.OnSetLP += new SetLPCallback(sensitivityAnalysisForm.SetLP);
            }
            OnSetInputFile?.Invoke(filePath);
            OnSetLP?.Invoke(model.IsMaximization, model.ObjectiveCoefficients, model.Constraints, model.RightHandSides, model.ConstraintSigns, model.VariableTypes, initialtableau, finalTable);
            OpenSubForm(sensitivityAnalysisForm);
        }


        private void ResetExample()
        {
            pnlSubForms.Controls.Clear();
            SafeDispose(ref uploadForm);
            SafeDispose(ref downloadForm);
            SafeDispose(ref algorithmsForm);
            SafeDispose(ref sensitivityAnalysisForm);

            filePath = null;
            givenLP = string.Empty;

            btnUpload.ForeColor = Color.GhostWhite;
            btnUpload.Font = new Font(btnUpload.Font, FontStyle.Regular);
        }

        private void SafeDispose<T>(ref T formRef) where T : Form
        {
            if (formRef != null)
            {
                try
                {
                    if (!formRef.IsDisposed)
                    {
                        formRef.Close();
                        formRef.Dispose();
                    }
                }
                catch { }
                finally
                {
                    formRef = null;
                }
            }
        }

        // Make the whole area clickable (panel + its children, recursively)
        private void AttachClick(Control c, EventHandler handler)
        {
            c.Click -= handler;  // avoid duplicate subscriptions
            c.Click += handler;

            foreach (Control child in c.Controls)
            {
                AttachClick(child, handler);
            }
        }

        // Centralized host for subforms – shows one at a time
        private void OpenSubForm(Form f)
        {
            if (f == null || f.IsDisposed) return;

            pnlSubForms.SuspendLayout();
            pnlSubForms.Controls.Clear();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            pnlSubForms.Controls.Add(f);
            f.Show();
            f.BringToFront();
            pnlSubForms.ResumeLayout();
        }
    }
}
