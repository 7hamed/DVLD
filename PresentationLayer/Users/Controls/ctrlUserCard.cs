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

namespace PresentationLayer.Users.Controls
{
    public partial class ctrlUserCard : UserControl
    {
        public clsPerson SelectedPersonInfo { get { return ctrlPersonCard1.SelectedPersonInfo; } }
        private clsUser _User;
        public clsUser SelectedUserInfo { get { return _User; } }
        public bool IsUserExists { get; private set; }

        public ctrlUserCard()
        {
            InitializeComponent();

            _FillDefaultData();
        }

        private void _FillDefaultData()
        {
            ctrlPersonCard1.Clear();

            string defaultString = "???";
            
            lblUserID.Text = defaultString;
            lblUserName.Text = defaultString;
            lblIsActive.Text = defaultString;
        }

        private void ctrlUserCard_Load(object sender, EventArgs e)
        {
//nothing
        }

        private void _FillUserData()
        {
            ctrlPersonCard1.LoadPersonData(_User.PersonInfo.ID);

            lblUserID.Text = _User.ID.ToString();
            lblUserName.Text = _User.UserName;
            lblIsActive.Text = (_User.isActive ? "YES" : "NO");
            lblIsActive.ForeColor = (_User.isActive ? Color.Green : Color.Red);
        }

        public bool LoadUserData(int userID)
        {
            _User = clsUser.Find(userID);

            if (_User != null)
            {
                _FillUserData();
                IsUserExists = true;
            }
            else
            {
                MessageBox.Show($"User with [{userID}] ID NOT found", "ERROR");
                IsUserExists = false;
            }

            return IsUserExists;
        }

        public bool LoadUserData(string userName)
        {
            _User = clsUser.Find(userName);

            if (_User != null)
            {
                _FillUserData();
                IsUserExists = true;
            }
            else
            {
                MessageBox.Show($"User with [{userName}] UserName NOT found", "ERROR");
                IsUserExists = false;
            }

            return IsUserExists;
        }

    }
}
