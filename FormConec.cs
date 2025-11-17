using System;
using System.Windows.Forms;

using Oracle.ManagedDataAccess.Client;

namespace DoAnNhom_BMCSDL
{
    public partial class FormConec : Form
    {
        public FormConec()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void KetNoi_Load(object sender, EventArgs e)
        {
            // Mặc định chọn SID
            radioSID_CheckedChanged(null, null);
        }

        private void radioSID_CheckedChanged(object sender, EventArgs e)
        {
            txtSID.Enabled = radioSID.Checked;
            txtServiceName.Enabled = !radioSID.Checked;

            if (radioSID.Checked)
            {
                txtSID.BackColor = System.Drawing.Color.White;
                txtServiceName.BackColor = System.Drawing.Color.LightGray;
            }
        }

        private void radioServiceName_CheckedChanged(object sender, EventArgs e)
        {
            txtServiceName.Enabled = radioServiceName.Checked;
            txtSID.Enabled = !radioServiceName.Checked;

            if (radioServiceName.Checked)
            {
                txtServiceName.BackColor = System.Drawing.Color.White;
                txtSID.BackColor = System.Drawing.Color.LightGray;
            }
        }

        private string BuildConnectionString()
        {
            string hostname = txtHostname.Text.Trim();
            string port = txtPort.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string serviceType = "";
            string serviceValue = "";

            if (radioSID.Checked)
            {
                serviceType = "SID";
                serviceValue = txtSID.Text.Trim();
            }
            else
            {
                serviceType = "SERVICE_NAME";
                serviceValue = txtServiceName.Text.Trim();
            }

            string connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={hostname})(PORT={port}))(CONNECT_DATA=({serviceType}={serviceValue})));User Id={username};Password={password};";

            // Thêm SYSDBA nếu được chọn
            if (chkSYSDBA.Checked && username.ToUpper() == "SYS")
            {
                connectionString += "DBA Privilege=SYSDBA;";
            }

            return connectionString;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtHostname.Text))
            {
                MessageBox.Show("Vui lòng nhập Hostname!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHostname.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPort.Text))
            {
                MessageBox.Show("Vui lòng nhập Port!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPort.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Vui lòng nhập Username!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập Password!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (radioSID.Checked && string.IsNullOrWhiteSpace(txtSID.Text))
            {
                MessageBox.Show("Vui lòng nhập SID!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSID.Focus();
                return false;
            }

            if (radioServiceName.Checked && string.IsNullOrWhiteSpace(txtServiceName.Text))
            {
                MessageBox.Show("Vui lòng nhập Service Name!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtServiceName.Focus();
                return false;
            }

            // Kiểm tra SYSDBA chỉ dành cho user SYS
            if (chkSYSDBA.Checked && txtUsername.Text.ToUpper() != "SYS")
            {
                MessageBox.Show("SYSDBA chỉ có thể sử dụng với user SYS!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            string connectionString = BuildConnectionString();

            if (DatabaseManager.TestConnection(connectionString))
            {
                MessageBox.Show("Kết nối thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
   
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            // Bắt buộc phải là SYS
            if (txtUsername.Text.ToUpper() != "SYS" || !chkSYSDBA.Checked)
            {
                MessageBox.Show("Vui lòng kết nối với user SYS và tick chọn SYSDBA để cấu hình hệ thống.",
                    "Yêu cầu quyền Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = BuildConnectionString();
            if (!DatabaseManager.TestConnection(connectionString))
            {
                // Thông báo lỗi đã được hiển thị bên trong TestConnection()
                return;
            }
            try
            {
                // Lấy thông tin để lưu trữ
                string host = txtHostname.Text.Trim();
                string port = txtPort.Text.Trim();
                string user = txtUsername.Text.Trim();
                string pass = txtPassword.Text.Trim();
                string serviceType = radioSID.Checked ? "SID" : "SERVICE_NAME";
                string serviceValue = radioSID.Checked ? txtSID.Text.Trim() : txtServiceName.Text.Trim();

                // === LOGIC MỚI ===
                // Lưu cấu hình Admin vào DatabaseManager
                DatabaseManager.SetAdminConnection(host, port, serviceType, serviceValue, user, pass);

                MessageBox.Show("Đã lưu cấu hình Admin (SYS) thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Chuyển sang Form Login
                this.Hide();
                Login formLogin = new Login();
                formLogin.ShowDialog();
                this.Close(); // Đóng FormConec sau khi FormLogin đóng
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



   

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}