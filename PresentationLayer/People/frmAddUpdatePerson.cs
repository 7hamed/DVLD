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
    public partial class frmAddUpdatePerson : Form
    {
        private enum enMode { AddPerson = 1, UpdatePerson = 2}

        private enMode _Mode;
        private int _PersonID;
        private clsPeople _Person;

        public frmAddUpdatePerson(int personID)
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
            cbCountry.DataSource = clsCountries.GetListCountries();
            cbCountry.DisplayMember = "Name";
            cbCountry.ValueMember = "ID";

            // set a default value
            cbCountry.SelectedValue = clsCountries.Find("Turkey").ID;
        }

        private void _LoadFormData()
        {

        }

        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            
            
            _RefreshComboBoxCountry();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblDateOfBirth_Click(object sender, EventArgs e)
        {

        }
    }
}
