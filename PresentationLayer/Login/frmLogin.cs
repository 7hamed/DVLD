using BusinessLogicLayer;
using BusinessLogicLayer.Classes;
using PresentationLayer.Properties;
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

namespace PresentationLayer.Login
{
    public partial class frmLogin : Form
    {
        private string UserName { get { return txtUserName.Text.Trim(); } }
        private string Password { get { return txtPassword.Text.Trim(); } }

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void _LoginButtonPressedStyle()
        {
            btnLogin.Text = "Loging in...";
            btnLogin.BackColor = Color.Khaki;
        }
        private void _LoginButtonReleasedStyle()
        {
            btnLogin.Text = "Login";
            btnLogin.BackColor = SystemColors.Control;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser.enLoginResult result = clsUser.Login(UserName, Password);

            _LoginButtonPressedStyle();
            btnLogin.Refresh();

            switch (result)
            {
                case clsUser.enLoginResult.UserNameError:
                case clsUser.enLoginResult.PasswordError:
                    MessageBox.Show("Invalid UserName / Password", "ERROR");
                    break;

                case clsUser.enLoginResult.NotActive:
                    MessageBox.Show("User is NOT Active, please contact with your manager.");
                    break;

                case clsUser.enLoginResult.Successful:

                    clsSettingsManager.RememberUserNameAndPassword((chbRememberMe.Checked ? UserName : ""), Password);
                    frmMainScreen frm = new frmMainScreen(this);
                    this.Hide();
                    frm.ShowDialog();
                    break;

                default:
                    MessageBox.Show("something happend wrong");
                    break;
            }

            _LoginButtonReleasedStyle();

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;

            txtUserName.Text = "";
            txtPassword.Text = "";
            chbRememberMe.Checked = false;

            string userName = "";
            string password = "";
            if (clsSettingsManager.GetStoredCredential(ref userName, ref password))
            {
                txtUserName.Text = userName;
                txtPassword.Text = password;
                chbRememberMe.Checked = true;
            }

        }

        private void frmLogin_Shown(object sender, EventArgs e)
        {
            btnLogin.Focus();
        }
    }
}
