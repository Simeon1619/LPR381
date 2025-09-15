using System;
using System.Linq;
using System.Windows.Forms;

namespace LPR381_Project_Group_V14_Forms_App.View.SubForms
{
    public partial class frmUpload : Form
    {
        public frmUpload()
        {
            InitializeComponent();
        }


        public void LoadInput(string path, string content)
        {
            if (IsDisposed) return;

            var lbl = this.Controls.Find("lblPath", true).FirstOrDefault() as Label;
            var rtb = this.Controls.Find("rtbInput", true).FirstOrDefault() as RichTextBox;

            if (lbl != null)
                lbl.Text = string.IsNullOrWhiteSpace(path) ? "File Path:" : "File Path: " + path;

            if (rtb != null)
                rtb.Text = content ?? string.Empty;
        }

        private void frmUpload_Load(object sender, EventArgs e)
        {
            var lbl = this.Controls.Find("lblPath", true).FirstOrDefault() as Label;
            if (lbl != null && string.IsNullOrWhiteSpace(lbl.Text))
                lbl.Text = "File Path:";
        }
    }
}
