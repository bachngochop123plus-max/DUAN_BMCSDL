using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnNhom_BMCSDL
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

 
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.linkRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkRegister_LinkClicked);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Gọi logic đăng nhập user (tạo chuỗi kết nối tạm thời)
            if (DatabaseManager.AttemptUserLogin(username, password))
            {
                MessageBox.Show($"Đăng nhập thành công! Chào {username}");

                // PHÂN QUYỀN - Nếu là SYS thì mở Dashboard
                if (username.ToUpper() == "SYS")
                {
                    this.Hide();
                    frmAdminDashboard dashboard = new frmAdminDashboard();
                    dashboard.ShowDialog();
                    this.Close();
                }
                else
                {
                    // Mở form chính cho user thường
                    // frmUserMain userForm = new frmUserMain();
                    // userForm.ShowDialog();
                    MessageBox.Show("User thường - Đang phát triển...");
                }
            }
          
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở form Đăng ký
            this.Hide();
            Register formRegister = new Register();
            formRegister.ShowDialog();
            this.Show(); // Hiển thị lại form Login khi form Register đóng
        }
    }
}
