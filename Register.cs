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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();

            // Gắn sự kiện
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được để trống.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Mật khẩu và xác nhận mật khẩu không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Gọi logic đăng ký (dùng kết nối SYS đã lưu để gọi SP)
                DatabaseManager.RegisterNewUser(username, password);

                // Nếu không có lỗi, đăng ký thành công
                // Đóng form đăng ký để quay lại Đăng nhập
                this.Close();
            }
            catch (Exception ex)
            {
                // Hiển thị lỗi (ví dụ: "User đã tồn tại", "Mật khẩu quá đơn giản"...)
                MessageBox.Show(ex.Message, "Đăng ký thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Đóng form này để quay lại form Login
            this.Close();
        }
    }
}
