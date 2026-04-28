using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLogicLayer;
using PresentationLayer.Properties;

namespace PresentationLayer.People
{
    public partial class ctrlPersonCard : UserControl
    {
        private enum enGender { Male = 0, Female = 1}

        private clsPerson _Person;
        public bool isPersonExist { get; set; }

        public ctrlPersonCard()
        {
            InitializeComponent();

        }

        private void _FillPersonData()
        {
            lblID.Text = _Person.ID.ToString();
            lblName.Text = _Person.FullName();
            lblNationalNo.Text = _Person.NationalNo;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToString("MM/dd/yyyy");
            lblGender.Text = (_Person.Gender == (byte)enGender.Male ? "Male" : "Female");
            lblAddress.Text = _Person.Address;

            lblCountry.Text = clsCountry.Find(_Person.NationalityCountryID).Name;
            lblPhone.Text = _Person.Phone;
            lblEmail.Text = _Person.Email;

            pbImage.ImageLocation = _Person.ImagePath;
        }

        private void _FillNotExistData()
        {
            const string NotFound = "???";

            lblID.Text = NotFound;
            lblName.Text = NotFound;
            lblNationalNo.Text = NotFound;
            lblDateOfBirth.Text = NotFound;
            lblGender.Text = NotFound;
            lblAddress.Text = NotFound;

            lblCountry.Text = NotFound;
            lblPhone.Text = NotFound;
            lblEmail.Text = NotFound;

            pbImage.Image = Resources.NotFoundPersonImage;
        }

        private void ctrlPersonCard_Load(object sender, EventArgs e)
        {
            _FillNotExistData();
        }

        public bool LoadPersonData(int id)
        {
            isPersonExist = ((_Person = clsPerson.Find(id)) != null);

            lblID.Text = id.ToString();

            if (isPersonExist)
            {
                _FillPersonData();
            }
            else
            {
                MessageBox.Show($"Person with [ {id} ] ID NOT Found.");
            }

            return isPersonExist;
        }
    }
}
