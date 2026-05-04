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
            ctrlPersonCardMain.LoadPersonData(id);
        }

        public frmShowDetailsPerson(string nationalNo)
        {
            InitializeComponent();
            ctrlPersonCardMain.LoadPersonData(nationalNo);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
