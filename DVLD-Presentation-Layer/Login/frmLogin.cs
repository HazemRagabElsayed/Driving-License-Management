using DVLDBusinessLayer;
using MySolution.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;


namespace MySolution
{
    public partial class frmLogin : Form
    {

        


        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser CurrentUser = clsUser.Find(txtUserName.Text, clsGlobal.ComputeHashing(txtPassword.Text));

            if (CurrentUser == null)
            {
                MessageBox.Show("Invalid UserName/Password", "Wrong Credintials"
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!CurrentUser.IsActive)
            {
                MessageBox.Show("your account is deactivated" +
                        ", please contact your admin", "Account need Activation"
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (chkRememberLogin.Checked)
            {

                clsGlobal.RememberUserNameAndPassword(CurrentUser.UserName, CurrentUser.Password);

            }
            else
            {
                clsGlobal.DeleteValueNameFromRegistry("UserName");
                clsGlobal.DeleteValueNameFromRegistry("Password");
            }

            clsGlobal.CurrentUser = CurrentUser;

            frmMain frmMain = new frmMain(this);
            frmMain.Show();
            this.Hide();

        }


        private void frmLogin_Load(object sender, EventArgs e)
        {
            string UserName = "";
            string Password = "";


            if(clsGlobal.GetStoredCredentials(ref UserName, ref Password))
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;
                chkRememberLogin.Checked = true;
            }
            else
            {
                chkRememberLogin.Checked = false;
            }

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.BackColor = PictureBox.DefaultBackColor;
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.BackColor = SystemColors.ControlDark;
        }
    }
}
