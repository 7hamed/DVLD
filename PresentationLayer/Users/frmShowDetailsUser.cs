using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Users
{
    public partial class frmShowDetailsUser : Form
    {
        public string Title { get { return lblTitle.Text; } set { lblTitle.Text = value; } }
        public frmShowDetailsUser(int userID)
        {
            InitializeComponent();
            Title = "User Details";

            ctrlUserCard1.LoadUserData(userID);
        }
        
        public frmShowDetailsUser(string userName)
        {
            InitializeComponent();

            ctrlUserCard1.LoadUserData(userName);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowDetailsUser_Load(object sender, EventArgs e)
        {
            if (!ctrlUserCard1.IsUserExists)
                this.Close();
        }
    }
}
