using System;
using System.Windows.Forms;
using System.Drawing;

namespace DoAnNhom_BMCSDL
{
    partial class FormConec
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelHostname = new System.Windows.Forms.Label();
            this.labelPort = new System.Windows.Forms.Label();
            this.labelUsername = new System.Windows.Forms.Label();
            this.labelPassword = new System.Windows.Forms.Label();
            this.labelServiceType = new System.Windows.Forms.Label();
            this.txtHostname = new System.Windows.Forms.TextBox();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtServiceName = new System.Windows.Forms.TextBox();
            this.txtSID = new System.Windows.Forms.TextBox();
            this.radioSID = new System.Windows.Forms.RadioButton();
            this.radioServiceName = new System.Windows.Forms.RadioButton();
            this.chkSYSDBA = new System.Windows.Forms.CheckBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupServiceType = new System.Windows.Forms.GroupBox();
            this.groupServiceType.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(250, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(304, 31);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "KẾT NỐI ORACLE DB";
            // 
            // labelHostname
            // 
            this.labelHostname.AutoSize = true;
            this.labelHostname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelHostname.Location = new System.Drawing.Point(50, 70);
            this.labelHostname.Name = "labelHostname";
            this.labelHostname.Size = new System.Drawing.Size(91, 20);
            this.labelHostname.TabIndex = 1;
            this.labelHostname.Text = "Hostname:";
            // 
            // labelPort
            // 
            this.labelPort.AutoSize = true;
            this.labelPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelPort.Location = new System.Drawing.Point(50, 110);
            this.labelPort.Name = "labelPort";
            this.labelPort.Size = new System.Drawing.Size(45, 20);
            this.labelPort.TabIndex = 2;
            this.labelPort.Text = "Port:";
            // 
            // labelUsername
            // 
            this.labelUsername.AutoSize = true;
            this.labelUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelUsername.Location = new System.Drawing.Point(50, 150);
            this.labelUsername.Name = "labelUsername";
            this.labelUsername.Size = new System.Drawing.Size(91, 20);
            this.labelUsername.TabIndex = 3;
            this.labelUsername.Text = "Username:";
            // 
            // labelPassword
            // 
            this.labelPassword.AutoSize = true;
            this.labelPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelPassword.Location = new System.Drawing.Point(50, 190);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new System.Drawing.Size(88, 20);
            this.labelPassword.TabIndex = 4;
            this.labelPassword.Text = "Password:";
            // 
            // labelServiceType
            // 
            this.labelServiceType.AutoSize = true;
            this.labelServiceType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelServiceType.Location = new System.Drawing.Point(50, 230);
            this.labelServiceType.Name = "labelServiceType";
            this.labelServiceType.Size = new System.Drawing.Size(111, 20);
            this.labelServiceType.TabIndex = 5;
            this.labelServiceType.Text = "Service Type:";
            // 
            // txtHostname
            // 
            this.txtHostname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtHostname.Location = new System.Drawing.Point(180, 67);
            this.txtHostname.Name = "txtHostname";
            this.txtHostname.Size = new System.Drawing.Size(450, 26);
            this.txtHostname.TabIndex = 1;
            this.txtHostname.Text = "localhost";
            // 
            // txtPort
            // 
            this.txtPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtPort.Location = new System.Drawing.Point(180, 107);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(100, 26);
            this.txtPort.TabIndex = 2;
            this.txtPort.Text = "1521";
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtUsername.Location = new System.Drawing.Point(180, 147);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(200, 26);
            this.txtUsername.TabIndex = 3;
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtPassword.Location = new System.Drawing.Point(180, 187);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(200, 26);
            this.txtPassword.TabIndex = 4;
            // 
            // txtServiceName
            // 
            this.txtServiceName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtServiceName.Location = new System.Drawing.Point(144, 49);
            this.txtServiceName.Name = "txtServiceName";
            this.txtServiceName.Size = new System.Drawing.Size(200, 26);
            this.txtServiceName.TabIndex = 6;
            this.txtServiceName.Text = "XEPDB1";
            // 
            // txtSID
            // 
            this.txtSID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtSID.Location = new System.Drawing.Point(120, 20);
            this.txtSID.Name = "txtSID";
            this.txtSID.Size = new System.Drawing.Size(200, 26);
            this.txtSID.TabIndex = 5;
            this.txtSID.Text = "xe";
            // 
            // radioSID
            // 
            this.radioSID.AutoSize = true;
            this.radioSID.Checked = true;
            this.radioSID.Location = new System.Drawing.Point(20, 21);
            this.radioSID.Name = "radioSID";
            this.radioSID.Size = new System.Drawing.Size(57, 22);
            this.radioSID.TabIndex = 0;
            this.radioSID.TabStop = true;
            this.radioSID.Text = "SID:";
            this.radioSID.UseVisualStyleBackColor = true;
            this.radioSID.CheckedChanged += new System.EventHandler(this.radioSID_CheckedChanged);
            // 
            // radioServiceName
            // 
            this.radioServiceName.AutoSize = true;
            this.radioServiceName.Location = new System.Drawing.Point(20, 51);
            this.radioServiceName.Name = "radioServiceName";
            this.radioServiceName.Size = new System.Drawing.Size(126, 22);
            this.radioServiceName.TabIndex = 1;
            this.radioServiceName.Text = "Service Name:";
            this.radioServiceName.UseVisualStyleBackColor = true;
            this.radioServiceName.CheckedChanged += new System.EventHandler(this.radioServiceName_CheckedChanged);
            // 
            // chkSYSDBA
            // 
            this.chkSYSDBA.AutoSize = true;
            this.chkSYSDBA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.chkSYSDBA.Location = new System.Drawing.Point(400, 150);
            this.chkSYSDBA.Name = "chkSYSDBA";
            this.chkSYSDBA.Size = new System.Drawing.Size(99, 24);
            this.chkSYSDBA.TabIndex = 7;
            this.chkSYSDBA.Text = "SYSDBA";
            this.chkSYSDBA.UseVisualStyleBackColor = true;
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.SteelBlue;
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Location = new System.Drawing.Point(180, 350);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(150, 40);
            this.btnConnect.TabIndex = 8;
            this.btnConnect.Text = "Kết nối";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnTest
            // 
            this.btnTest.BackColor = System.Drawing.Color.Green;
            this.btnTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnTest.ForeColor = System.Drawing.Color.White;
            this.btnTest.Location = new System.Drawing.Point(350, 350);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(150, 40);
            this.btnTest.TabIndex = 9;
            this.btnTest.Text = "Test Connection";
            this.btnTest.UseVisualStyleBackColor = false;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Silver;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancel.Location = new System.Drawing.Point(520, 350);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click_1);
            // 
            // groupServiceType
            // 
            this.groupServiceType.Controls.Add(this.radioSID);
            this.groupServiceType.Controls.Add(this.radioServiceName);
            this.groupServiceType.Controls.Add(this.txtSID);
            this.groupServiceType.Controls.Add(this.txtServiceName);
            this.groupServiceType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.groupServiceType.Location = new System.Drawing.Point(180, 230);
            this.groupServiceType.Name = "groupServiceType";
            this.groupServiceType.Size = new System.Drawing.Size(350, 85);
            this.groupServiceType.TabIndex = 5;
            this.groupServiceType.TabStop = false;
            // 
            // FormConec
            // 
            this.ClientSize = new System.Drawing.Size(700, 420);
            this.Controls.Add(this.groupServiceType);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.chkSYSDBA);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.txtHostname);
            this.Controls.Add(this.labelServiceType);
            this.Controls.Add(this.labelPassword);
            this.Controls.Add(this.labelUsername);
            this.Controls.Add(this.labelPort);
            this.Controls.Add(this.labelHostname);
            this.Controls.Add(this.labelTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormConec";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kết nối Oracle Database";
            this.Load += new System.EventHandler(this.KetNoi_Load);
            this.groupServiceType.ResumeLayout(false);
            this.groupServiceType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }



        private Label labelTitle;
        private Label labelHostname;
        private Label labelPort;
        private Label labelUsername;
        private Label labelPassword;
        private Label labelServiceType;
        private TextBox txtHostname;
        private TextBox txtPort;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtServiceName;
        private TextBox txtSID;
        private RadioButton radioSID;
        private RadioButton radioServiceName;
        private CheckBox chkSYSDBA;
        private Button btnConnect;
        private Button btnTest;
        private Button btnCancel;
        private GroupBox groupServiceType;
    }
}