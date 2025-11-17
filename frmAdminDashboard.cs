using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;

namespace DoAnNhom_BMCSDL
{
    public partial class frmAdminDashboard : Form
    {
        private readonly OracleConnection _connection;
   
        public frmAdminDashboard()
        {
            InitializeComponent();
            this.FormClosing += FrmAdminDashboard_FormClosing;
            // Kiểm tra quyền - chỉ SYS mới được vào
            if (DatabaseManager.CurrentUsername.ToUpper() != "SYS")
            {
                MessageBox.Show("Chỉ user SYS mới được truy cập Admin Dashboard!",
                              "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            _connection = new OracleConnection(DatabaseManager.CurrentUserConnectionString);
            LoadAllData();
            SetupEventHandlers();

            lblWelcome.Text = $"Chào SYS - {DateTime.Now:dd/MM/yyyy HH:mm}";
        }

        private void LoadPDBList()
        {
            if (!DatabaseManager.IsCDB) return;

            try
            {
                DataTable pdbList = DatabaseManager.GetPDBList();
                // Có thể xử lý danh sách PDB ở đây nếu cần
                Console.WriteLine($"Loaded {pdbList.Rows.Count} PDBs");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load PDB list: {ex.Message}");
            }
        }

        private void SetupEventHandlers()
        {
            // ==========================================================
            // === KHỐI CODE MỚI CẦN THÊM VÀO ĐÂY ===
            // Gắn sự kiện cho Tab Phân Quyền (DAC)
            this.tabPhanQuyen.Enter += new System.EventHandler(this.tabPhanQuyen_Enter);
            this.cmbSchemas.SelectedIndexChanged += new System.EventHandler(this.cmbSchemas_SelectedIndexChanged);
            this.cmbTables.SelectedIndexChanged += new System.EventHandler(this.cmbGrantee_Or_Table_SelectedIndexChanged);
            this.cmbGrantee.SelectedIndexChanged += new System.EventHandler(this.cmbGrantee_Or_Table_SelectedIndexChanged);
            this.chkSelect.Click += new System.EventHandler(this.chkPrivilege_Click);
            this.chkInsert.Click += new System.EventHandler(this.chkPrivilege_Click);
            this.chkUpdate.Click += new System.EventHandler(this.chkPrivilege_Click);
            this.chkDelete.Click += new System.EventHandler(this.chkPrivilege_Click);
            this.chkWithGrant.Click += new System.EventHandler(this.chkPrivilege_Click_WithGrant);


            // Nút Apply (có thể dùng hoặc không)
            this.btnApplyPrivs.Click += new System.EventHandler(this.btnApplyPrivs_Click);

            // Panel tra cứu
            this.cmbCheckGrantee.SelectedIndexChanged += new System.EventHandler(this.cmbCheckGrantee_SelectedIndexChanged);
            // === HẾT KHỐI CODE MỚI ===
            //Tab event cho cdb/pbd 
            btnSwitchContainer.Click += (s, e) => SwitchContainer();
            btnShowPDBs.Click += (s, e) => ShowPDBList();
            // Tab Users
            btnRefreshUsers.Click += (s, e) => LoadUsers();
            btnUnlockUser.Click += (s, e) => UnlockSelectedUser();
            btnResetPassword.Click += (s, e) => ResetUserPassword();
            btnDeleteUser.Click += (s, e) => DeleteSelectedUser();
            btnExportUsers.Click += BtnExportUsers_Click;
            btnAssignProfileInUserTab.Click += btn_AssignProFile_Click; // THÊM DÒNG NÀY

            // Tab Tablespace
            btnRefreshTablespace.Click += (s, e) => LoadTablespaces();
            btnCreateTablespace.Click += (s, e) => CreateTablespace();
            btnDropTablespace.Click += (s, e) => DropTablespace();

            // Tab Profile
            btnRefreshProfiles.Click += (s, e) => LoadProfiles();
            btnCreateProfile.Click += (s, e) => CreateProfile();
            btnDropProfile.Click += (s, e) => DropProfile();
            btnAssignProfile.Click += (s, e) => AssignProfileToUser();
            listProfiles.SelectedIndexChanged += ListProfiles_SelectedIndexChanged;

            // Tab Session
            btnRefreshSessions.Click += (s, e) => LoadSessions();
            btnKillSession.Click += (s, e) => KillSelectedSession();

            // Tab System - ĐÃ SỬA: chỉ dùng btnRunQuery
            btnRunQuery.Click += (s, e) => ExecuteCustomQuery();

            // Timer refresh sessions
            timerSessionRefresh.Tick += (s, e) => { if (tabControl1.SelectedTab == tabSession) LoadSessions(); };
            timerSessionRefresh.Start();
        }

        // HIỂN THỊ THÔNG TIN CONTAINER
        private void UpdateContainerInfo()
        {
            if (DatabaseManager.IsCDB)
            {
                lblContainerInfo.Text = $"CDB Mode - Container: {DatabaseManager.CurrentContainer}";
                lblContainerInfo.ForeColor = Color.Blue;
                lblContainerInfo.Visible = true;
                btnSwitchContainer.Visible = true;
                btnShowPDBs.Visible = true;
            }
            else
            {
                lblContainerInfo.Text = "Non-CDB Mode";
                lblContainerInfo.ForeColor = Color.Green;
                lblContainerInfo.Visible = true;
                btnSwitchContainer.Visible = false;
                btnShowPDBs.Visible = false;
            }
        }

        private void FrmAdminDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerSessionRefresh.Stop();
            if (_connection?.State == ConnectionState.Open)
                _connection.Close();
        }

        // CHUYỂN ĐỔI CONTAINER
        private void SwitchContainer()
        {
            if (!DatabaseManager.IsCDB) return;

            string containerName = ShowInputDialog("Nhập tên container (PDB) muốn chuyển đến:", "PDB_NAME");
            if (string.IsNullOrEmpty(containerName)) return;

            if (DatabaseManager.SwitchContainer(containerName))
            {
                UpdateContainerInfo();
                MessageBox.Show($"Đã chuyển sang container: {containerName}\nVui lòng refresh dữ liệu.",
                              "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadProfilesForUserTab()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(DatabaseManager.CurrentUserConnectionString))
                {
                    conn.Open();

                    // NẾU ĐANG TRONG CDB MODE VÀ CÓ CONTAINER TARGET, THỰC HIỆN SWITCH
                    if (DatabaseManager.IsCDB && !string.IsNullOrEmpty(DatabaseManager.CurrentContainer) &&
                        DatabaseManager.CurrentContainer != "CDB$ROOT")
                    {
                        string switchSql = $"ALTER SESSION SET CONTAINER = \"{DatabaseManager.CurrentContainer}\"";
                        using (OracleCommand switchCmd = new OracleCommand(switchSql, conn))
                        {
                            switchCmd.ExecuteNonQuery();
                        }
                    }

                    string sql = @"SELECT DISTINCT profile 
                          FROM dba_profiles 
                          WHERE profile != 'DEFAULT'
                          ORDER BY profile";

                    OracleCommand cmd = new OracleCommand(sql, conn);
                    OracleDataReader reader = cmd.ExecuteReader();

                    cmbProfilesInUserTab.Items.Clear();
                    cmbProfilesInUserTab.Items.Add("DEFAULT"); // Thêm profile mặc định

                    while (reader.Read())
                    {
                        cmbProfilesInUserTab.Items.Add(reader["profile"].ToString());
                    }

                    if (cmbProfilesInUserTab.Items.Count > 0)
                        cmbProfilesInUserTab.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load profiles: {ex.Message}");
            }
        }

        // HIỂN THỊ DANH SÁCH PDB
        private void ShowPDBList()
        {
            if (!DatabaseManager.IsCDB) return;

            DataTable pdbList = DatabaseManager.GetPDBList();
            if (pdbList.Rows.Count > 0)
            {
                Form pdbForm = new Form()
                {
                    Text = "Danh sách PDBs",
                    Size = new Size(600, 400),
                    StartPosition = FormStartPosition.CenterParent
                };

                DataGridView dgv = new DataGridView()
                {
                    Dock = DockStyle.Fill,
                    DataSource = pdbList,
                    ReadOnly = true
                };

                pdbForm.Controls.Add(dgv);
                pdbForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Không có PDB nào hoặc không thể truy cập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadAllData()
        {
            try
            {
                _connection.Open();

                // HIỂN THỊ THÔNG TIN CONTAINER
                UpdateContainerInfo();

                LoadUsers();
                LoadTablespaces();
                LoadProfiles();
                LoadSessions();
                LoadSystemInfo();

                // THÊM: Load profiles cho combobox trong tab Users
                LoadProfilesForUserTab();

                // NẾU LÀ CDB, LOAD DANH SÁCH PDB
                if (DatabaseManager.IsCDB)
                {
                    LoadPDBList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }
        }

        // ==================== USERS MANAGEMENT ====================
        private void LoadUsers()
        {
            try
            {
                // TẠO CONNECTION MỚI cho mỗi lần load
                using (OracleConnection conn = new OracleConnection(DatabaseManager.CurrentUserConnectionString))
                {
                    conn.Open();

                    // NẾU ĐANG TRONG CDB MODE VÀ CÓ CONTAINER TARGET, THỰC HIỆN SWITCH
                    if (DatabaseManager.IsCDB && !string.IsNullOrEmpty(DatabaseManager.CurrentContainer) &&
                        DatabaseManager.CurrentContainer != "CDB$ROOT")
                    {
                        // ĐẢM BẢO CHÚNG TA ĐANG Ở CONTAINER ĐÚNG - THÊM DẤU NHÁY KÉP
                        string switchSql = $"ALTER SESSION SET CONTAINER = \"{DatabaseManager.CurrentContainer}\"";
                        using (OracleCommand switchCmd = new OracleCommand(switchSql, conn))
                        {
                            switchCmd.ExecuteNonQuery();
                        }
                    }

                    string sql;
                    if (DatabaseManager.IsCDB && DatabaseManager.CurrentContainer != "CDB$ROOT")
                    {
                        // TRONG PDB: chỉ xem users local - KHÔNG CÓ COLUMN 'common'
                        sql = @"SELECT username, account_status, profile, 
                       default_tablespace, temporary_tablespace,
                       created, lock_date, expiry_date
                FROM dba_users 
                WHERE username NOT IN ('SYS','SYSTEM')
                ORDER BY username";
                    }
                    else if (DatabaseManager.IsCDB && DatabaseManager.CurrentContainer == "CDB$ROOT")
                    {
                        // TRONG CDB$ROOT: xem tất cả users (có column 'common') - SỬA LỖI CHÍNH TẢ
                        sql = @"SELECT username, account_status, profile, 
                       default_tablespace, temporary_tablespace,  -- SỬA: default_tablespace
                       created, lock_date, expiry_date,
                       common
                FROM dba_users 
                WHERE username NOT IN ('SYS','SYSTEM')
                ORDER BY username";
                    }
                    else
                    {
                        // Non-CDB: xem tất cả users
                        sql = @"SELECT username, account_status, profile, 
                       default_tablespace, temporary_tablespace,
                       created, lock_date, expiry_date
                FROM dba_users 
                WHERE username NOT IN ('SYS','SYSTEM')
                ORDER BY username";
                    }

                    OracleDataAdapter da = new OracleDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvUsers.DataSource = dt;
                    lblUserCount.Text = $"Tổng số: {dt.Rows.Count} users";

                    // Highlight locked accounts
                    foreach (DataGridViewRow row in dgvUsers.Rows)
                    {
                        string status = row.Cells["ACCOUNT_STATUS"].Value?.ToString() ?? "";
                        if (status.Contains("LOCKED"))
                        {
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        }
                        else if (status.Contains("EXPIRED"))
                        {
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                            row.DefaultCellStyle.ForeColor = Color.OrangeRed;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải users: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UnlockSelectedUser()
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn user cần mở khóa!");
                return;
            }

            string username = dgvUsers.CurrentRow.Cells["USERNAME"].Value.ToString();

            try
            {
                using (OracleConnection adminConn = new OracleConnection(DatabaseManager.AdminConnectionString))
                {
                    adminConn.Open();

                    // THÊM: Chuyển container nếu cần
                    if (DatabaseManager.IsCDB && !string.IsNullOrEmpty(DatabaseManager.CurrentContainer) &&
                        DatabaseManager.CurrentContainer != "CDB$ROOT")
                    {
                        string switchSql = $"ALTER SESSION SET CONTAINER = \"{DatabaseManager.CurrentContainer}\"";
                        using (OracleCommand switchCmd = new OracleCommand(switchSql, adminConn))
                        {
                            switchCmd.ExecuteNonQuery();
                        }
                    }

                    string sql = $"ALTER USER {username} ACCOUNT UNLOCK";
                    using (OracleCommand cmd = new OracleCommand(sql, adminConn))
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"Đã mở khóa user {username}");
                        LoadUsers();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở khóa: {ex.Message}");
            }
        }

        private void ResetUserPassword()
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn user cần reset password!");
                return;
            }

            string username = dgvUsers.CurrentRow.Cells["USERNAME"].Value.ToString();
            string newPassword = ShowInputDialog($"Nhập mật khẩu mới cho {username}:", "123456");
            if (string.IsNullOrEmpty(newPassword)) return;

            try
            {
                // ✅ DÙNG ADMIN CONNECTION VÀ XỬ LÝ CONTAINER
                using (OracleConnection adminConn = new OracleConnection(DatabaseManager.AdminConnectionString))
                {
                    adminConn.Open();

                    // QUAN TRỌNG: Chuyển đến container đúng trước khi reset password
                    if (DatabaseManager.IsCDB && !string.IsNullOrEmpty(DatabaseManager.CurrentContainer) &&
                        DatabaseManager.CurrentContainer != "CDB$ROOT")
                    {
                        string switchSql = $"ALTER SESSION SET CONTAINER = \"{DatabaseManager.CurrentContainer}\"";
                        using (OracleCommand switchCmd = new OracleCommand(switchSql, adminConn))
                        {
                            switchCmd.ExecuteNonQuery();
                        }
                    }

                    string sql = $"ALTER USER {username} IDENTIFIED BY {newPassword}";
                    using (OracleCommand cmd = new OracleCommand(sql, adminConn))
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"Đã reset password cho {username}");
                        LoadUsers(); // Refresh danh sách
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi reset password: {ex.Message}");
            }
        }

        // HÀM THAY THẾ InputBox - KHÔNG DÙNG Microsoft.VisualBasic
        private string ShowInputDialog(string text, string defaultValue)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Nhập thông tin",
                StartPosition = FormStartPosition.CenterScreen
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, Width = 350 };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 350, Text = defaultValue };
            Button confirmation = new Button() { Text = "OK", Left = 280, Width = 80, Top = 80, DialogResult = DialogResult.OK };

            confirmation.Click += (sender, e) => { prompt.Close(); };
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        private void DeleteSelectedUser()
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn user cần xóa!");
                return;
            }

            string username = dgvUsers.CurrentRow.Cells["USERNAME"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn XÓA user {username}?\nTất cả dữ liệu của user sẽ bị mất!",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // ✅ DÙNG ADMIN CONNECTION VÀ XỬ LÝ CONTAINER
                    using (OracleConnection adminConn = new OracleConnection(DatabaseManager.AdminConnectionString))
                    {
                        adminConn.Open();

                        // QUAN TRỌNG: Chuyển đến container đúng trước khi xóa user
                        if (DatabaseManager.IsCDB && !string.IsNullOrEmpty(DatabaseManager.CurrentContainer) &&
                            DatabaseManager.CurrentContainer != "CDB$ROOT")
                        {
                            string switchSql = $"ALTER SESSION SET CONTAINER = \"{DatabaseManager.CurrentContainer}\"";
                            using (OracleCommand switchCmd = new OracleCommand(switchSql, adminConn))
                            {
                                switchCmd.ExecuteNonQuery();
                            }
                        }

                        string sql = $"DROP USER {username} CASCADE";
                        using (OracleCommand cmd = new OracleCommand(sql, adminConn))
                        {
                            cmd.ExecuteNonQuery();
                            MessageBox.Show($"Đã xóa user {username}");
                            LoadUsers(); // Refresh danh sách
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa user: {ex.Message}");
                }
            }
        }

        // ==================== TABLESPACE MANAGEMENT ====================
        private void LoadTablespaces()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(DatabaseManager.CurrentUserConnectionString))
                {
                    conn.Open();

                    // Switch container nếu cần
                    if (DatabaseManager.IsCDB && !string.IsNullOrEmpty(DatabaseManager.CurrentContainer) &&
                        DatabaseManager.CurrentContainer != "CDB$ROOT")
                    {
                        string switchSql = $"ALTER SESSION SET CONTAINER = \"{DatabaseManager.CurrentContainer}\"";
                        using (OracleCommand switchCmd = new OracleCommand(switchSql, conn))
                        {
                            switchCmd.ExecuteNonQuery();
                        }
                    }

                    string sql;
                    if (DatabaseManager.IsCDB && DatabaseManager.CurrentContainer != "CDB$ROOT")
                    {
                        // TRONG PDB: Sử dụng dba_tablespaces nếu có quyền, nếu không dùng user_tablespaces
                        try
                        {
                            sql = @"SELECT tablespace_name, status, contents, 
                                   extent_management, allocation_type
                            FROM dba_tablespaces 
                            ORDER BY tablespace_name";
                        }
                        catch
                        {
                            sql = @"SELECT tablespace_name, status, contents, 
                                   extent_management, allocation_type
                            FROM user_tablespaces 
                            ORDER BY tablespace_name";
                        }
                    }
                    else
                    {
                        // TRONG CDB$ROOT hoặc Non-CDB
                        sql = @"SELECT tablespace_name, status, contents, 
                               extent_management, allocation_type
                        FROM dba_tablespaces 
                        ORDER BY tablespace_name";
                    }

                    OracleDataAdapter da = new OracleDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTablespace.DataSource = dt;
                    lblTablespaceCount.Text = $"Tổng: {dt.Rows.Count} tablespaces";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải tablespace: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateTablespace()
        {
            string name = ShowInputDialog("Tên tablespace mới:", "TS_");
            if (string.IsNullOrEmpty(name)) return;

            string size = ShowInputDialog("Kích thước (MB):", "100");
            if (string.IsNullOrEmpty(size)) return;

            try
            {
                _connection.Open();
                string sql = $@"CREATE TABLESPACE {name}
                           DATAFILE '{name}.DBF' SIZE {size}M
                           AUTOEXTEND ON NEXT 50M MAXSIZE 2G";

                using (OracleCommand cmd = new OracleCommand(sql, _connection))
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Đã tạo tablespace {name}");
                    LoadTablespaces();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tạo tablespace: {ex.Message}");
            }
            finally
            {
                _connection.Close();
            }
        }

        private string ShowQuotaDialog()
        {
            Form prompt = new Form()
            {
                Width = 300,
                Height = 180,
                Text = "Chọn Quota",
                StartPosition = FormStartPosition.CenterParent
            };

            Label label = new Label()
            {
                Text = "Chọn dung lượng tối đa:",
                Location = new Point(10, 10),
                Width = 250
            };

            ComboBox comboQuota = new ComboBox()
            {
                Location = new Point(10, 40),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Thêm các lựa chọn quota
            comboQuota.Items.Add("10M");
            comboQuota.Items.Add("50M");
            comboQuota.Items.Add("100M");
            comboQuota.Items.Add("500M");
            comboQuota.Items.Add("1G");
            comboQuota.Items.Add("UNLIMITED");

            comboQuota.SelectedIndex = 2; // Mặc định chọn 100M

            Button btnOK = new Button()
            {
                Text = "OK",
                Location = new Point(120, 80),
                DialogResult = DialogResult.OK
            };

            Button btnCancel = new Button()
            {
                Text = "Cancel",
                Location = new Point(200, 80),
                DialogResult = DialogResult.Cancel
            };

            prompt.Controls.Add(label);
            prompt.Controls.Add(comboQuota);
            prompt.Controls.Add(btnOK);
            prompt.Controls.Add(btnCancel);

            prompt.AcceptButton = btnOK;
            prompt.CancelButton = btnCancel;

            return prompt.ShowDialog() == DialogResult.OK ? comboQuota.SelectedItem.ToString() : "";
        }

        private string ShowTablespaceSelectionDialog()
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 200,
                Text = "Chọn Tablespace",
                StartPosition = FormStartPosition.CenterParent
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = "Chọn tablespace:", Width = 350 };
            ComboBox comboBox = new ComboBox() { Left = 20, Top = 50, Width = 350 };

            // Load danh sách tablespace vào combobox
            try
            {
                using (OracleConnection conn = new OracleConnection(DatabaseManager.CurrentUserConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT tablespace_name FROM dba_tablespaces WHERE contents = 'PERMANENT'";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            comboBox.Items.Add(reader["tablespace_name"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi load tablespace: {ex.Message}");
            }

            Button confirmation = new Button() { Text = "OK", Left = 280, Width = 80, Top = 90, DialogResult = DialogResult.OK };

            confirmation.Click += (sender, e) => { prompt.Close(); };
            prompt.Controls.Add(comboBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? comboBox.Text : "";
        }

        private void DropTablespace()
        {
            if (dgvTablespace.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn tablespace cần xóa!");
                return;
            }

            string tablespaceName = dgvTablespace.CurrentRow.Cells["TABLESPACE_NAME"].Value.ToString();

            if (tablespaceName == "SYSTEM" || tablespaceName == "SYSAUX")
            {
                MessageBox.Show("Không thể xóa tablespace hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn XÓA tablespace {tablespaceName}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _connection.Open();
                    string sql = $"DROP TABLESPACE {tablespaceName} INCLUDING CONTENTS AND DATAFILES";
                    using (OracleCommand cmd = new OracleCommand(sql, _connection))
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"Đã xóa tablespace {tablespaceName}");
                        LoadTablespaces();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa tablespace: {ex.Message}");
                }
                finally
                {
                    _connection.Close();
                }
            }
        }

        // ==================== PROFILE MANAGEMENT ====================
        private void LoadProfiles()
        {
            try
            {
                string sql = @"SELECT DISTINCT profile 
                               FROM dba_profiles 
                               WHERE profile != 'DEFAULT'
                               ORDER BY profile";

                OracleDataAdapter da = new OracleDataAdapter(sql, _connection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                listProfiles.DataSource = dt;
                listProfiles.DisplayMember = "PROFILE";

                if (listProfiles.Items.Count > 0)
                    listProfiles.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải profiles: {ex.Message}");
            }
        }

        private void LoadProfileDetails(string profileName)
        {
            try
            {
                string sql = $@"SELECT resource_name, resource_type, limit 
                                FROM dba_profiles 
                                WHERE profile = '{profileName}'
                                ORDER BY resource_name";

                OracleDataAdapter da = new OracleDataAdapter(sql, _connection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProfileDetails.DataSource = dt;
                lblProfileCount.Text = $"Profile: {profileName} - {dt.Rows.Count} rules";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải profile details: {ex.Message}");
            }
        }

        private void CreateProfile()
        {
            string name = ShowInputDialog("Tên profile mới:", "PROFILE_");
            if (string.IsNullOrEmpty(name)) return;

            try
            {
                _connection.Open();
                string sql = $@"CREATE PROFILE {name} LIMIT
                               SESSIONS_PER_USER 3
                               FAILED_LOGIN_ATTEMPTS 5
                               PASSWORD_LIFE_TIME 90
                               PASSWORD_LOCK_TIME 1
                               PASSWORD_GRACE_TIME 7";

                using (OracleCommand cmd = new OracleCommand(sql, _connection))
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Đã tạo profile {name}");
                    LoadProfiles();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tạo profile: {ex.Message}");
            }
            finally
            {
                _connection.Close();
            }
        }

        private void DropProfile()
        {
            if (listProfiles.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn profile cần xóa!");
                return;
            }

            string profileName = ((DataRowView)listProfiles.SelectedItem)["PROFILE"].ToString();

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn XÓA profile {profileName}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _connection.Open();
                    string sql = $"DROP PROFILE {profileName} CASCADE";
                    using (OracleCommand cmd = new OracleCommand(sql, _connection))
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"Đã xóa profile {profileName}");
                        LoadProfiles();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa profile: {ex.Message}");
                }
                finally
                {
                    _connection.Close();
                }
            }
        }

        private void AssignProfileToUser()
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn user từ tab Users!");
                return;
            }

            if (listProfiles.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn profile từ danh sách!");
                return;
            }

            string username = dgvUsers.CurrentRow.Cells["USERNAME"].Value.ToString();
            string profileName = ((DataRowView)listProfiles.SelectedItem)["PROFILE"].ToString();

            try
            {
                _connection.Open();
                string sql = $"ALTER USER {username} PROFILE {profileName}";
                using (OracleCommand cmd = new OracleCommand(sql, _connection))
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Đã gán profile {profileName} cho {username}");
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gán profile: {ex.Message}");
            }
            finally
            {
                _connection.Close();
            }
        }

        // ==================== SESSION MANAGEMENT ====================
        private void LoadSessions()
        {
            try
            {
                string sql = @"SELECT s.sid, s.serial#, s.username, s.program, 
                                      s.machine, s.logon_time, s.status,
                                      ROUND(s.last_call_et/60, 2) as idle_minutes,
                                      s.sql_id
                               FROM v$session s
                               WHERE s.username IS NOT NULL
                               AND s.type != 'BACKGROUND'
                               ORDER BY s.logon_time DESC";

                OracleDataAdapter da = new OracleDataAdapter(sql, _connection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSessions.DataSource = dt;
                lblSessionCount.Text = $"Đang active: {dt.Rows.Count} sessions";

                // Highlight sessions
                foreach (DataGridViewRow row in dgvSessions.Rows)
                {
                    string status = row.Cells["STATUS"].Value?.ToString() ?? "";
                    if (status == "INACTIVE")
                    {
                        if (row.Cells["IDLE_MINUTES"].Value != DBNull.Value)
                        {
                            double idle = Convert.ToDouble(row.Cells["IDLE_MINUTES"].Value);
                            if (idle > 60) // > 1 hour
                                row.DefaultCellStyle.BackColor = Color.LightCoral;
                            else if (idle > 30) // > 30 minutes
                                row.DefaultCellStyle.BackColor = Color.LightYellow;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải sessions: {ex.Message}");
            }
        }

        private void KillSelectedSession()
        {
            if (dgvSessions.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn session cần kill!");
                return;
            }

            string sid = dgvSessions.CurrentRow.Cells["SID"].Value.ToString();
            string serial = dgvSessions.CurrentRow.Cells["SERIAL#"].Value.ToString();
            string username = dgvSessions.CurrentRow.Cells["USERNAME"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn KILL session của {username}?\nSID: {sid}, Serial: {serial}",
                "Xác nhận Kill Session",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _connection.Open();
                    string sql = $"ALTER SYSTEM KILL SESSION '{sid},{serial}' IMMEDIATE";
                    using (OracleCommand cmd = new OracleCommand(sql, _connection))
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"Đã kill session {username}");
                        LoadSessions();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi kill session: {ex.Message}");
                }
                finally
                {
                    _connection.Close();
                }
            }
        }

        // ==================== SYSTEM INFO ====================
        private void LoadSystemInfo()
        {
            try
            {
                // Oracle Version
                string sqlVersion = @"SELECT * FROM v$version WHERE rownum = 1";
                using (OracleCommand cmd = new OracleCommand(sqlVersion, _connection))
                {
                    _connection.Open();
                    string version = cmd.ExecuteScalar().ToString();
                    lblVersion.Text = $"Oracle: {version}";
                    _connection.Close();
                }

                // Database Info
                string sqlDbInfo = @"SELECT name, created, log_mode, open_mode FROM v$database";
                OracleDataAdapter da = new OracleDataAdapter(sqlDbInfo, _connection);
                DataTable dtDb = new DataTable();
                da.Fill(dtDb);

                if (dtDb.Rows.Count > 0)
                {
                    lblDBName.Text = $"Database: {dtDb.Rows[0]["NAME"]}";
                    lblDBCreated.Text = $"Created: {Convert.ToDateTime(dtDb.Rows[0]["CREATED"]):dd/MM/yyyy}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải system info: {ex.Message}");
            }
        }

        private void ExecuteCustomQuery()
        {
            string query = txtQuery.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("Vui lòng nhập câu lệnh SQL!");
                return;
            }

            if (!query.ToUpper().StartsWith("SELECT"))
            {
                DialogResult result = MessageBox.Show(
                    "Câu lệnh này có thể thay đổi dữ liệu. Bạn có chắc muốn thực thi?",
                    "Cảnh báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes) return;
            }

            try
            {
                _connection.Open();
                OracleDataAdapter da = new OracleDataAdapter(query, _connection);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvQueryResult.DataSource = dt;
                lblQueryResult.Text = $"Kết quả: {dt.Rows.Count} rows";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi execute query: {ex.Message}");
            }
            finally
            {
                _connection.Close();
            }
        }

        // ==================== EVENT HANDLERS ====================
        private void ListProfiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listProfiles.SelectedItem != null)
            {
                string profileName = ((DataRowView)listProfiles.SelectedItem)["PROFILE"].ToString();
                LoadProfileDetails(profileName);
            }
        }

        private void BtnExportUsers_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv",
                FileName = $"users_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                DataTable dt = (DataTable)dgvUsers.DataSource;
                MessageBox.Show($"Đã export {dt.Rows.Count} users thành công!");
            }
        }

        private void btn_AssignTablespace_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn user cần gán tablespace!");
                return;
            }

            string username = dgvUsers.CurrentRow.Cells["USERNAME"].Value.ToString();

            // Hiển thị dialog chọn tablespace
            string tablespaceName = ShowTablespaceSelectionDialog();
            if (string.IsNullOrEmpty(tablespaceName)) return;

            // Hiển thị dialog chọn quota
            string quota = ShowQuotaDialog(); // "100M", "500M", "UNLIMITED"

            try
            {
                using (OracleConnection conn = new OracleConnection(DatabaseManager.CurrentUserConnectionString))
                {
                    conn.Open();

                    // Gán tablespace và quota cho user
                    string sql = $@"ALTER USER {username} 
                           DEFAULT TABLESPACE {tablespaceName}
                           QUOTA {quota} ON {tablespaceName}";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"Đã gán tablespace {tablespaceName} cho user {username}");
                        LoadUsers(); // Refresh danh sách
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gán tablespace: {ex.Message}");
            }
        }

        private void btn_AssignProFile_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn user từ bảng!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbProfilesInUserTab.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn profile!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = dgvUsers.CurrentRow.Cells["USERNAME"].Value.ToString();
            string profileName = cmbProfilesInUserTab.SelectedItem.ToString();

            // Hiển thị xác nhận
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn gán profile '{profileName}' cho user '{username}'?",
                "Xác nhận gán Profile",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                AssignProfileToUserInTab(username, profileName);
            }
        }

        // HÀM RIÊNG CHO ASSIGN PROFILE TRONG TAB USERS
        private void AssignProfileToUserInTab(string username, string profileName)
        {
            try
            {
                using (OracleConnection adminConn = new OracleConnection(DatabaseManager.AdminConnectionString))
                {
                    adminConn.Open();

                    // Switch container nếu cần (giống như trong LoadUsers)
                    if (DatabaseManager.IsCDB && !string.IsNullOrEmpty(DatabaseManager.CurrentContainer) &&
                        DatabaseManager.CurrentContainer != "CDB$ROOT")
                    {
                        string switchSql = $"ALTER SESSION SET CONTAINER = \"{DatabaseManager.CurrentContainer}\"";
                        using (OracleCommand switchCmd = new OracleCommand(switchSql, adminConn))
                        {
                            switchCmd.ExecuteNonQuery();
                        }
                    }

                    string sql = $"ALTER USER {username} PROFILE {profileName}";
                    using (OracleCommand cmd = new OracleCommand(sql, adminConn))
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"Đã gán profile '{profileName}' cho user '{username}' thành công!",
                                      "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh lại danh sách users để hiển thị profile mới
                        LoadUsers();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gán profile: {ex.Message}", "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // =================================================================
        // KHU VỰC LOGIC MỚI CHO TAB PHÂN QUYỀN (DAC - NHIỆM VỤ 9)
        // =================================================================

        private bool _isDACDataLoaded = false;
        private Dictionary<string, bool> _currentPrivs = new Dictionary<string, bool>();

        /// <summary>
        /// Sự kiện này xảy ra khi người dùng click vào Tab "Phân Quyền"
        /// Chỉ load dữ liệu lần đầu tiên cho tiết kiệm.
        /// </summary>
        private void tabPhanQuyen_Enter(object sender, EventArgs e)
        {
            if (!_isDACDataLoaded)
            {
                LoadDACData();
                _isDACDataLoaded = true;
            }
        }

        /// <summary>
        /// Tải dữ liệu ban đầu cho các ComboBox
        /// </summary>
        private void LoadDACData()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(DatabaseManager.CurrentUserConnectionString)) //
                {
                    conn.Open();

                    // 1. Tải danh sách Schemas (Chủ sở hữu)
                    string schemaSql = @"SELECT DISTINCT owner FROM dba_tables 
                                         WHERE owner NOT IN ('SYS', 'SYSTEM', 'OUTLN', 'DBSNMP', 'SYSMAN', 'MDSYS', 'CTXSYS', 'XDB', 'ORDDATA', 'ORDSYS', 'APPQOSSYS', 'DVSYS', 'AUDSYS', 'GSMADMIN_INTERNAL', 'LBACSYS', 'OLAPSYS', 'OJVMSYS', 'DVF', 'GGSYS', 'ANONYMOUS', 'ORDPLUGINS') 
                                         ORDER BY owner";
                    OracleDataAdapter daSchemas = new OracleDataAdapter(schemaSql, conn);
                    DataTable dtSchemas = new DataTable();
                    daSchemas.Fill(dtSchemas);
                    cmbSchemas.DataSource = dtSchemas;
                    cmbSchemas.DisplayMember = "owner";

                    // 2. Tải danh sách User/Role (Đối tượng để cấp quyền)
                    string granteeSql = @"SELECT username AS grantee FROM dba_users 
                                          WHERE username NOT IN ('SYS', 'SYSTEM', 'OUTLN', 'DBSNMP', 'SYSMAN', 'MDSYS', 'CTXSYS', 'XDB', 'ORDDATA', 'ORDSYS', 'APPQOSSYS', 'DVSYS', 'AUDSYS', 'GSMADMIN_INTERNAL', 'LBACSYS', 'OLAPSYS', 'OJVMSYS', 'DVF', 'GGSYS', 'ANONYMOUS', 'ORDPLUGINS')
                                          UNION 
                                          SELECT role AS grantee FROM dba_roles 
                                          ORDER BY grantee";
                    OracleDataAdapter daGrantees = new OracleDataAdapter(granteeSql, conn);
                    DataTable dtGrantees = new DataTable();
                    daGrantees.Fill(dtGrantees);

                    // Sao chép DataTable cho cả 2 ComboBox
                    cmbGrantee.DataSource = dtGrantees;
                    cmbGrantee.DisplayMember = "grantee";

                    cmbCheckGrantee.DataSource = dtGrantees.Copy(); // Dùng bản copy
                    cmbCheckGrantee.DisplayMember = "grantee";
                }
                if (cmbSchemas.Items.Count > 0) cmbSchemas.SelectedIndex = 0;
                if (cmbGrantee.Items.Count > 0) cmbGrantee.SelectedIndex = 0;
                if (cmbCheckGrantee.Items.Count > 0) cmbCheckGrantee.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu DAC: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Khi chọn Schema -> Tải các Bảng/View của Schema đó
        /// </summary>
        private void cmbSchemas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSchemas.SelectedItem == null) return;
            string schema = (cmbSchemas.SelectedItem as DataRowView)["owner"].ToString();

            try
            {
                using (OracleConnection conn = new OracleConnection(DatabaseManager.CurrentUserConnectionString)) //
                {
                    conn.Open();
                    // Lấy cả Bảng (TABLE) và View (VIEW)
                    string tableSql = $"SELECT table_name FROM dba_tables WHERE owner = '{schema}' " +
                                      $"UNION " +
                                      $"SELECT view_name AS table_name FROM dba_views WHERE owner = '{schema}' " +
                                      $"ORDER BY table_name";

                    OracleDataAdapter daTables = new OracleDataAdapter(tableSql, conn);
                    DataTable dtTables = new DataTable();
                    daTables.Fill(dtTables);
                    cmbTables.DataSource = dtTables;
                    cmbTables.DisplayMember = "table_name";
                }
                if (cmbTables.Items.Count > 0) cmbTables.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách bảng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Khi chọn User/Role hoặc Bảng -> Tải quyền hiện tại (Auto-tick Checkbox)
        /// </summary>
        private void cmbGrantee_Or_Table_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbGrantee.SelectedItem == null || cmbTables.SelectedItem == null || cmbSchemas.SelectedItem == null)
            {
                ClearCheckboxes();
                return;
            }

            string schema = (cmbSchemas.SelectedItem as DataRowView)["owner"].ToString();
            string table = (cmbTables.SelectedItem as DataRowView)["table_name"].ToString();
            string grantee = (cmbGrantee.SelectedItem as DataRowView)["grantee"].ToString();

            LoadCurrentPrivileges(schema, table, grantee);
        }

        /// <summary>
        /// Tải quyền hiện tại của User/Role trên Bảng và tự động tick checkbox
        /// </summary>
        private void LoadCurrentPrivileges(string schema, string table, string grantee)
        {
            _currentPrivs.Clear();
            ClearCheckboxes();

            try
            {
                using (OracleConnection conn = new OracleConnection(DatabaseManager.CurrentUserConnectionString))
                {
                    conn.Open();
                    string privSql = $@"SELECT privilege, grantable FROM dba_tab_privs 
                                WHERE owner = '{schema}' 
                                  AND table_name = '{table}' 
                                  AND grantee = '{grantee}'";

                    OracleCommand cmd = new OracleCommand(privSql, conn);
                    OracleDataReader reader = cmd.ExecuteReader();

                    bool hasGrantable = false;
                    while (reader.Read())
                    {
                        // *** SỬA LỖI: Chuyển tên quyền về CHỮ HOA để so sánh ***
                        string privilege = reader["privilege"].ToString().ToUpper();
                        bool grantable = (reader["grantable"].ToString() == "YES");

                        // Lưu vào cache bằng chữ hoa
                        _currentPrivs[privilege] = true;

                        // So sánh chữ hoa với chữ hoa
                        switch (privilege)
                        {
                            case "SELECT": chkSelect.Checked = true; break;
                            case "INSERT": chkInsert.Checked = true; break;
                            case "UPDATE": chkUpdate.Checked = true; break;
                            case "DELETE": chkDelete.Checked = true; break;
                        }
                        if (grantable) hasGrantable = true;
                    }
                    chkWithGrant.Checked = hasGrantable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải quyền: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Bỏ tick tất cả checkbox
        /// </summary>
        /// <summary>
        /// Bỏ tick tất cả checkbox (PHIÊN BẢN ĐÃ SỬA)
        /// </summary>
        private void ClearCheckboxes()
        {
            // Chỉ xóa tick, không gỡ/gán lại sự kiện
            chkSelect.Checked = false;
            chkInsert.Checked = false;
            chkUpdate.Checked = false;
            chkDelete.Checked = false;
            chkWithGrant.Checked = false;
        }

        /// <summary>
        /// Sự kiện khi tick/bỏ tick một quyền (SELECT, INSERT, UPDATE, DELETE)
        /// </summary>
        private void chkPrivilege_Click(object sender, EventArgs e)
        {
            // CHỈ thay đổi trạng thái checkbox, KHÔNG thực thi ngay
            // Chờ người dùng nhấn "Áp dụng"
            return;
        }
        private void DebugCurrentPrivileges(string schema, string table, string grantee)
        {
            Console.WriteLine("=== DEBUG CURRENT PRIVILEGES ===");
            Console.WriteLine($"Schema: {schema}, Table: {table}, Grantee: {grantee}");
            foreach (var priv in _currentPrivs)
            {
                Console.WriteLine($"{priv.Key}: {priv.Value}");
            }
            Console.WriteLine($"SELECT: {chkSelect.Checked}, INSERT: {chkInsert.Checked}, UPDATE: {chkUpdate.Checked}, DELETE: {chkDelete.Checked}");
            Console.WriteLine($"WITH GRANT: {chkWithGrant.Checked}");
            Console.WriteLine("=================================");
        }
        /// <summary>
        /// Sự kiện riêng cho nút "WITH GRANT OPTION"
        /// </summary>
        private void chkPrivilege_Click_WithGrant(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng này sẽ áp dụng khi bạn cấp quyền (tick) vào một quyền mới.\n" +
                            "Để thay đổi 'WITH GRANT OPTION' cho quyền đã có, vui lòng bỏ tick quyền đó, " +
                            "sau đó tick 'WITH GRANT OPTION', rồi tick lại quyền đó.",
                            "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// S? ki?n khi nh?n nút "Áp D?ng" (PHIÊN B?N S?A L?I)
        /// So sánh tr?ng thái checkbox v?i tr?ng thái quy?n đã lýu và ch?y GRANT/REVOKE
        /// </summary>
        /// <summary>
        /// Sự kiện khi nhấn nút "Áp Dụng" (PHIÊN BẢN SỬA LẠI)
        /// So sánh trạng thái checkbox với trạng thái quyền đã lưu và chạy GRANT/REVOKE
        /// </summary>
        private void btnApplyPrivs_Click(object sender, EventArgs e)
        {
            if (cmbGrantee.SelectedItem == null || cmbTables.SelectedItem == null || cmbSchemas.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ Schema, Bảng và User/Role!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string schema = (cmbSchemas.SelectedItem as DataRowView)["owner"].ToString();
            string table = (cmbTables.SelectedItem as DataRowView)["table_name"].ToString();
            string grantee = (cmbGrantee.SelectedItem as DataRowView)["grantee"].ToString();
            DebugCurrentPrivileges(schema, table, grantee);
            // Dùng List để lưu các câu lệnh SQL
            List<string> commandsToRun = new List<string>();

            // 1. Kiểm tra SELECT
            bool hasSelect = _currentPrivs.ContainsKey("SELECT");
            if (chkSelect.Checked && !hasSelect)
            {
                string grantOption = chkWithGrant.Checked ? " WITH GRANT OPTION" : "";
                commandsToRun.Add($"GRANT SELECT ON {schema}.{table} TO {grantee}{grantOption}");
            }
            else if (!chkSelect.Checked && hasSelect)
            {
                commandsToRun.Add($"REVOKE SELECT ON {schema}.{table} FROM {grantee}");
            }

            // 2. Kiểm tra INSERT
            bool hasInsert = _currentPrivs.ContainsKey("INSERT");
            if (chkInsert.Checked && !hasInsert)
            {
                string grantOption = chkWithGrant.Checked ? " WITH GRANT OPTION" : "";
                commandsToRun.Add($"GRANT INSERT ON {schema}.{table} TO {grantee}{grantOption}");
            }
            else if (!chkInsert.Checked && hasInsert)
            {
                commandsToRun.Add($"REVOKE INSERT ON {schema}.{table} FROM {grantee}");
            }

            // 3. Kiểm tra UPDATE
            bool hasUpdate = _currentPrivs.ContainsKey("UPDATE");
            if (chkUpdate.Checked && !hasUpdate)
            {
                string grantOption = chkWithGrant.Checked ? " WITH GRANT OPTION" : "";
                commandsToRun.Add($"GRANT UPDATE ON {schema}.{table} TO {grantee}{grantOption}");
            }
            else if (!chkUpdate.Checked && hasUpdate)
            {
                commandsToRun.Add($"REVOKE UPDATE ON {schema}.{table} FROM {grantee}");
            }

            // 4. Kiểm tra DELETE
            bool hasDelete = _currentPrivs.ContainsKey("DELETE");
            if (chkDelete.Checked && !hasDelete)
            {
                string grantOption = chkWithGrant.Checked ? " WITH GRANT OPTION" : "";
                commandsToRun.Add($"GRANT DELETE ON {schema}.{table} TO {grantee}{grantOption}");
            }
            else if (!chkDelete.Checked && hasDelete)
            {
                commandsToRun.Add($"REVOKE DELETE ON {schema}.{table} FROM {grantee}");
            }

            // Thực thi tất cả các lệnh thay đổi
            if (commandsToRun.Count > 0)
            {
                foreach (string sql in commandsToRun)
                {
                    // Chỉ cần gọi trực tiếp
                    // ExecuteDACQuery đã có try-catch và MessageBox riêng
                    ExecuteDACQuery(sql);
                }

                MessageBox.Show($"Đã áp dụng {commandsToRun.Count} thay đổi quyền!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Không có thay đổi nào để áp dụng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Tải lại trạng thái để xác nhận - QUAN TRỌNG
            LoadCurrentPrivileges(schema, table, grantee);
        }

        /// <summary>
        /// (Panel dưới) Tra cứu tất cả quyền của User/Role
        /// </summary>
        private void cmbCheckGrantee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCheckGrantee.SelectedItem == null) return;
            string grantee = (cmbCheckGrantee.SelectedItem as DataRowView)["grantee"].ToString();

            try
            {
                using (OracleConnection conn = new OracleConnection(DatabaseManager.CurrentUserConnectionString)) //
                {
                    conn.Open();
                    // Truy vấn cả quyền Bảng và quyền Hệ thống
                    string sql = $@"SELECT 'TABLE' AS TYPE, owner, table_name, privilege, grantable 
                                    FROM dba_tab_privs 
                                    WHERE grantee = '{grantee}'
                                  UNION
                                    SELECT 'SYSTEM' AS TYPE, '---' AS owner, '---' as table_name, privilege, admin_option AS grantable
                                    FROM dba_sys_privs
                                    WHERE grantee = '{grantee}'
                                    ORDER BY owner, table_name, privilege";

                    OracleDataAdapter da = new OracleDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCurrentPrivs.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tra cứu quyền: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Hàm thực thi một lệnh GRANT/REVOKE (DAC)
        /// </summary>
        private void ExecuteDACQuery(string sql)
        {
            try
            {
                // Phải dùng kết nối SYS (Admin) để GRANT/REVOKE
                using (OracleConnection conn = new OracleConnection(DatabaseManager.AdminConnectionString)) //
                {
                    conn.Open();

                    // Switch container nếu cần
                    if (DatabaseManager.IsCDB && !string.IsNullOrEmpty(DatabaseManager.CurrentContainer) &&
                        DatabaseManager.CurrentContainer != "CDB$ROOT")
                    {
                        string switchSql = $"ALTER SESSION SET CONTAINER = \"{DatabaseManager.CurrentContainer}\"";
                        using (OracleCommand switchCmd = new OracleCommand(switchSql, conn))
                        {
                            switchCmd.ExecuteNonQuery();
                        }
                    }

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                        Console.WriteLine($"Executed DAC: {sql}"); // Ghi log
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi Phân Quyền:\n{ex.Message}", "Lỗi DAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      

        private void btnRefreshTablespace_Click(object sender, EventArgs e)
        {

        }
        // === HẾT KHU VỰC LOGIC MỚI ===
    }
}