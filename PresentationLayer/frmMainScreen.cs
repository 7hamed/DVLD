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
using PresentationLayer.People;
using PresentationLayer.Users;

namespace PresentationLayer
{
    public partial class frmMainScreen : Form
    {
        public frmMainScreen()
        {
            InitializeComponent();
        }
       
       private void tsmiPeople_Click(object sender, EventArgs e)
       {
            frmListPeople frm = new frmListPeople();
            frm.ShowDialog();
       }

        private void tsmiUsers_Click(object sender, EventArgs e)
        {
            frmListUser frm = new frmListUser();
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsUser.Logout();
            this.Close();
        }
    }
} 