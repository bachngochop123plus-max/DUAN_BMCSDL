namespace DoAnNhom_BMCSDL
{
    partial class frmAdminDashboard
    {
        private System.ComponentModel.IContainer components = null;
        // KHAI BÁO CONTROLS CDB/PDB - SỬA LẠI
        private System.Windows.Forms.ToolStripStatusLabel lblContainerInfo;
        private System.Windows.Forms.ToolStripDropDownButton btnSwitchContainer;
        private System.Windows.Forms.ToolStripDropDownButton btnShowPDBs;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1; // Separator
        private System.Windows.Forms.ComboBox cmbProfilesInUserTab;
        private System.Windows.Forms.Button btnAssignProfileInUserTab;

        // Main Controls
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblWelcome;
        private System.Windows.Forms.Timer timerSessionRefresh;

        // Tab Users
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Button btnRefreshUsers;
        private System.Windows.Forms.Button btnUnlockUser;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnDeleteUser;
     
        private System.Windows.Forms.Label lblUserCount;
        private System.Windows.Forms.Button btnExportUsers;

        // Tab Tablespace
        private System.Windows.Forms.TabPage tabTablespace;
        private System.Windows.Forms.DataGridView dgvTablespace;
        private System.Windows.Forms.Button btnRefreshTablespace;
        private System.Windows.Forms.Button btnCreateTablespace;
        private System.Windows.Forms.Button btnDropTablespace;
        private System.Windows.Forms.Label lblTablespaceCount;

        // Tab Profile
        private System.Windows.Forms.TabPage tabProfile;
        private System.Windows.Forms.ListBox listProfiles;
        private System.Windows.Forms.DataGridView dgvProfileDetails;
        private System.Windows.Forms.Button btnRefreshProfiles;
        private System.Windows.Forms.Button btnCreateProfile;
        private System.Windows.Forms.Button btnDropProfile;
        private System.Windows.Forms.Button btnAssignProfile;
        private System.Windows.Forms.Label lblProfileCount;
        private System.Windows.Forms.SplitContainer splitContainer1;

        // Tab Session
        private System.Windows.Forms.TabPage tabSession;
        private System.Windows.Forms.DataGridView dgvSessions;
        private System.Windows.Forms.Button btnRefreshSessions;
        private System.Windows.Forms.Button btnKillSession;
        private System.Windows.Forms.Label lblSessionCount;
        private System.Windows.Forms.CheckBox chkAutoRefresh;

        // Tab System
        private System.Windows.Forms.TabPage tabSystem;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblDBName;
        private System.Windows.Forms.Label lblDBCreated;
        private System.Windows.Forms.Label lblTotalSessions;
        private System.Windows.Forms.Label lblTotalUsers;
        private System.Windows.Forms.Label lblTotalTablespaces;
        private System.Windows.Forms.TextBox txtQuery;
        private System.Windows.Forms.Button btnRunQuery;
        private System.Windows.Forms.DataGridView dgvQueryResult;
        private System.Windows.Forms.Label lblQueryResult;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;

        // === KHU VỰC MỚI: KHAI BÁO CONTROLS CHO TAB PHÂN QUYỀN (DAC) ===
        private System.Windows.Forms.TabPage tabPhanQuyen;
        private System.Windows.Forms.SplitContainer splitContainerDac;
        private System.Windows.Forms.GroupBox gbGrantBox;
        private System.Windows.Forms.Label lblSchema;
        private System.Windows.Forms.ComboBox cmbSchemas;
        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.ComboBox cmbTables;
        private System.Windows.Forms.Label lblGrantee;
        private System.Windows.Forms.ComboBox cmbGrantee;
        private System.Windows.Forms.Label lblPrivs;
        private System.Windows.Forms.CheckBox chkSelect;
        private System.Windows.Forms.CheckBox chkInsert;
        private System.Windows.Forms.CheckBox chkUpdate;
        private System.Windows.Forms.CheckBox chkDelete;
        private System.Windows.Forms.CheckBox chkWithGrant;
        private System.Windows.Forms.Button btnApplyPrivs;
        private System.Windows.Forms.GroupBox gbCheckPrivs;
        private System.Windows.Forms.Label lblCheckUserRole;
        private System.Windows.Forms.ComboBox cmbCheckGrantee;
        private System.Windows.Forms.DataGridView dgvCurrentPrivs;
        // === HẾT KHU VỰC MỚI ===

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cmbProfilesInUserTab = new System.Windows.Forms.ComboBox();
            this.btnAssignProfileInUserTab = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.btn_AssignProFile = new System.Windows.Forms.Button();
            this.btn_AssignTablespace = new System.Windows.Forms.Button();
            this.btnExportUsers = new System.Windows.Forms.Button();
            this.lblUserCount = new System.Windows.Forms.Label();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnUnlockUser = new System.Windows.Forms.Button();
            this.btnRefreshUsers = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.tabTablespace = new System.Windows.Forms.TabPage();
            this.lblTablespaceCount = new System.Windows.Forms.Label();
            this.btnDropTablespace = new System.Windows.Forms.Button();
            this.btnCreateTablespace = new System.Windows.Forms.Button();
            this.btnRefreshTablespace = new System.Windows.Forms.Button();
            this.dgvTablespace = new System.Windows.Forms.DataGridView();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.listProfiles = new System.Windows.Forms.ListBox();
            this.dgvProfileDetails = new System.Windows.Forms.DataGridView();
            this.lblProfileCount = new System.Windows.Forms.Label();
            this.btnAssignProfile = new System.Windows.Forms.Button();
            this.btnDropProfile = new System.Windows.Forms.Button();
            this.btnCreateProfile = new System.Windows.Forms.Button();
            this.btnRefreshProfiles = new System.Windows.Forms.Button();
            this.tabSession = new System.Windows.Forms.TabPage();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.lblSessionCount = new System.Windows.Forms.Label();
            this.btnKillSession = new System.Windows.Forms.Button();
            this.btnRefreshSessions = new System.Windows.Forms.Button();
            this.dgvSessions = new System.Windows.Forms.DataGridView();
            this.tabSystem = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblQueryResult = new System.Windows.Forms.Label();
            this.dgvQueryResult = new System.Windows.Forms.DataGridView();
            this.btnRunQuery = new System.Windows.Forms.Button();
            this.txtQuery = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblTotalTablespaces = new System.Windows.Forms.Label();
            this.lblTotalUsers = new System.Windows.Forms.Label();
            this.lblTotalSessions = new System.Windows.Forms.Label();
            this.lblDBCreated = new System.Windows.Forms.Label();
            this.lblDBName = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.tabPhanQuyen = new System.Windows.Forms.TabPage();
            this.splitContainerDac = new System.Windows.Forms.SplitContainer();
            this.gbGrantBox = new System.Windows.Forms.GroupBox();
            this.lblSchema = new System.Windows.Forms.Label();
            this.cmbSchemas = new System.Windows.Forms.ComboBox();
            this.lblTable = new System.Windows.Forms.Label();
            this.cmbTables = new System.Windows.Forms.ComboBox();
            this.lblGrantee = new System.Windows.Forms.Label();
            this.cmbGrantee = new System.Windows.Forms.ComboBox();
            this.lblPrivs = new System.Windows.Forms.Label();
            this.chkSelect = new System.Windows.Forms.CheckBox();
            this.chkInsert = new System.Windows.Forms.CheckBox();
            this.chkUpdate = new System.Windows.Forms.CheckBox();
            this.chkDelete = new System.Windows.Forms.CheckBox();
            this.chkWithGrant = new System.Windows.Forms.CheckBox();
            this.btnApplyPrivs = new System.Windows.Forms.Button();
            this.gbCheckPrivs = new System.Windows.Forms.GroupBox();
            this.lblCheckUserRole = new System.Windows.Forms.Label();
            this.cmbCheckGrantee = new System.Windows.Forms.ComboBox();
            this.dgvCurrentPrivs = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblWelcome = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblContainerInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnSwitchContainer = new System.Windows.Forms.ToolStripDropDownButton();
            this.btnShowPDBs = new System.Windows.Forms.ToolStripDropDownButton();
            this.timerSessionRefresh = new System.Windows.Forms.Timer(this.components);
            this.tabControl1.SuspendLayout();
            this.tabUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.tabTablespace.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTablespace)).BeginInit();
            this.tabProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProfileDetails)).BeginInit();
            this.tabSession.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).BeginInit();
            this.tabSystem.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQueryResult)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tabPhanQuyen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerDac)).BeginInit();
            this.splitContainerDac.Panel1.SuspendLayout();
            this.splitContainerDac.Panel2.SuspendLayout();
            this.splitContainerDac.SuspendLayout();
            this.gbGrantBox.SuspendLayout();
            this.gbCheckPrivs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrentPrivs)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbProfilesInUserTab
            // 
            this.cmbProfilesInUserTab.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProfilesInUserTab.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbProfilesInUserTab.FormattingEnabled = true;
            this.cmbProfilesInUserTab.Location = new System.Drawing.Point(623, 25);
            this.cmbProfilesInUserTab.Name = "cmbProfilesInUserTab";
            this.cmbProfilesInUserTab.Size = new System.Drawing.Size(180, 28);
            this.cmbProfilesInUserTab.TabIndex = 10;
            // 
            // btnAssignProfileInUserTab
            // 
            this.btnAssignProfileInUserTab.BackColor = System.Drawing.Color.Purple;
            this.btnAssignProfileInUserTab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignProfileInUserTab.ForeColor = System.Drawing.Color.White;
            this.btnAssignProfileInUserTab.Location = new System.Drawing.Point(809, 20);
            this.btnAssignProfileInUserTab.Name = "btnAssignProfileInUserTab";
            this.btnAssignProfileInUserTab.Size = new System.Drawing.Size(140, 35);
            this.btnAssignProfileInUserTab.TabIndex = 11;
            this.btnAssignProfileInUserTab.Text = "Assign Profile";
            this.btnAssignProfileInUserTab.UseVisualStyleBackColor = false;
            this.btnAssignProfileInUserTab.Click += new System.EventHandler(this.btn_AssignProFile_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabUsers);
            this.tabControl1.Controls.Add(this.tabTablespace);
            this.tabControl1.Controls.Add(this.tabProfile);
            this.tabControl1.Controls.Add(this.tabSession);
            this.tabControl1.Controls.Add(this.tabSystem);
            this.tabControl1.Controls.Add(this.tabPhanQuyen);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1000, 600);
            this.tabControl1.TabIndex = 0;
            // 
            // tabUsers
            // 
            this.tabUsers.Controls.Add(this.btn_AssignProFile);
            this.tabUsers.Controls.Add(this.btn_AssignTablespace);
            this.tabUsers.Controls.Add(this.btnExportUsers);
            this.tabUsers.Controls.Add(this.lblUserCount);
            this.tabUsers.Controls.Add(this.btnDeleteUser);
            this.tabUsers.Controls.Add(this.btnResetPassword);
            this.tabUsers.Controls.Add(this.btnUnlockUser);
            this.tabUsers.Controls.Add(this.btnRefreshUsers);
            this.tabUsers.Controls.Add(this.dgvUsers);
            this.tabUsers.Controls.Add(this.btnAssignProfileInUserTab);
            this.tabUsers.Controls.Add(this.cmbProfilesInUserTab);
            this.tabUsers.Location = new System.Drawing.Point(4, 29);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(3);
            this.tabUsers.Size = new System.Drawing.Size(992, 567);
            this.tabUsers.TabIndex = 0;
            this.tabUsers.Text = "👥 Quản lý Users";
            this.tabUsers.UseVisualStyleBackColor = true;
            // 
            // btn_AssignProFile
            // 
            this.btn_AssignProFile.BackColor = System.Drawing.Color.ForestGreen;
            this.btn_AssignProFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AssignProFile.ForeColor = System.Drawing.Color.White;
            this.btn_AssignProFile.Location = new System.Drawing.Point(623, 20);
            this.btn_AssignProFile.Name = "btn_AssignProFile";
            this.btn_AssignProFile.Size = new System.Drawing.Size(166, 35);
            this.btn_AssignProFile.TabIndex = 9;
            this.btn_AssignProFile.Text = "Assign ProFile";
            this.btn_AssignProFile.UseVisualStyleBackColor = false;
            this.btn_AssignProFile.Click += new System.EventHandler(this.btn_AssignProFile_Click);
            // 
            // btn_AssignTablespace
            // 
            this.btn_AssignTablespace.BackColor = System.Drawing.Color.ForestGreen;
            this.btn_AssignTablespace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AssignTablespace.ForeColor = System.Drawing.Color.White;
            this.btn_AssignTablespace.Location = new System.Drawing.Point(446, 20);
            this.btn_AssignTablespace.Name = "btn_AssignTablespace";
            this.btn_AssignTablespace.Size = new System.Drawing.Size(159, 35);
            this.btn_AssignTablespace.TabIndex = 8;
            this.btn_AssignTablespace.Text = "Assign Tablespace";
            this.btn_AssignTablespace.UseVisualStyleBackColor = false;
            this.btn_AssignTablespace.Click += new System.EventHandler(this.btn_AssignTablespace_Click);
            // 
            // btnExportUsers
            // 
            this.btnExportUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportUsers.BackColor = System.Drawing.Color.SeaGreen;
            this.btnExportUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportUsers.ForeColor = System.Drawing.Color.White;
            this.btnExportUsers.Location = new System.Drawing.Point(862, 70);
            this.btnExportUsers.Name = "btnExportUsers";
            this.btnExportUsers.Size = new System.Drawing.Size(120, 35);
            this.btnExportUsers.TabIndex = 7;
            this.btnExportUsers.Text = "📊 Export CSV";
            this.btnExportUsers.UseVisualStyleBackColor = false;
            // 
            // lblUserCount
            // 
            this.lblUserCount.AutoSize = true;
            this.lblUserCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserCount.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblUserCount.Location = new System.Drawing.Point(16, 544);
            this.lblUserCount.Name = "lblUserCount";
            this.lblUserCount.Size = new System.Drawing.Size(123, 20);
            this.lblUserCount.TabIndex = 6;
            this.lblUserCount.Text = "Tổng số: 0 users";
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.BackColor = System.Drawing.Color.Crimson;
            this.btnDeleteUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteUser.ForeColor = System.Drawing.Color.White;
            this.btnDeleteUser.Location = new System.Drawing.Point(330, 20);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteUser.TabIndex = 4;
            this.btnDeleteUser.Text = "🗑️ Xóa";
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.BackColor = System.Drawing.Color.Orange;
            this.btnResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetPassword.ForeColor = System.Drawing.Color.White;
            this.btnResetPassword.Location = new System.Drawing.Point(220, 20);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(100, 35);
            this.btnResetPassword.TabIndex = 3;
            this.btnResetPassword.Text = "🔑 Reset PW";
            this.btnResetPassword.UseVisualStyleBackColor = false;
            // 
            // btnUnlockUser
            // 
            this.btnUnlockUser.BackColor = System.Drawing.Color.ForestGreen;
            this.btnUnlockUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnlockUser.ForeColor = System.Drawing.Color.White;
            this.btnUnlockUser.Location = new System.Drawing.Point(110, 20);
            this.btnUnlockUser.Name = "btnUnlockUser";
            this.btnUnlockUser.Size = new System.Drawing.Size(100, 35);
            this.btnUnlockUser.TabIndex = 2;
            this.btnUnlockUser.Text = "🔓 Mở khóa";
            this.btnUnlockUser.UseVisualStyleBackColor = false;
            // 
            // btnRefreshUsers
            // 
            this.btnRefreshUsers.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRefreshUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshUsers.ForeColor = System.Drawing.Color.White;
            this.btnRefreshUsers.Location = new System.Drawing.Point(20, 20);
            this.btnRefreshUsers.Name = "btnRefreshUsers";
            this.btnRefreshUsers.Size = new System.Drawing.Size(80, 35);
            this.btnRefreshUsers.TabIndex = 1;
            this.btnRefreshUsers.Text = "🔄";
            this.btnRefreshUsers.UseVisualStyleBackColor = false;
            // 
            // dgvUsers
            // 
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(20, 70);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.RowTemplate.Height = 24;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(830, 426);
            this.dgvUsers.TabIndex = 0;
            // 
            // tabTablespace
            // 
            this.tabTablespace.Controls.Add(this.lblTablespaceCount);
            this.tabTablespace.Controls.Add(this.btnDropTablespace);
            this.tabTablespace.Controls.Add(this.btnCreateTablespace);
            this.tabTablespace.Controls.Add(this.btnRefreshTablespace);
            this.tabTablespace.Controls.Add(this.dgvTablespace);
            this.tabTablespace.Location = new System.Drawing.Point(4, 25);
            this.tabTablespace.Name = "tabTablespace";
            this.tabTablespace.Padding = new System.Windows.Forms.Padding(3);
            this.tabTablespace.Size = new System.Drawing.Size(992, 571);
            this.tabTablespace.TabIndex = 1;
            this.tabTablespace.Text = "💾 Tablespace";
            this.tabTablespace.UseVisualStyleBackColor = true;
            // 
            // lblTablespaceCount
            // 
            this.lblTablespaceCount.AutoSize = true;
            this.lblTablespaceCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTablespaceCount.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblTablespaceCount.Location = new System.Drawing.Point(20, 530);
            this.lblTablespaceCount.Name = "lblTablespaceCount";
            this.lblTablespaceCount.Size = new System.Drawing.Size(147, 20);
            this.lblTablespaceCount.TabIndex = 4;
            this.lblTablespaceCount.Text = "Tổng: 0 tablespaces";
            // 
            // btnDropTablespace
            // 
            this.btnDropTablespace.BackColor = System.Drawing.Color.Crimson;
            this.btnDropTablespace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDropTablespace.ForeColor = System.Drawing.Color.White;
            this.btnDropTablespace.Location = new System.Drawing.Point(220, 20);
            this.btnDropTablespace.Name = "btnDropTablespace";
            this.btnDropTablespace.Size = new System.Drawing.Size(120, 35);
            this.btnDropTablespace.TabIndex = 3;
            this.btnDropTablespace.Text = "🗑️ Xóa";
            this.btnDropTablespace.UseVisualStyleBackColor = false;
            // 
            // btnCreateTablespace
            // 
            this.btnCreateTablespace.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCreateTablespace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateTablespace.ForeColor = System.Drawing.Color.White;
            this.btnCreateTablespace.Location = new System.Drawing.Point(114, 20);
            this.btnCreateTablespace.Name = "btnCreateTablespace";
            this.btnCreateTablespace.Size = new System.Drawing.Size(100, 35);
            this.btnCreateTablespace.TabIndex = 2;
            this.btnCreateTablespace.Text = "➕ Tạo mới";
            this.btnCreateTablespace.UseVisualStyleBackColor = false;
            // 
            // btnRefreshTablespace
            // 
            this.btnRefreshTablespace.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRefreshTablespace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshTablespace.ForeColor = System.Drawing.Color.White;
            this.btnRefreshTablespace.Location = new System.Drawing.Point(20, 20);
            this.btnRefreshTablespace.Name = "btnRefreshTablespace";
            this.btnRefreshTablespace.Size = new System.Drawing.Size(80, 35);
            this.btnRefreshTablespace.TabIndex = 1;
            this.btnRefreshTablespace.Text = "🔄";
            this.btnRefreshTablespace.UseVisualStyleBackColor = false;
            this.btnRefreshTablespace.Click += new System.EventHandler(this.btnRefreshTablespace_Click);
            // 
            // dgvTablespace
            // 
            this.dgvTablespace.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTablespace.BackgroundColor = System.Drawing.Color.White;
            this.dgvTablespace.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTablespace.Location = new System.Drawing.Point(20, 70);
            this.dgvTablespace.Name = "dgvTablespace";
            this.dgvTablespace.RowHeadersWidth = 51;
            this.dgvTablespace.RowTemplate.Height = 24;
            this.dgvTablespace.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTablespace.Size = new System.Drawing.Size(950, 442);
            this.dgvTablespace.TabIndex = 0;
            // 
            // tabProfile
            // 
            this.tabProfile.Controls.Add(this.splitContainer1);
            this.tabProfile.Controls.Add(this.lblProfileCount);
            this.tabProfile.Controls.Add(this.btnAssignProfile);
            this.tabProfile.Controls.Add(this.btnDropProfile);
            this.tabProfile.Controls.Add(this.btnCreateProfile);
            this.tabProfile.Controls.Add(this.btnRefreshProfiles);
            this.tabProfile.Location = new System.Drawing.Point(4, 25);
            this.tabProfile.Name = "tabProfile";
            this.tabProfile.Size = new System.Drawing.Size(992, 571);
            this.tabProfile.TabIndex = 2;
            this.tabProfile.Text = "🔐 Profile";
            this.tabProfile.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(20, 70);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.listProfiles);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dgvProfileDetails);
            this.splitContainer1.Size = new System.Drawing.Size(950, 450);
            this.splitContainer1.SplitterDistance = 250;
            this.splitContainer1.TabIndex = 6;
            // 
            // listProfiles
            // 
            this.listProfiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listProfiles.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listProfiles.FormattingEnabled = true;
            this.listProfiles.ItemHeight = 23;
            this.listProfiles.Location = new System.Drawing.Point(0, 0);
            this.listProfiles.Name = "listProfiles";
            this.listProfiles.Size = new System.Drawing.Size(250, 450);
            this.listProfiles.TabIndex = 0;
            // 
            // dgvProfileDetails
            // 
            this.dgvProfileDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvProfileDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProfileDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProfileDetails.Location = new System.Drawing.Point(0, 0);
            this.dgvProfileDetails.Name = "dgvProfileDetails";
            this.dgvProfileDetails.RowHeadersWidth = 51;
            this.dgvProfileDetails.RowTemplate.Height = 24;
            this.dgvProfileDetails.Size = new System.Drawing.Size(696, 450);
            this.dgvProfileDetails.TabIndex = 0;
            // 
            // lblProfileCount
            // 
            this.lblProfileCount.AutoSize = true;
            this.lblProfileCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProfileCount.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblProfileCount.Location = new System.Drawing.Point(20, 530);
            this.lblProfileCount.Name = "lblProfileCount";
            this.lblProfileCount.Size = new System.Drawing.Size(119, 20);
            this.lblProfileCount.TabIndex = 5;
            this.lblProfileCount.Text = "Tổng: 0 profiles";
            // 
            // btnAssignProfile
            // 
            this.btnAssignProfile.BackColor = System.Drawing.Color.Purple;
            this.btnAssignProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignProfile.ForeColor = System.Drawing.Color.White;
            this.btnAssignProfile.Location = new System.Drawing.Point(330, 20);
            this.btnAssignProfile.Name = "btnAssignProfile";
            this.btnAssignProfile.Size = new System.Drawing.Size(150, 35);
            this.btnAssignProfile.TabIndex = 3;
            this.btnAssignProfile.Text = "👤 Gán cho User";
            this.btnAssignProfile.UseVisualStyleBackColor = false;
            // 
            // btnDropProfile
            // 
            this.btnDropProfile.BackColor = System.Drawing.Color.Crimson;
            this.btnDropProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDropProfile.ForeColor = System.Drawing.Color.White;
            this.btnDropProfile.Location = new System.Drawing.Point(220, 20);
            this.btnDropProfile.Name = "btnDropProfile";
            this.btnDropProfile.Size = new System.Drawing.Size(100, 35);
            this.btnDropProfile.TabIndex = 2;
            this.btnDropProfile.Text = "🗑️ Xóa";
            this.btnDropProfile.UseVisualStyleBackColor = false;
            // 
            // btnCreateProfile
            // 
            this.btnCreateProfile.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCreateProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateProfile.ForeColor = System.Drawing.Color.White;
            this.btnCreateProfile.Location = new System.Drawing.Point(110, 20);
            this.btnCreateProfile.Name = "btnCreateProfile";
            this.btnCreateProfile.Size = new System.Drawing.Size(100, 35);
            this.btnCreateProfile.TabIndex = 1;
            this.btnCreateProfile.Text = "➕ Tạo mới";
            this.btnCreateProfile.UseVisualStyleBackColor = false;
            // 
            // btnRefreshProfiles
            // 
            this.btnRefreshProfiles.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRefreshProfiles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshProfiles.ForeColor = System.Drawing.Color.White;
            this.btnRefreshProfiles.Location = new System.Drawing.Point(20, 20);
            this.btnRefreshProfiles.Name = "btnRefreshProfiles";
            this.btnRefreshProfiles.Size = new System.Drawing.Size(80, 35);
            this.btnRefreshProfiles.TabIndex = 0;
            this.btnRefreshProfiles.Text = "🔄";
            this.btnRefreshProfiles.UseVisualStyleBackColor = false;
            // 
            // tabSession
            // 
            this.tabSession.Controls.Add(this.chkAutoRefresh);
            this.tabSession.Controls.Add(this.lblSessionCount);
            this.tabSession.Controls.Add(this.btnKillSession);
            this.tabSession.Controls.Add(this.btnRefreshSessions);
            this.tabSession.Controls.Add(this.dgvSessions);
            this.tabSession.Location = new System.Drawing.Point(4, 25);
            this.tabSession.Name = "tabSession";
            this.tabSession.Size = new System.Drawing.Size(992, 571);
            this.tabSession.TabIndex = 3;
            this.tabSession.Text = "🌐 Session";
            this.tabSession.UseVisualStyleBackColor = true;
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Checked = true;
            this.chkAutoRefresh.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoRefresh.Location = new System.Drawing.Point(220, 30);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(136, 24);
            this.chkAutoRefresh.TabIndex = 4;
            this.chkAutoRefresh.Text = "Tự động refresh";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            // 
            // lblSessionCount
            // 
            this.lblSessionCount.AutoSize = true;
            this.lblSessionCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSessionCount.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblSessionCount.Location = new System.Drawing.Point(20, 530);
            this.lblSessionCount.Name = "lblSessionCount";
            this.lblSessionCount.Size = new System.Drawing.Size(170, 20);
            this.lblSessionCount.TabIndex = 3;
            this.lblSessionCount.Text = "Đang active: 0 sessions";
            // 
            // btnKillSession
            // 
            this.btnKillSession.BackColor = System.Drawing.Color.Crimson;
            this.btnKillSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKillSession.ForeColor = System.Drawing.Color.White;
            this.btnKillSession.Location = new System.Drawing.Point(110, 20);
            this.btnKillSession.Name = "btnKillSession";
            this.btnKillSession.Size = new System.Drawing.Size(100, 35);
            this.btnKillSession.TabIndex = 2;
            this.btnKillSession.Text = "💀 Kill";
            this.btnKillSession.UseVisualStyleBackColor = false;
            // 
            // btnRefreshSessions
            // 
            this.btnRefreshSessions.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRefreshSessions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshSessions.ForeColor = System.Drawing.Color.White;
            this.btnRefreshSessions.Location = new System.Drawing.Point(20, 20);
            this.btnRefreshSessions.Name = "btnRefreshSessions";
            this.btnRefreshSessions.Size = new System.Drawing.Size(80, 35);
            this.btnRefreshSessions.TabIndex = 1;
            this.btnRefreshSessions.Text = "🔄";
            this.btnRefreshSessions.UseVisualStyleBackColor = false;
            // 
            // dgvSessions
            // 
            this.dgvSessions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSessions.BackgroundColor = System.Drawing.Color.White;
            this.dgvSessions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSessions.Location = new System.Drawing.Point(20, 70);
            this.dgvSessions.Name = "dgvSessions";
            this.dgvSessions.RowHeadersWidth = 51;
            this.dgvSessions.RowTemplate.Height = 24;
            this.dgvSessions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSessions.Size = new System.Drawing.Size(950, 450);
            this.dgvSessions.TabIndex = 0;
            // 
            // tabSystem
            // 
            this.tabSystem.Controls.Add(this.groupBox2);
            this.tabSystem.Controls.Add(this.groupBox1);
            this.tabSystem.Location = new System.Drawing.Point(4, 25);
            this.tabSystem.Name = "tabSystem";
            this.tabSystem.Size = new System.Drawing.Size(992, 571);
            this.tabSystem.TabIndex = 4;
            this.tabSystem.Text = "⚙️ System";
            this.tabSystem.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.lblQueryResult);
            this.groupBox2.Controls.Add(this.dgvQueryResult);
            this.groupBox2.Controls.Add(this.btnRunQuery);
            this.groupBox2.Controls.Add(this.txtQuery);
            this.groupBox2.Location = new System.Drawing.Point(20, 200);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(950, 350);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "SQL Query";
            // 
            // lblQueryResult
            // 
            this.lblQueryResult.AutoSize = true;
            this.lblQueryResult.Location = new System.Drawing.Point(20, 320);
            this.lblQueryResult.Name = "lblQueryResult";
            this.lblQueryResult.Size = new System.Drawing.Size(110, 20);
            this.lblQueryResult.TabIndex = 3;
            this.lblQueryResult.Text = "Kết quả: 0 rows";
            // 
            // dgvQueryResult
            // 
            this.dgvQueryResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvQueryResult.BackgroundColor = System.Drawing.Color.White;
            this.dgvQueryResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQueryResult.Location = new System.Drawing.Point(20, 100);
            this.dgvQueryResult.Name = "dgvQueryResult";
            this.dgvQueryResult.RowHeadersWidth = 51;
            this.dgvQueryResult.RowTemplate.Height = 24;
            this.dgvQueryResult.Size = new System.Drawing.Size(910, 210);
            this.dgvQueryResult.TabIndex = 2;
            // 
            // btnRunQuery
            // 
            this.btnRunQuery.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRunQuery.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRunQuery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunQuery.ForeColor = System.Drawing.Color.White;
            this.btnRunQuery.Location = new System.Drawing.Point(810, 40);
            this.btnRunQuery.Name = "btnRunQuery";
            this.btnRunQuery.Size = new System.Drawing.Size(120, 35);
            this.btnRunQuery.TabIndex = 1;
            this.btnRunQuery.Text = "🚀 Run Query";
            this.btnRunQuery.UseVisualStyleBackColor = false;
            // 
            // txtQuery
            // 
            this.txtQuery.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuery.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtQuery.Location = new System.Drawing.Point(20, 40);
            this.txtQuery.Multiline = true;
            this.txtQuery.Name = "txtQuery";
            this.txtQuery.Size = new System.Drawing.Size(780, 50);
            this.txtQuery.TabIndex = 0;
            this.txtQuery.Text = "SELECT * FROM v$version";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.lblTotalTablespaces);
            this.groupBox1.Controls.Add(this.lblTotalUsers);
            this.groupBox1.Controls.Add(this.lblTotalSessions);
            this.groupBox1.Controls.Add(this.lblDBCreated);
            this.groupBox1.Controls.Add(this.lblDBName);
            this.groupBox1.Controls.Add(this.lblVersion);
            this.groupBox1.Location = new System.Drawing.Point(20, 20);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(950, 160);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin hệ thống";
            // 
            // lblTotalTablespaces
            // 
            this.lblTotalTablespaces.AutoSize = true;
            this.lblTotalTablespaces.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalTablespaces.Location = new System.Drawing.Point(500, 100);
            this.lblTotalTablespaces.Name = "lblTotalTablespaces";
            this.lblTotalTablespaces.Size = new System.Drawing.Size(109, 20);
            this.lblTotalTablespaces.TabIndex = 5;
            this.lblTotalTablespaces.Text = "Tablespaces: 0";
            // 
            // lblTotalUsers
            // 
            this.lblTotalUsers.AutoSize = true;
            this.lblTotalUsers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsers.Location = new System.Drawing.Point(500, 70);
            this.lblTotalUsers.Name = "lblTotalUsers";
            this.lblTotalUsers.Size = new System.Drawing.Size(65, 20);
            this.lblTotalUsers.TabIndex = 4;
            this.lblTotalUsers.Text = "Users: 0";
            // 
            // lblTotalSessions
            // 
            this.lblTotalSessions.AutoSize = true;
            this.lblTotalSessions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalSessions.Location = new System.Drawing.Point(500, 40);
            this.lblTotalSessions.Name = "lblTotalSessions";
            this.lblTotalSessions.Size = new System.Drawing.Size(85, 20);
            this.lblTotalSessions.TabIndex = 3;
            this.lblTotalSessions.Text = "Sessions: 0";
            // 
            // lblDBCreated
            // 
            this.lblDBCreated.AutoSize = true;
            this.lblDBCreated.Location = new System.Drawing.Point(30, 100);
            this.lblDBCreated.Name = "lblDBCreated";
            this.lblDBCreated.Size = new System.Drawing.Size(95, 20);
            this.lblDBCreated.TabIndex = 2;
            this.lblDBCreated.Text = "Created: N/A";
            // 
            // lblDBName
            // 
            this.lblDBName.AutoSize = true;
            this.lblDBName.Location = new System.Drawing.Point(30, 70);
            this.lblDBName.Name = "lblDBName";
            this.lblDBName.Size = new System.Drawing.Size(106, 20);
            this.lblDBName.TabIndex = 1;
            this.lblDBName.Text = "Database: N/A";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVersion.Location = new System.Drawing.Point(30, 40);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(91, 20);
            this.lblVersion.TabIndex = 0;
            this.lblVersion.Text = "Oracle: N/A";
            // 
            // tabPhanQuyen
            // 
            this.tabPhanQuyen.Controls.Add(this.splitContainerDac);
            this.tabPhanQuyen.Location = new System.Drawing.Point(4, 29);
            this.tabPhanQuyen.Name = "tabPhanQuyen";
            this.tabPhanQuyen.Padding = new System.Windows.Forms.Padding(3);
            this.tabPhanQuyen.Size = new System.Drawing.Size(992, 567);
            this.tabPhanQuyen.TabIndex = 5;
            this.tabPhanQuyen.Text = "📈 Phân Quyền (DAC)";
            this.tabPhanQuyen.UseVisualStyleBackColor = true;
            // 
            // splitContainerDac
            // 
            this.splitContainerDac.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerDac.Location = new System.Drawing.Point(3, 3);
            this.splitContainerDac.Name = "splitContainerDac";
            this.splitContainerDac.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerDac.Panel1
            // 
            this.splitContainerDac.Panel1.Controls.Add(this.gbGrantBox);
            // 
            // splitContainerDac.Panel2
            // 
            this.splitContainerDac.Panel2.Controls.Add(this.gbCheckPrivs);
            this.splitContainerDac.Size = new System.Drawing.Size(986, 561);
            this.splitContainerDac.SplitterDistance = 249;
            this.splitContainerDac.TabIndex = 0;
            // 
            // gbGrantBox
            // 
            this.gbGrantBox.Controls.Add(this.lblSchema);
            this.gbGrantBox.Controls.Add(this.cmbSchemas);
            this.gbGrantBox.Controls.Add(this.lblTable);
            this.gbGrantBox.Controls.Add(this.cmbTables);
            this.gbGrantBox.Controls.Add(this.lblGrantee);
            this.gbGrantBox.Controls.Add(this.cmbGrantee);
            this.gbGrantBox.Controls.Add(this.lblPrivs);
            this.gbGrantBox.Controls.Add(this.chkSelect);
            this.gbGrantBox.Controls.Add(this.chkInsert);
            this.gbGrantBox.Controls.Add(this.chkUpdate);
            this.gbGrantBox.Controls.Add(this.chkDelete);
            this.gbGrantBox.Controls.Add(this.chkWithGrant);
            this.gbGrantBox.Controls.Add(this.btnApplyPrivs);
            this.gbGrantBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbGrantBox.Location = new System.Drawing.Point(0, 0);
            this.gbGrantBox.Name = "gbGrantBox";
            this.gbGrantBox.Size = new System.Drawing.Size(986, 249);
            this.gbGrantBox.TabIndex = 0;
            this.gbGrantBox.TabStop = false;
            this.gbGrantBox.Text = "Cấp / Thu Hồi Quyền Trên Bảng (DAC)";
            // 
            // lblSchema
            // 
            this.lblSchema.AutoSize = true;
            this.lblSchema.Location = new System.Drawing.Point(20, 30);
            this.lblSchema.Name = "lblSchema";
            this.lblSchema.Size = new System.Drawing.Size(204, 20);
            this.lblSchema.TabIndex = 0;
            this.lblSchema.Text = "1. Chọn Schema (Chủ sở hữu):";
            // 
            // cmbSchemas
            // 
            this.cmbSchemas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSchemas.FormattingEnabled = true;
            this.cmbSchemas.Location = new System.Drawing.Point(20, 55);
            this.cmbSchemas.Name = "cmbSchemas";
            this.cmbSchemas.Size = new System.Drawing.Size(250, 28);
            this.cmbSchemas.TabIndex = 1;
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Location = new System.Drawing.Point(300, 30);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(186, 20);
            this.lblTable.TabIndex = 2;
            this.lblTable.Text = "2. Chọn Bảng (Table/View):";
            // 
            // cmbTables
            // 
            this.cmbTables.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTables.FormattingEnabled = true;
            this.cmbTables.Location = new System.Drawing.Point(300, 55);
            this.cmbTables.Name = "cmbTables";
            this.cmbTables.Size = new System.Drawing.Size(250, 28);
            this.cmbTables.TabIndex = 3;
            // 
            // lblGrantee
            // 
            this.lblGrantee.AutoSize = true;
            this.lblGrantee.Location = new System.Drawing.Point(580, 30);
            this.lblGrantee.Name = "lblGrantee";
            this.lblGrantee.Size = new System.Drawing.Size(215, 20);
            this.lblGrantee.TabIndex = 4;
            this.lblGrantee.Text = "3. Cấp/Thu hồi cho (User/Role):";
            // 
            // cmbGrantee
            // 
            this.cmbGrantee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGrantee.FormattingEnabled = true;
            this.cmbGrantee.Location = new System.Drawing.Point(580, 55);
            this.cmbGrantee.Name = "cmbGrantee";
            this.cmbGrantee.Size = new System.Drawing.Size(250, 28);
            this.cmbGrantee.TabIndex = 5;
            // 
            // lblPrivs
            // 
            this.lblPrivs.AutoSize = true;
            this.lblPrivs.Location = new System.Drawing.Point(20, 110);
            this.lblPrivs.Name = "lblPrivs";
            this.lblPrivs.Size = new System.Drawing.Size(97, 20);
            this.lblPrivs.TabIndex = 6;
            this.lblPrivs.Text = "4. Các Quyền:";
            // 
            // chkSelect
            // 
            this.chkSelect.AutoSize = true;
            this.chkSelect.Location = new System.Drawing.Point(40, 140);
            this.chkSelect.Name = "chkSelect";
            this.chkSelect.Size = new System.Drawing.Size(79, 24);
            this.chkSelect.TabIndex = 7;
            this.chkSelect.Text = "SELECT";
            this.chkSelect.UseVisualStyleBackColor = true;
            // 
            // chkInsert
            // 
            this.chkInsert.AutoSize = true;
            this.chkInsert.Location = new System.Drawing.Point(140, 140);
            this.chkInsert.Name = "chkInsert";
            this.chkInsert.Size = new System.Drawing.Size(78, 24);
            this.chkInsert.TabIndex = 8;
            this.chkInsert.Text = "INSERT";
            this.chkInsert.UseVisualStyleBackColor = true;
            // 
            // chkUpdate
            // 
            this.chkUpdate.AutoSize = true;
            this.chkUpdate.Location = new System.Drawing.Point(240, 140);
            this.chkUpdate.Name = "chkUpdate";
            this.chkUpdate.Size = new System.Drawing.Size(85, 24);
            this.chkUpdate.TabIndex = 9;
            this.chkUpdate.Text = "UPDATE";
            this.chkUpdate.UseVisualStyleBackColor = true;
            // 
            // chkDelete
            // 
            this.chkDelete.AutoSize = true;
            this.chkDelete.Location = new System.Drawing.Point(340, 140);
            this.chkDelete.Name = "chkDelete";
            this.chkDelete.Size = new System.Drawing.Size(81, 24);
            this.chkDelete.TabIndex = 10;
            this.chkDelete.Text = "DELETE";
            this.chkDelete.UseVisualStyleBackColor = true;
            // 
            // chkWithGrant
            // 
            this.chkWithGrant.AutoSize = true;
            this.chkWithGrant.Location = new System.Drawing.Point(40, 180);
            this.chkWithGrant.Name = "chkWithGrant";
            this.chkWithGrant.Size = new System.Drawing.Size(177, 24);
            this.chkWithGrant.TabIndex = 11;
            this.chkWithGrant.Text = "WITH GRANT OPTION";
            this.chkWithGrant.UseVisualStyleBackColor = true;
            // 
            // btnApplyPrivs
            // 
            this.btnApplyPrivs.BackColor = System.Drawing.Color.SteelBlue;
            this.btnApplyPrivs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyPrivs.ForeColor = System.Drawing.Color.White;
            this.btnApplyPrivs.Location = new System.Drawing.Point(580, 135);
            this.btnApplyPrivs.Name = "btnApplyPrivs";
            this.btnApplyPrivs.Size = new System.Drawing.Size(250, 35);
            this.btnApplyPrivs.TabIndex = 12;
            this.btnApplyPrivs.Text = "Áp Dụng (Dùng khi tick/bỏ tick)";
            this.btnApplyPrivs.UseVisualStyleBackColor = false;
            // 
            // gbCheckPrivs
            // 
            this.gbCheckPrivs.Controls.Add(this.lblCheckUserRole);
            this.gbCheckPrivs.Controls.Add(this.cmbCheckGrantee);
            this.gbCheckPrivs.Controls.Add(this.dgvCurrentPrivs);
            this.gbCheckPrivs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbCheckPrivs.Location = new System.Drawing.Point(0, 0);
            this.gbCheckPrivs.Name = "gbCheckPrivs";
            this.gbCheckPrivs.Size = new System.Drawing.Size(986, 308);
            this.gbCheckPrivs.TabIndex = 0;
            this.gbCheckPrivs.TabStop = false;
            this.gbCheckPrivs.Text = "Tra Cứu Quyền Hiện Tại";
            // 
            // lblCheckUserRole
            // 
            this.lblCheckUserRole.AutoSize = true;
            this.lblCheckUserRole.Location = new System.Drawing.Point(20, 30);
            this.lblCheckUserRole.Name = "lblCheckUserRole";
            this.lblCheckUserRole.Size = new System.Drawing.Size(246, 20);
            this.lblCheckUserRole.TabIndex = 0;
            this.lblCheckUserRole.Text = "Chọn User hoặc Role để xem quyền:";
            // 
            // cmbCheckGrantee
            // 
            this.cmbCheckGrantee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCheckGrantee.FormattingEnabled = true;
            this.cmbCheckGrantee.Location = new System.Drawing.Point(20, 55);
            this.cmbCheckGrantee.Name = "cmbCheckGrantee";
            this.cmbCheckGrantee.Size = new System.Drawing.Size(300, 28);
            this.cmbCheckGrantee.TabIndex = 1;
            // 
            // dgvCurrentPrivs
            // 
            this.dgvCurrentPrivs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCurrentPrivs.BackgroundColor = System.Drawing.Color.White;
            this.dgvCurrentPrivs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCurrentPrivs.Location = new System.Drawing.Point(20, 100);
            this.dgvCurrentPrivs.Name = "dgvCurrentPrivs";
            this.dgvCurrentPrivs.RowHeadersWidth = 51;
            this.dgvCurrentPrivs.RowTemplate.Height = 24;
            this.dgvCurrentPrivs.Size = new System.Drawing.Size(946, 188);
            this.dgvCurrentPrivs.TabIndex = 2;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblWelcome,
            this.toolStripStatusLabel1,
            this.lblContainerInfo,
            this.btnSwitchContainer,
            this.btnShowPDBs});
            this.statusStrip1.Location = new System.Drawing.Point(0, 600);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1000, 26);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(124, 20);
            this.lblWelcome.Text = "Chào SYS Admin";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(13, 20);
            this.toolStripStatusLabel1.Text = "|";
            // 
            // lblContainerInfo
            // 
            this.lblContainerInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContainerInfo.Name = "lblContainerInfo";
            this.lblContainerInfo.Size = new System.Drawing.Size(119, 20);
            this.lblContainerInfo.Text = "Non-CDB Mode";
            this.lblContainerInfo.Visible = false;
            // 
            // btnSwitchContainer
            // 
            this.btnSwitchContainer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSwitchContainer.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSwitchContainer.Name = "btnSwitchContainer";
            this.btnSwitchContainer.Size = new System.Drawing.Size(123, 24);
            this.btnSwitchContainer.Text = "🔀 Switch PDB";
            this.btnSwitchContainer.Visible = false;
            // 
            // btnShowPDBs
            // 
            this.btnShowPDBs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnShowPDBs.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnShowPDBs.Name = "btnShowPDBs";
            this.btnShowPDBs.Size = new System.Drawing.Size(102, 24);
            this.btnShowPDBs.Text = "📋 PDB List";
            this.btnShowPDBs.Visible = false;
            // 
            // timerSessionRefresh
            // 
            this.timerSessionRefresh.Interval = 10000;
            // 
            // frmAdminDashboard
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1000, 626);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1018, 673);
            this.Name = "frmAdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard - Quản lý Hệ thống Oracle";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tabControl1.ResumeLayout(false);
            this.tabUsers.ResumeLayout(false);
            this.tabUsers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.tabTablespace.ResumeLayout(false);
            this.tabTablespace.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTablespace)).EndInit();
            this.tabProfile.ResumeLayout(false);
            this.tabProfile.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProfileDetails)).EndInit();
            this.tabSession.ResumeLayout(false);
            this.tabSession.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).EndInit();
            this.tabSystem.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQueryResult)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPhanQuyen.ResumeLayout(false);
            this.splitContainerDac.Panel1.ResumeLayout(false);
            this.splitContainerDac.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerDac)).EndInit();
            this.splitContainerDac.ResumeLayout(false);
            this.gbGrantBox.ResumeLayout(false);
            this.gbGrantBox.PerformLayout();
            this.gbCheckPrivs.ResumeLayout(false);
            this.gbCheckPrivs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrentPrivs)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_AssignTablespace;
        private System.Windows.Forms.Button btn_AssignProFile;

    }
}