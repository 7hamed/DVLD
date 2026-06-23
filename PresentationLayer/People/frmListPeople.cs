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

namespace PresentationLayer.People
{
    public partial class frmListPeople : Form
    {
        private enum enFilterBy : byte { None = 0, PersonID = 1, NationalNo = 2, FirstName = 3, SecondName = 4, ThirdName = 5, LastName = 6, Nationality = 7, Gender = 8, Phone = 9, Email = 10};
        private enum enGender : byte { Male = 0, Female = 1};

        private DataTable _DataTablePeople;

        public frmListPeople()
        {
            InitializeComponent();
        }

        private void _loadPeopleData()
        {
            string[] columnsName = { "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName", "DateOfBirth", "GenderCaption", "CountryName", "Phone", "Email"};
            _DataTablePeople = clsPerson.GetAllPeople().DefaultView.ToTable(false, columnsName);

            dgvPeople.DataSource = _DataTablePeople.DefaultView;
        }

        private void _RefreshPoepleData()
        {
            // store last filter status
            int filterIndex = cbFilter.SelectedIndex;
            string filterString = txtFilter.Text;

            _loadPeopleData();

            // load last filter status
            cbFilter.SelectedIndex = filterIndex;
            txtFilter.Text = filterString;
            if(filterIndex != (int)enFilterBy.None) 
                _ApplyFilter();

            lblRecordNumber.Text = dgvPeople.RowCount.ToString();
        }

        private void _FillFilterByComboBoxData()
        {
            cbFilter.Items.Add("None");
            cbFilter.Items.Add("Person ID");
            cbFilter.Items.Add("National No");
            cbFilter.Items.Add("First Name");
            cbFilter.Items.Add("Second Name");
            cbFilter.Items.Add("Third Name");
            cbFilter.Items.Add("Last Name");
            cbFilter.Items.Add("Nationality");
            cbFilter.Items.Add("Gender");
            cbFilter.Items.Add("Phone");
            cbFilter.Items.Add("Email");
        }

        private void _ChangeHeadersDataGridView()
        {
            if (dgvPeople.RowCount > 0)
            {
                dgvPeople.Columns[0].HeaderText = "Person ID";
                dgvPeople.Columns[0].Width = 100;

                dgvPeople.Columns[1].HeaderText = "National No.";
                dgvPeople.Columns[1].Width = 120;

                dgvPeople.Columns[2].HeaderText = "First Name";
                dgvPeople.Columns[2].Width = 120;

                dgvPeople.Columns[3].HeaderText = "Second Name";
                dgvPeople.Columns[3].Width = 140;

                dgvPeople.Columns[4].HeaderText = "Third Name";
                dgvPeople.Columns[4].Width = 120;

                dgvPeople.Columns[5].HeaderText = "Last Name";
                dgvPeople.Columns[5].Width = 120;

                dgvPeople.Columns[6].HeaderText = "Date Of Birth";
                dgvPeople.Columns[6].Width = 120;

                dgvPeople.Columns[7].HeaderText = "Gender";
                dgvPeople.Columns[7].Width = 80;

                dgvPeople.Columns[8].HeaderText = "Nationality";
                dgvPeople.Columns[8].Width = 120;

                dgvPeople.Columns[9].HeaderText = "Phone";
                dgvPeople.Columns[9].Width = 120;

                dgvPeople.Columns[10].HeaderText = "Email";
                dgvPeople.Columns[10].Width = 170;


            }
        }
        private void frmListPeople_Load(object sender, EventArgs e)
        {
            _RefreshPoepleData();

            _FillFilterByComboBoxData();
            cbFilter.SelectedIndex = (int)enFilterBy.None;
            txtFilter.Visible = (cbFilter.SelectedIndex != (int)enFilterBy.None);

            _ChangeHeadersDataGridView();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson form = new frmAddUpdatePerson(-1);
            form.ShowDialog();

            _RefreshPoepleData();
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            if (int.TryParse(dgvPeople.CurrentRow.Cells[0].Value.ToString(), out int personID))
            {
                frmAddUpdatePerson form = new frmAddUpdatePerson(personID);
                form.ShowDialog();

                _RefreshPoepleData();
            }
            else
            {
                MessageBox.Show("there is problem happen, maybe in database");
            }
        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {
            int personID = (int)dgvPeople.CurrentRow.Cells[0].Value;
            if (!clsPerson.Delete(personID))
            {
                MessageBox.Show($"Person with [ {personID} ] ID, NOT Deleted.\nit has Data linked to it");
            }

            _RefreshPoepleData();
        }

        private void tsmAddNewPerson_Click(object sender, EventArgs e)
        {
            btnAddPerson.PerformClick();
        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            frmShowDetailsPerson form = new frmShowDetailsPerson((int)dgvPeople.CurrentRow.Cells[0].Value);
            form.ShowDialog();

            //_RefreshPoepleData(); // no need to refresh, but if the system in paralel use, there is need to refresh any time...
        }


        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Text = "";
            txtFilter.Visible = (cbFilter.SelectedIndex != (int)enFilterBy.None);

            _ApplyFilter();
        }

        private string _RowFilterString(string filteredData)
        {
            if (filteredData.Trim() == "")
                return "";

            switch (cbFilter.SelectedIndex)
            {
                case (int)enFilterBy.None:
                    return "";

                case (int)enFilterBy.PersonID:
                    return $"PersonID = {filteredData} ";

                case (int)enFilterBy.NationalNo:
                    return $"NationalNo like '{filteredData}%' ";

                case (int)enFilterBy.FirstName:
                    return $"FirstName like '{filteredData}%' ";

                case (int)enFilterBy.SecondName:
                    return $"SecondName like '{filteredData}%' ";

                case (int)enFilterBy.ThirdName:
                    return $"ThirdName like '{filteredData}%' ";

                case (int)enFilterBy.LastName:
                    return $"LastName like '{filteredData}%' ";

                case (int)enFilterBy.Nationality:
                    return $"CountryName like '{filteredData}%' ";

                case (int)enFilterBy.Gender:
                    return $"GenderCaption like '{filteredData}%' ";

                case (int)enFilterBy.Phone:
                    return $"Phone like '{filteredData}%' ";

                case (int)enFilterBy.Email:
                    return $"Email like '{filteredData}%' ";

                default:
                    return "";
            }

        }

        private void _ApplyFilter()
        {
            _DataTablePeople.DefaultView.RowFilter = _RowFilterString(txtFilter.Text);

            lblRecordNumber.Text = dgvPeople.RowCount.ToString();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }


        private bool _isCharAllowToWrite(char c) // i need to change this, becuz its over engineering :)
        {
            if (c == '\'') return false;

            bool FiltersNotAllowDigits = (
                cbFilter.SelectedIndex == (int)enFilterBy.FirstName ||
                cbFilter.SelectedIndex == (int)enFilterBy.SecondName ||
                cbFilter.SelectedIndex == (int)enFilterBy.ThirdName ||
                cbFilter.SelectedIndex == (int)enFilterBy.LastName
                );
            bool isDigitAllowToWrite = !(char.IsDigit(c) && FiltersNotAllowDigits);


            bool FiltersNotAllowLetters = (
                cbFilter.SelectedIndex == (int)enFilterBy.Phone ||
                cbFilter.SelectedIndex == (int)enFilterBy.PersonID
                );
            bool isLetterAllowToWrite = !(char.IsLetter(c) && FiltersNotAllowLetters);


            bool FiltersNotAllowPunctuation = ! (// all filters except
                cbFilter.SelectedIndex == (int)enFilterBy.Email ||
                cbFilter.SelectedIndex == (int)enFilterBy.None
                );
            bool isPunctuationAllowToWrite = !(char.IsPunctuation(c) && FiltersNotAllowPunctuation);


            return (isDigitAllowToWrite && isLetterAllowToWrite && isPunctuationAllowToWrite);
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!_isCharAllowToWrite(e.KeyChar))
            {
                e.Handled = true;
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            frmFindPerson form = new frmFindPerson();
            form.ShowDialog();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void pbPersonImage_Click(object sender, EventArgs e)
        {

        }
    }
}
