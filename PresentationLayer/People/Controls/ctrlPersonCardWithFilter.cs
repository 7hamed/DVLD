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

namespace PresentationLayer.People.Controls
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        private enum enFilterBy { PersonID = 0, NationalNo = 1}

        private clsPerson _Person;
        public clsPerson SelectedPersonInfo { get { return _Person; } }
        public int PersonID { get; private set; }


        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        private void _FillFilterByComboBox()
        {
            cbFilterBy.Items.Add("PersonID");
            cbFilterBy.Items.Add("NationalNo");
        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            _FillFilterByComboBox();

            cbFilterBy.SelectedIndex = 0;
            txtFilter.Text = "";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            switch (cbFilterBy.SelectedIndex)
            {
                case (int)enFilterBy.PersonID:
                    if (int.TryParse(txtFilter.Text, out int personID))
                    {
                        ctrlPersonCardMain.LoadPersonData(personID);
                    }
                    else
                    {
                        MessageBox.Show("Invalid Person ID. Please enter a valid numeric ID.", "ERROR");
                    }
                    break;

                case (int)enFilterBy.NationalNo:
                    ctrlPersonCardMain.LoadPersonData(txtFilter.Text.Trim());
                    break;
            }

        }

        private void _SaveDataPersonID(int id)
        {
            PersonID = id;
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson form = new frmAddUpdatePerson();
            form.DataBack += _SaveDataPersonID;
            form.ShowDialog();

            cbFilterBy.SelectedIndex = (int)enFilterBy.PersonID;
            txtFilter.Text = PersonID.ToString();
            btnSearch.PerformClick();
        }


        private bool _isCharAllowToWrite(char c)
        {
            bool FiltersNotAllowLetter = cbFilterBy.SelectedIndex == (int)enFilterBy.PersonID;
            bool isLetterAllowToWrite = !(char.IsLetter(c) && FiltersNotAllowLetter);

            bool isCharAllow = !char.IsPunctuation(c);

            return isLetterAllowToWrite && isCharAllow;
        }
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!_isCharAllowToWrite(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
