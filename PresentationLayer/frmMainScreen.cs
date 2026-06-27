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
using PresentationLayer.Login;
using System.Runtime.InteropServices;

namespace PresentationLayer
{
    public partial class frmMainScreen : Form
    {
        private bool _SignOut;
        private frmLogin _frmLogin;
        public frmMainScreen(frmLogin frm)
        {
            InitializeComponent();

            _SignOut = false;
            _frmLogin = frm;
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
            clsGlobal.CurrentUser.Logout();
            _frmLogin.Show();
            _SignOut = true;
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

        private void frmMainScreen_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_SignOut)
                _frmLogin.Close();
        }

    }
} 