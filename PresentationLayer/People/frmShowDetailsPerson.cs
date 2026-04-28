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
    public partial class frmShowDetailsPerson : Form
    {
        private int _PersonID;
        public frmShowDetailsPerson(int id)
        {
            InitializeComponent();

            _PersonID = id;
        }

        private void frmShowDetailsPerson_Load(object sender, EventArgs e)
        {
            ctrlPersonCardMain.LoadPersonData(_PersonID);

            llEditPerson.Visible = ctrlPersonCardMain.isPersonExist;
        }

        private void llEditPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson form = new frmAddUpdatePerson(_PersonID);
            form.ShowDialog();

            ctrlPersonCardMain.LoadPersonData(_PersonID);
        }
    }
}
