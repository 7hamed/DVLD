using BusinessLogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Users
{
    public partial class frmChangeUserPassword : Form
    {
        private clsUser _User;

        public frmChangeUserPassword(int userID)
        {
            InitializeComponent();

            ctrlUserCard1.LoadUserData(userID);
        }

        public frmChangeUserPassword(string userName)
        {
            InitializeComponent();

            ctrlUserCard1.LoadUserData(userName);
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _ResetDefuaultData()
        {
            txtNewPassword.Text = "";
            txtCurrentPassword.Text = "";
            txtConfirmNewPassword.Text = "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            if (txtCurrentPassword.Text.Trim() != _User.Password)
            {
                MessageBox.Show("Current Password NOT correct !", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _User.Password = txtNewPassword.Text.Trim();

            if (_User.Save())
            {
                MessageBox.Show("Password changed Successfully.");
                ctrlUserCard1.LoadUserData(_User.ID);
            }
            else
            {
                MessageBox.Show("Password NOT changed !", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _ResetDefuaultData();
        }

        private void TextBox_EmptyValidation(object sender, CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                errorProvider1.SetError(txt, "This field is required.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txt, "");
                e.Cancel = false;
            }

        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmNewPassword.Text))
            {
                errorProvider1.SetError(txtConfirmNewPassword, "This field is required.");
                e.Cancel = true;
            }
            else if(txtConfirmNewPassword.Text.Trim() != txtNewPassword.Text.Trim())
            {
                errorProvider1.SetError(txtConfirmNewPassword, "the Password its not same !");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtConfirmNewPassword, "");
                e.Cancel = false;
            }
        }

        private void frmChangeUserPassword_Load(object sender, EventArgs e)
        {
            if (!ctrlUserCard1.IsUserExists)
                this.Close();

            _User = ctrlUserCard1.SelectedUserInfo;
            _ResetDefuaultData();
        }
    }
} 