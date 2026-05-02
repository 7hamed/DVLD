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

        private void _RefreshPoepleData()
        {
            string[] columnsName = { "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName", "DateOfBirth", "GenderCaption", "CountryName", "Phone", "Email", "Address"};
            
            _DataTablePeople = clsPerson.GetAllPeople().DefaultView.ToTable(false, columnsName);
            _DataTablePeople.Columns["GenderCaption"].ColumnName = "Gender";

            dgvPeople.DataSource = _DataTablePeople.DefaultView;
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

        private void frmListPeople_Load(object sender, EventArgs e)
        {
            _RefreshPoepleData();
           // dgvPeople.DataSource = _DataTablePeople.DefaultView; // this is just point to the view, just one time
            
            _FillFilterByComboBoxData();
            cbFilter.SelectedIndex = (int)enFilterBy.None;

            txtFilter.Visible = (cbFilter.SelectedIndex != (int)enFilterBy.None);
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

            _RefreshPoepleData(); // no need to refresh, but if the system in paralel use, there is need to refresh any time...
        }


        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Text = "";
            txtFilter.Visible = (cbFilter.SelectedIndex != (int)enFilterBy.None);

            _RefreshPoepleData();
        }

        private string _RowFilterString(string filteredData)
        {
            if (filteredData == "")
                return "";

            switch (cbFilter.SelectedIndex)
            {
                case (int)enFilterBy.None:
                    return "";

                case (int)enFilterBy.PersonID:
                    return $"PersonID = {filteredData} ";

                case (int)enFilterBy.NationalNo:
                    return $"NationalNo like '%{filteredData}%' ";

                case (int)enFilterBy.FirstName:
                    return $"FirstName like '%{filteredData}%' ";

                case (int)enFilterBy.SecondName:
                    return $"SecondName like '%{filteredData}%' ";

                case (int)enFilterBy.ThirdName:
                    return $"ThirdName like '%{filteredData}%' ";

                case (int)enFilterBy.LastName:
                    return $"LastName like '%{filteredData}%' ";

                case (int)enFilterBy.Nationality:
                    return $"NationalityCountryID = {filteredData} ";

                case (int)enFilterBy.Gender:
                    return $"Gender like '{filteredData}%' ";

                case (int)enFilterBy.Phone:
                    return $"Phone like '%{filteredData}%' ";

                case (int)enFilterBy.Email:
                    return $"Email like '%{filteredData}%' ";

                default:
                    return "";
            }

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            DataView dv = _DataTablePeople.DefaultView;

            dv.RowFilter = _RowFilterString(txtFilter.Text);

            dgvPeople.DataSource = dv;
        }


        private bool _isCharAllowToWrite(char c)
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
    }
}
