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
            dgvPeople.DataSource = clsPerson.GetAllPeople();
        }

        private void frmListPeople_Load(object sender, EventArgs e)
        {
            _RefreshDataGridViewPoeple();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson form = new frmAddUpdatePerson(-1);
            form.ShowDialog();

            _RefreshDataGridViewPoeple();
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            if (int.TryParse(dgvPeople.CurrentRow.Cells[0].Value.ToString(), out int personID))
            {
                frmAddUpdatePerson form = new frmAddUpdatePerson(personID);
                form.ShowDialog();

                _RefreshDataGridViewPoeple();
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

            _RefreshDataGridViewPoeple();
        }

        private void tsmAddNewPerson_Click(object sender, EventArgs e)
        {
            btnAddPerson.PerformClick();
        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            frmShowDetailsPerson form = new frmShowDetailsPerson((int)dgvPeople.CurrentRow.Cells[0].Value);
            form.ShowDialog();

            _RefreshDataGridViewPoeple(); // no need to refresh, but if the system in paralel use, there is need to refresh any time...
        }
    }
}
