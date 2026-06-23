namespace PresentationLayer.Users
{
    partial class frmAddUpdateUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabcontrolAddUpdateUser = new System.Windows.Forms.TabControl();
            this.tabpagePerson = new System.Windows.Forms.TabPage();
            this.tabpageUser = new System.Windows.Forms.TabPage();
            this.chbActive = new System.Windows.Forms.CheckBox();
            this.lblThirdName = new System.Windows.Forms.Label();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.lblSecondName = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.txtUserID = new System.Windows.Forms.TextBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.ctrlPersonCardWithFilterMain = new PresentationLayer.People.Controls.ctrlPersonCardWithFilter();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabcontrolAddUpdateUser.SuspendLayout();
            this.tabpagePerson.SuspendLayout();
            this.tabpageUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTitle.BackColor = System.Drawing.SystemColors.Control;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(253, 17);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(406, 36);
            this.lblTitle.TabIndex = 17;
            this.lblTitle.Text = "---";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabcontrolAddUpdateUser
            // 
            this.tabcontrolAddUpdateUser.Controls.Add(this.tabpagePerson);
            this.tabcontrolAddUpdateUser.Controls.Add(this.tabpageUser);
            this.tabcontrolAddUpdateUser.Location = new System.Drawing.Point(12, 90);
            this.tabcontrolAddUpdateUser.Name = "tabcontrolAddUpdateUser";
            this.tabcontrolAddUpdateUser.SelectedIndex = 0;
            this.tabcontrolAddUpdateUser.Size = new System.Drawing.Size(920, 530);
            this.tabcontrolAddUpdateUser.TabIndex = 18;
            this.tabcontrolAddUpdateUser.SelectedIndexChanged += new System.EventHandler(this.tabcontrolAddUpdateUser_SelectedIndexChanged);
            this.tabcontrolAddUpdateUser.Deselecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabcontrolAddUpdateUser_Deselecting);
            // 
            // tabpagePerson
            // 
            this.tabpagePerson.Controls.Add(this.ctrlPersonCardWithFilterMain);
            this.tabpagePerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabpagePerson.Location = new System.Drawing.Point(4, 25);
            this.tabpagePerson.Name = "tabpagePerson";
            this.tabpagePerson.Padding = new System.Windows.Forms.Padding(3);
            this.tabpagePerson.Size = new System.Drawing.Size(912, 501);
            this.tabpagePerson.TabIndex = 0;
            this.tabpagePerson.Text = "Person";
            this.tabpagePerson.UseVisualStyleBackColor = true;
            // 
            // tabpageUser
            // 
            this.tabpageUser.Controls.Add(this.chbActive);
            this.tabpageUser.Controls.Add(this.lblThirdName);
            this.tabpageUser.Controls.Add(this.lblNationalNo);
            this.tabpageUser.Controls.Add(this.lblSecondName);
            this.tabpageUser.Controls.Add(this.txtConfirmPassword);
            this.tabpageUser.Controls.Add(this.lblFirstName);
            this.tabpageUser.Controls.Add(this.txtPassword);
            this.tabpageUser.Controls.Add(this.txtUserName);
            this.tabpageUser.Controls.Add(this.txtUserID);
            this.tabpageUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabpageUser.Location = new System.Drawing.Point(4, 25);
            this.tabpageUser.Name = "tabpageUser";
            this.tabpageUser.Padding = new System.Windows.Forms.Padding(3);
            this.tabpageUser.Size = new System.Drawing.Size(912, 501);
            this.tabpageUser.TabIndex = 1;
            this.tabpageUser.Text = "User";
            this.tabpageUser.UseVisualStyleBackColor = true;
            // 
            // chbActive
            // 
            this.chbActive.AutoSize = true;
            this.chbActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.chbActive.Location = new System.Drawing.Point(196, 204);
            this.chbActive.Name = "chbActive";
            this.chbActive.Size = new System.Drawing.Size(95, 24);
            this.chbActive.TabIndex = 3;
            this.chbActive.Text = "is Active";
            this.chbActive.UseVisualStyleBackColor = true;
            // 
            // lblThirdName
            // 
            this.lblThirdName.AutoSize = true;
            this.lblThirdName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThirdName.Location = new System.Drawing.Point(32, 161);
            this.lblThirdName.Name = "lblThirdName";
            this.lblThirdName.Size = new System.Drawing.Size(147, 20);
            this.lblThirdName.TabIndex = 28;
            this.lblThirdName.Text = "Confirm Password";
            // 
            // lblNationalNo
            // 
            this.lblNationalNo.AutoSize = true;
            this.lblNationalNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNationalNo.Location = new System.Drawing.Point(106, 38);
            this.lblNationalNo.Name = "lblNationalNo";
            this.lblNationalNo.Size = new System.Drawing.Size(67, 20);
            this.lblNationalNo.TabIndex = 25;
            this.lblNationalNo.Text = "User ID";
            // 
            // lblSecondName
            // 
            this.lblSecondName.AutoSize = true;
            this.lblSecondName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSecondName.Location = new System.Drawing.Point(96, 120);
            this.lblSecondName.Name = "lblSecondName";
            this.lblSecondName.Size = new System.Drawing.Size(83, 20);
            this.lblSecondName.TabIndex = 27;
            this.lblSecondName.Text = "Password";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirmPassword.Location = new System.Drawing.Point(196, 159);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(200, 26);
            this.txtConfirmPassword.TabIndex = 2;
            this.txtConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtConfirmPassword_Validating);
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.Location = new System.Drawing.Point(79, 77);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(94, 20);
            this.lblFirstName.TabIndex = 26;
            this.lblFirstName.Text = "User Name";
            // 
            // txtPassword
            // 
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(196, 120);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(200, 26);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtPassword_Validating);
            // 
            // txtUserName
            // 
            this.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserName.Location = new System.Drawing.Point(196, 77);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(200, 26);
            this.txtUserName.TabIndex = 0;
            this.txtUserName.Validating += new System.ComponentModel.CancelEventHandler(this.txtUserName_Validating);
            // 
            // txtUserID
            // 
            this.txtUserID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserID.Location = new System.Drawing.Point(196, 38);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.ReadOnly = true;
            this.txtUserID.Size = new System.Drawing.Size(200, 26);
            this.txtUserID.TabIndex = 21;
            this.txtUserID.Text = "---";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.Maroon;
            this.btnCancel.Location = new System.Drawing.Point(742, 635);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 36);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Green;
            this.btnSave.Location = new System.Drawing.Point(838, 635);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 36);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ctrlPersonCardWithFilterMain
            // 
            this.ctrlPersonCardWithFilterMain.FilterEnabled = true;
            this.ctrlPersonCardWithFilterMain.Location = new System.Drawing.Point(35, 23);
            this.ctrlPersonCardWithFilterMain.Name = "ctrlPersonCardWithFilterMain";
            this.ctrlPersonCardWithFilterMain.ShowAddPersonButton = false;
            this.ctrlPersonCardWithFilterMain.Size = new System.Drawing.Size(852, 446);
            this.ctrlPersonCardWithFilterMain.TabIndex = 0;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmAddUpdateUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(946, 683);
            this.ControlBox = false;
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tabcontrolAddUpdateUser);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddUpdateUser";
            this.Text = "frmAddUpdateUser";
            this.Load += new System.EventHandler(this.frmAddUpdateUser_Load);
            this.tabcontrolAddUpdateUser.ResumeLayout(false);
            this.tabpagePerson.ResumeLayout(false);
            this.tabpageUser.ResumeLayout(false);
            this.tabpageUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabcontrolAddUpdateUser;
        private System.Windows.Forms.TabPage tabpagePerson;
        private People.Controls.ctrlPersonCardWithFilter ctrlPersonCardWithFilterMain;
        private System.Windows.Forms.TabPage tabpageUser;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblThirdName;
        private System.Windows.Forms.Label lblNationalNo;
        private System.Windows.Forms.Label lblSecondName;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtUserID;
        private System.Windows.Forms.CheckBox chbActive;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}