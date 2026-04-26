using BusinessLogicLayer;
using PresentationLayer.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.People
{
    public partial class frmAddUpdatePerson : Form
    {
        private enum enMode { AddPerson = 1, UpdatePerson = 2}
        private enum enGender { Male = 0, Female = 1 } // enum for gender, to make the code more readable

        private enMode _Mode;
        private int _PersonID;
        private clsPerson _Person;
        private string _LastImagePathGUID;

        public frmAddUpdatePerson(int personID = -1)
        {
            InitializeComponent();

            _PersonID = personID;

            if (_PersonID == -1)
            {
                _Mode = enMode.AddPerson;
            }
            else
            {
                _Mode = enMode.UpdatePerson;
            }
        }

        private void _RefreshComboBoxCountry()
        {
            cbCountry.DataSource = clsCountry.GetListCountries();
            cbCountry.DisplayMember = "Name";
            cbCountry.ValueMember = "ID";
        }

        private void _AddPersonFormMode()
        {
            this.Text = "Add New Person";
            lblTitle.Text = "Add New Person";

            txtID.Text = "? ? ?";
            txtNationalNo.Text = "";
            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
            rbMale.Checked = false;
            rbFemale.Checked = false;
            _SetImage(null);
            btnSetImage.BackgroundImage = null;
            cbCountry.SelectedValue = clsCountry.Find("Turkey").ID; // set country by default : turkey
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";

        }

        private void _SetImage(string imagePath)
        {
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                btnSetImage.Visible = false;
                pbImage.ImageLocation = imagePath;  // !! check if the file is Image like PNG, JPNG
                pbImage.Visible = true;
                btnRmoveImage.Visible = true;
            }
            else
            {
                btnSetImage.Visible = true;
                pbImage.ImageLocation = null;
                pbImage.Visible = false;
                btnRmoveImage.Visible = false;
            }
        }


        private void _UpdatePersonFormMode()
        {
            this.Text = "Update Person";
            lblTitle.Text = "Update Person";

            txtID.Text = _Person.ID.ToString();
            txtNationalNo.Text = _Person.NationalNo;
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            dtpDateOfBirth.Value = _Person.DateOfBirth;
            _SetImage(_Person.ImagePath);
            cbCountry.SelectedValue = _Person.NationalityCountryID;
            txtPhone.Text = _Person.Phone;
            txtEmail.Text = _Person.Email;
            txtAddress.Text = _Person.Address;
            
            if (_Person.Gender == (byte)enGender.Male)
            {
                rbMale.Checked = true;
                rbFemale.Checked = false;
                //btnSetImage.BackgroundImage = Resources.MalePerson;
            }
            else
            {
                rbMale.Checked = false;
                rbFemale.Checked = true;
                //btnSetImage.BackgroundImage = Resources.FemalePerson;
            }
        }

        private void _RefreshFormData()
        {
            _RefreshComboBoxCountry();

            switch (_Mode)
            {
                case enMode.AddPerson:
                    _Person = new clsPerson(); // new person
                    _AddPersonFormMode();
                    _LastImagePathGUID = null;
                    break;

                case enMode.UpdatePerson:
                    _Person = clsPerson.Find(_PersonID);
                    if (_Person == null)
                    {
                        MessageBox.Show($"Person with [ {_PersonID} ] ID is not Exists");
                        this.Close();
                    }
                    _UpdatePersonFormMode();
                    _LastImagePathGUID = _Person.ImagePath;
                    break;
            }
        }

        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18); // youngest person year is 18
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-150); // oldest person years is 150


            _RefreshFormData();

        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;

            if (File.Exists(pbImage.ImageLocation))
                _Person.ImagePath = pbImage.ImageLocation;
            else
                _Person.ImagePath = "";


            if (rbFemale.Checked)
                _Person.Gender = (byte)enGender.Female;
            else
                _Person.Gender = (byte)enGender.Male;

            _Person.NationalityCountryID = (int)cbCountry.SelectedValue;
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();

            if (_Person.Save())
            {
                MessageBox.Show($"Save Person Successfully, ID = {_Person.ID}");
                _Mode = enMode.UpdatePerson;
            }
            else
            {
                MessageBox.Show("Person NOT save", "ERROR");
                return;
            }

            _PersonID = _Person.ID;
            _RefreshFormData();

        }

        private void btnSetImage_Click(object sender, EventArgs e)
        {
            if (ofdImage.ShowDialog() == DialogResult.OK)
            {
                _SetImage(ofdImage.FileName);
            }
            else
            {
                _SetImage(null);
            }
        }

        private void btnRmoveImage_Click(object sender, EventArgs e)
        {
            _SetImage(null);
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            btnSetImage.BackgroundImage = Resources.MalePerson;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            btnSetImage.BackgroundImage = Resources.FemalePerson;
        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                e.Cancel = true;
                errpAddUpdatePerson.SetError(txt, "This field is required!");
            }
            else
            {
                e.Cancel = false;
                errpAddUpdatePerson.SetError(txt, null);
            }

        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                e.Cancel = true;
                errpAddUpdatePerson.SetError(txt, "This field is required!");
            }
            else if (clsPerson.Exists(txt.Text))
            {
                e.Cancel = true;
                errpAddUpdatePerson.SetError(txt, "this NationalNo. is already used");

                if (_Mode == enMode.UpdatePerson && _Person.NationalNo == txt.Text)
                {
                    e.Cancel = false;
                    errpAddUpdatePerson.SetError(txt, null);
                }
            }
            else
            {
                e.Cancel = false;
                errpAddUpdatePerson.SetError(txt, null);
            }

        }

        private bool isValidEmail(string email)
        {
            bool hasDot = false;
            bool hasAt = false;
            bool hasSpace = false;

            for (int i = email.Length - 1; i >= 0; i--)
            {
                if (email[i] == '.')
                {
                    hasDot = true;
                    continue;
                }

                if (email[i] == '@')
                {
                    hasAt = true;
                    break;
                }

                if (email[i] == ' ')
                {
                    hasSpace = true;
                    break;
                }
            }

            return hasDot && hasAt && !hasSpace;
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                e.Cancel = false;
                errpAddUpdatePerson.SetError(txt, null);
                return;
            }

            if(!isValidEmail(txt.Text))
            {
                e.Cancel = true;
                errpAddUpdatePerson.SetError(txt, "Email format not correct");
            }
            else
            {
                e.Cancel = false;
                errpAddUpdatePerson.SetError(txt, null);
            }
        }
    }
}

/*
 * 
 * [X] validation
 * [] image GUID save
 * [] delete
 * [] show details
 * 
 * 
 */
