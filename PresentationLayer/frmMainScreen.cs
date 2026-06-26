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
using BusinessLogicLayer.Classes;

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

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowDetailsUser frm = new frmShowDetailsUser(clsGlobal.CurrentUser.ID);
            frm.Title = "Current User Details";
            frm.ShowDialog();
        }

        private void chnagePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangeUserPassword frm = new frmChangeUserPassword(clsGlobal.CurrentUser.ID);
            frm.ShowDialog();
        }
    }
} 