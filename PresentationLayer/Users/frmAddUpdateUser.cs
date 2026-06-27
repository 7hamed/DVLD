using BusinessLogicLayer;
using BusinessLogicLayer.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Users
{
    public partial class frmAddUpdateUser : Form
    {
        //enum enTabPage : byte { PersonInfo = 0, UserInfo = 1 }
        enum enMode : byte { AddUser = 1, UpdateUser = 2 }

        private enMode _mode;
        private int _userID;
        private clsUser _user;

        public frmAddUpdateUser()
        {
            InitializeComponent();

            _userID = -1;
            _mode = enMode.AddUser;
        }

        public frmAddUpdateUser(int userID)
        {
            InitializeComponent();

            _userID = userID;
            _mode = enMode.UpdateUser;
        }

        private void _NextButtonStyle()
        {
            btnSave.Text = "Next";
            btnSave.BackColor = SystemColors.Control;
            this.AcceptButton = null;
        }

        private void _SaveButtonStyle()
        {
            btnSave.Text = "Save";
            btnSave.BackColor = Color.FromArgb(128, 255, 128);
            this.AcceptButton = btnSave;
        }

        private void _ChangeButtonStyle()
        {
            if (tabcontrolAddUpdateUser.SelectedTab == tabpagePerson)
                _NextButtonStyle();
            else
                _SaveButtonStyle();
        }

        private void _ResetDefaultValues()
        {
            if (_mode == enMode.UpdateUser)
            {
                lblTitle.Text = "Update User";
                this.Text = "Update User";
                tabcontrolAddUpdateUser.SelectedTab = tabpageUser;
                ctrlPersonCardWithFilterMain.FilterEnabled = false;

            }
            else
            {
                lblTitle.Text = "Add New User";
                this.Text = "Add New User";
                tabcontrolAddUpdateUser.SelectedTab = tabpagePerson;
                ctrlPersonCardWithFilterMain.FilterEnabled = true;
            }

            txtUserID.Text = "? ? ?";
            txtUserName.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            chbActive.Checked = true;
            ctrlPersonCardWithFilterMain.ShowAddPersonButton = true;
        }

        private void _FillUserData()
        {
            _user = clsUser.Find(_userID);
            if (_user == null)
            {
                MessageBox.Show("the userID is not exists, form closing...");
                this.Close();
            }

            ctrlPersonCardWithFilterMain.LoadPersonData(_user.PersonInfo.ID);

            txtUserID.Text = _user.ID.ToString();
            txtUserName.Text = _user.UserName;
            txtPassword.Text = _user.Password;
            txtConfirmPassword.Text = _user.Password;
            chbActive.Checked = _user.isActive;

            tabcontrolAddUpdateUser.SelectedTab = tabpageUser;//delete this, becuz in resetdefaultvalues we do this , dont repeat your self
        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
            _user = new clsUser(); // new user

            if (_mode == enMode.UpdateUser)
                _FillUserData();

            _ChangeButtonStyle();
            ctrlPersonCardWithFilterMain.FilterFocus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool _isNextButtonValid()
        {
            if (_mode == enMode.UpdateUser) return true;

            if (!ctrlPersonCardWithFilterMain.isPersonExist)
            {
                MessageBox.Show("the person is not exist, please select valid person.");
                return false;
            }

            if (clsPerson.HasUser(ctrlPersonCardWithFilterMain.PersonID))
            {
                MessageBox.Show("this person has user account, please choise another person.");
                return false;
            }

            return true;
        }

        private void _NextButtonPerformClick()
        {
            if (_isNextButtonValid())
                tabcontrolAddUpdateUser.SelectedIndex++;
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (btnSave.Text == "Next") // if the btn in Next mode
            {
                _NextButtonPerformClick();
                return;
            }

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _user.PersonInfo = ctrlPersonCardWithFilterMain.SelectedPersonInfo;
            _user.UserName = txtUserName.Text;
            _user.Password = txtPassword.Text; // validate if the txtConfirmPasswo == txtPassword
            _user.isActive = chbActive.Checked;

            if (_user.Save())
            {
                MessageBox.Show($"Save User Successfully, UserID = {_user.ID}");
                _mode = enMode.UpdateUser;
            }
            else
            {
                MessageBox.Show("User NOT save", "ERROR");
                return;
            }

            _ResetDefaultValues();
            _userID = _user.ID;
            clsGlobal.CurrentUser = _user; // update the CurrentUser 
            _FillUserData();

        }

        private void tabcontrolAddUpdateUser_Deselecting(object sender, TabControlCancelEventArgs e)
        {
            if (tabcontrolAddUpdateUser.SelectedTab == tabpagePerson)
            {
                if (!_isNextButtonValid())
                    e.Cancel = true;
            }
        }

        private void tabcontrolAddUpdateUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ChangeButtonStyle();            
        }

        private void _ValidatingEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "This field is required !");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txt, "");
            }
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
             TextBox txt = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "This field is required !");
            }
            else if ((txt.Text.Trim() != _user.UserName) && clsUser.Exists(txt.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "this UserName is already exists !");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txt, "");
            }

        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            _ValidatingEmptyTextBox(sender, e);
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            _ValidatingEmptyTextBox(sender, e);

            TextBox txt = (TextBox)sender;
            if (txtConfirmPassword.Text.Trim() != txtPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "Password must be Same.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txt, "");
            }

        }
    }
}
