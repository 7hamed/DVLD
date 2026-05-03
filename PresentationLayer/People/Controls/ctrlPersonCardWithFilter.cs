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
        public event Action<int> OnPersonSelected;
        protected virtual void PersonSelected(int personID)
        {
            //Action<int> handler = OnPersonSelected;
            //if (handler != null)
            //{
            //    handler(personID); 
            //} // both code do same thing

            OnPersonSelected?.Invoke(personID);
        }

        private enum enFilterBy { PersonID = 0, NationalNo = 1}

        public bool ShowAddPersonButton
        {
            get { return btnAddPerson.Visible; }
            set { btnAddPerson.Visible = value; }
        }

        public bool FilterEnabled
        {
            get { return gbFilter.Enabled; }
            set { gbFilter.Enabled = value; }
        }

        public clsPerson SelectedPersonInfo { get { return ctrlPersonCardMain.SelectedPersonInfo; } }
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

        private bool _FindPerson()
        {
            switch (cbFilterBy.SelectedIndex)
            {
                case (int)enFilterBy.PersonID:
                    if (int.TryParse(txtFilter.Text.Trim(), out int personID))
                    {
                        return ctrlPersonCardMain.LoadPersonData(personID);
                    }
                    else
                    {
                        MessageBox.Show("Invalid Person ID. Please enter a valid numeric ID.", "ERROR");
                        return false;
                    }


                case (int)enFilterBy.NationalNo:
                    return ctrlPersonCardMain.LoadPersonData(txtFilter.Text.Trim());

                default:
                    return false;

            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            bool isFound = _FindPerson();

            if (isFound && FilterEnabled) // fire the event
            {
                PersonSelected(this.SelectedPersonInfo.ID);
            }

        }

        private void _SaveDataPersonID(int id)
        {
            PersonID = id;
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            PersonID = -1;
            frmAddUpdatePerson form = new frmAddUpdatePerson();
            form.DataBack += _SaveDataPersonID;
            form.ShowDialog();

            if (PersonID != -1)
            {
                cbFilterBy.SelectedIndex = (int)enFilterBy.PersonID;
                txtFilter.Text = PersonID.ToString();
                btnSearch.PerformClick();
            }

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
            if (e.KeyChar == ((char)Keys.Enter))
                btnSearch.PerformClick();

            if (!_isCharAllowToWrite(e.KeyChar))
            {
                e.Handled = true;
            }
        }



    }
}
