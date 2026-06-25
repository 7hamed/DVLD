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

        struct stUserInfo 
        {
            public bool RememberMe;
            public string UserName;
            public string Password;
        }

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = new clsUser(); // new user with empty data. for close the program
            this.Close();
        }

        static private string _UserInfoToString(stUserInfo userInfo)
        {
            return userInfo.RememberMe + ";" + userInfo.UserName + ";" + userInfo.Password;
        }

        static private stUserInfo _StringToUserInfo(string[] data)
        {
            return new stUserInfo {RememberMe = bool.Parse(data[0]), UserName = data[1], Password = data[2] };
        }

        static private string[] _SplitUserInfoDataString(string data)
        {
            return data.Split(';');            
        }

        private void _SaveUserDataToRememberMe()
        {
            stUserInfo userinfo = new stUserInfo { RememberMe = chbRememberMe.Checked, UserName = clsGlobal.CurrentUser.UserName, Password = clsGlobal.CurrentUser.Password };

            File.WriteAllText(clsAppConfig.RememberMeFilePath, _UserInfoToString(userinfo));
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
                    MessageBox.Show("Invalid UserName");
                    break;

                case clsUser.enLoginResult.PasswordError:
                    MessageBox.Show("Invalid Password");
                    break;

                case clsUser.enLoginResult.NotActive:
                    MessageBox.Show("User is NOT Active, please contact with your manager.");
                    break;

                case clsUser.enLoginResult.Successful:
                    _SaveUserDataToRememberMe();
                    this.Close();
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
            
            string userInfoString = File.ReadAllText(clsAppConfig.RememberMeFilePath);
            stUserInfo userInfo = _StringToUserInfo(_SplitUserInfoDataString(userInfoString));

            if (userInfo.RememberMe)
            {
                txtUserName.Text = userInfo.UserName;
                txtPassword.Text = userInfo.Password;
                chbRememberMe.Checked = userInfo.RememberMe;
            }
            else
            {
                txtUserName.Text = "";
                txtPassword.Text = "";
                chbRememberMe.Checked = false;
            }

        }
    }
}
