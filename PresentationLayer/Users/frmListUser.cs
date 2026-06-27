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
    public partial class frmListUser : Form
    {
        private enum enFilterBy : byte { None = 0, UserID = 1, PersonID = 2, FullName = 3, UserName = 4, IsActive = 5 }
        private enum enIsActiveFilterBy : byte { All = 0, Yes = 1, No = 2 }

        private DataTable _dataTableUsers;
        public frmListUser()
        {
            InitializeComponent();
        }

        private void _FillComboBoxFilters()
        {
            cbIsActiveFilter.DataSource = Enum.GetNames(typeof(enIsActiveFilterBy));
            cbFilter.DataSource = Enum.GetNames(typeof(enFilterBy));
        }
        
        private void _LoadUsersData()
        {
            string[] columnNames = { "UserID", "PersonID", "FullName", "UserName", "IsActive" };
            _dataTableUsers = clsUser.GetAllUsers().DefaultView.ToTable(false, columnNames);
            dgvUsers.DataSource = _dataTableUsers.DefaultView;
        }

        private void _RefreshUsersData()
        {
            _LoadUsersData();

            lblRecordNumber.Text = dgvUsers.RowCount.ToString();
        }
        
        private void _ChangeHeadersDataGridView()
        {
            if (dgvUsers.Rows.Count > 0)
            {
                dgvUsers.Columns[0].HeaderText = "User ID";
                dgvUsers.Columns[0].Width = 110;

                dgvUsers.Columns[1].HeaderText = "Person ID";
                dgvUsers.Columns[1].Width = 120;

                dgvUsers.Columns[2].HeaderText = "Full Name";
                dgvUsers.Columns[2].Width = 350;

                dgvUsers.Columns[3].HeaderText = "UserName";
                dgvUsers.Columns[3].Width = 120;

                dgvUsers.Columns[4].HeaderText = "Is Active";
                dgvUsers.Columns[4].Width = 120;
            }
        }
        private void frmListUser_Load(object sender, EventArgs e)
        {
            _RefreshUsersData();
            
            _FillComboBoxFilters();
            cbFilter.SelectedIndex = (int)enFilterBy.None;
            cbIsActiveFilter.SelectedIndex = (int)enIsActiveFilterBy.All; // is this will fire selectedindexchanged

            _ChangeHeadersDataGridView();
           
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = !((enFilterBy)cbFilter.SelectedIndex == enFilterBy.None || (enFilterBy)cbFilter.SelectedIndex == enFilterBy.IsActive);
            cbIsActiveFilter.Visible = ((enFilterBy)cbFilter.SelectedIndex == enFilterBy.IsActive);

            txtFilter.Text = "";
            cbIsActiveFilter.SelectedIndex = (int)enIsActiveFilterBy.All;

            _ApplyFilter();
        }

        private string _RowIsActiveFilterString(string filteredData)
        {
            switch ((enIsActiveFilterBy)cbIsActiveFilter.SelectedIndex)
            {
                case enIsActiveFilterBy.All:
                    return "";

                case enIsActiveFilterBy.Yes:
                    return "IsActive = 1";

                case enIsActiveFilterBy.No:
                    return "IsActive = 0";

                default:
                    return "";
            }
        }
        private string _RowFilterString(string filteredData)
        {
            if (string.IsNullOrWhiteSpace(filteredData) && !cbIsActiveFilter.Visible) return "";

            switch ((enFilterBy)cbFilter.SelectedIndex)
            {
                case enFilterBy.None:
                    return "";

                case enFilterBy.UserID:
                case enFilterBy.PersonID:
                    return string.Format("[{0}] = {1}", cbFilter.SelectedItem, filteredData);

                case enFilterBy.FullName:
                case enFilterBy.UserName:
                    return string.Format("[{0}] like '{1}%' ", cbFilter.SelectedItem, filteredData);

                case enFilterBy.IsActive:
                    return _RowIsActiveFilterString(filteredData);

                default:
                    return "";
            }

        }
        private void _ApplyFilter()
        {
            _dataTableUsers.DefaultView.RowFilter = _RowFilterString(txtFilter.Text);

            lblRecordNumber.Text = dgvUsers.RowCount.ToString();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            _ApplyFilter();   
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (cbFilter.SelectedIndex == (int)enFilterBy.UserID || cbFilter.SelectedIndex == (int)enFilterBy.PersonID)
            {
                e.Handled = !char.IsDigit(e.KeyChar);
            }
        }

        private void cbIsActiveFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();

            _RefreshUsersData();
        }

        private void tsmAddNewUser_Click(object sender, EventArgs e)
        {
            btnAddNewUser.PerformClick();
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            if (int.TryParse(dgvUsers.CurrentRow.Cells[0].Value.ToString(), out int userID))
            {
                frmAddUpdateUser form = new frmAddUpdateUser(userID);
                form.ShowDialog();

                _RefreshUsersData();
            }
            else
            {
                MessageBox.Show("", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(dgvUsers.CurrentRow.Cells[0].Value.ToString(), out int userID))
            {
                if (clsGlobal.CurrentUser.ID == userID)
                {
                    MessageBox.Show("you Can NOT delete the Current User !", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                clsUser.Delete(userID);
                MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("User is not deleted due to data connected to it.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _RefreshUsersData();
        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            if (int.TryParse(dgvUsers.CurrentRow.Cells[0].Value.ToString(), out int userID))
            {
                frmShowDetailsUser frm = new frmShowDetailsUser(userID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _RefreshUsersData();
        }

        private void tsmSendMail_Click(object sender, EventArgs e)
        {
            MessageBox.Show("this feature not build [stup]");
        }

        private void tsmPhoneCall_Click(object sender, EventArgs e)
        {
            MessageBox.Show("this feature not build [stup]");
        }

        private void tsmChangePassword_Click(object sender, EventArgs e)
        {
            if (int.TryParse(dgvUsers.CurrentRow.Cells[0].Value.ToString(), out int userID))
            {
                frmChangeUserPassword frm = new frmChangeUserPassword(userID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
