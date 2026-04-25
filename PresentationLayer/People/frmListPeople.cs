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
        public frmListPeople()
        {
            InitializeComponent();
        }

        private void _RefreshDataGridViewPoeple()
        {
            dgvPeople.DataSource = clsPeople.GetAllPeople();
        }

        private void frmListPeople_Load(object sender, EventArgs e)
        {
            _RefreshDataGridViewPoeple();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(-1);
            frm.ShowDialog();

            _RefreshDataGridViewPoeple();
        }
    }
}
