using System;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace DoAnNhom_BMCSDL
{

    public static class DatabaseManager
    {
        public static string AdminConnectionString { get; set; }
        private static string AdminHost { get; set; }
        private static string AdminPort { get; set; }
        private static string AdminServiceType { get; set; }
        private static string AdminServiceValue { get; set; }
        public static string CurrentUserConnectionString { get; private set; }
        public static string CurrentUsername { get; private set; }
        public static bool IsCDB { get; private set; } // NEW: Xác định CDB hay non-CDB
        public static string CurrentContainer { get; private set; } // NEW: Container hiện tại

        /// <summary>
        /// Lưu cấu hình Admin - HỖ TRỢ CẢ CDB/PDB
        /// </summary>
        public static void SetAdminConnection(string host, string port, string serviceType, string serviceValue, string adminUser, string adminPass)
        {
            AdminHost = host;
            AdminPort = port;
            AdminServiceType = serviceType;
            AdminServiceValue = serviceValue;

            string connectData = $"({AdminServiceType}={AdminServiceValue})";
            AdminConnectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={AdminHost})(PORT={AdminPort}))" +
                                   $"(CONNECT_DATA={connectData}));User Id={adminUser};Password={adminPass};DBA Privilege=SYSDBA;";
        }

        /// <summary>
        /// Đăng nhập user - TỰ ĐỘNG PHÁT HIỆN CDB/PDB
        /// </summary>
        public static bool AttemptUserLogin(string username, string password)
        {
            if (string.IsNullOrEmpty(AdminHost))
            {
                MessageBox.Show("Chưa cấu hình kết nối admin (SYS).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string connectData = $"({AdminServiceType}={AdminServiceValue})";
            string tempConnectionString;

            if (username.Trim().ToUpper() == "SYS")
            {
                tempConnectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={AdminHost})(PORT={AdminPort}))" +
                                       $"(CONNECT_DATA={connectData}));User Id={username};Password={password};DBA Privilege=SYSDBA;";
            }
            else
            {
                tempConnectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={AdminHost})(PORT={AdminPort}))" +
                                       $"(CONNECT_DATA={connectData}));User Id={username};Password={password};";
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(tempConnectionString))
                {
                    conn.Open();

                    // KIỂM TRA CDB/PDB - QUAN TRỌNG!
                    CheckCDBStatus(conn);

                    CurrentUserConnectionString = tempConnectionString;
                    CurrentUsername = username;
                    return true;
                }
            }
            catch (OracleException ex)
            {
                MessageBox.Show($"Đăng nhập thất bại:\n{GetOracleErrorMessage(ex)}", "Lỗi Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
        /// <summary>
        /// KIỂM TRA VÀ XÁC ĐỊNH CDB/PDB
        /// </summary>
        private static void CheckCDBStatus(OracleConnection connection)
        {
            try
            {
                // Kiểm tra xem database có phải CDB không
                string checkCDBSql = "SELECT CDB FROM V$DATABASE";
                using (OracleCommand cmd = new OracleCommand(checkCDBSql, connection))
                {
                    string cdbStatus = cmd.ExecuteScalar()?.ToString();
                    IsCDB = (cdbStatus == "YES");

                    if (IsCDB)
                    {
                        // Lấy container hiện tại
                        string containerSql = "SELECT SYS_CONTEXT('USERENV', 'CON_NAME') FROM DUAL";
                        using (OracleCommand containerCmd = new OracleCommand(containerSql, connection))
                        {
                            CurrentContainer = containerCmd.ExecuteScalar()?.ToString() ?? "CDB$ROOT";
                        }

                        MessageBox.Show($"Kết nối thành công CDB!\nContainer: {CurrentContainer}",
                                      "CDB Detected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        CurrentContainer = "NON-CDB";
                        MessageBox.Show("Kết nối thành công Non-CDB Database!",
                                      "Non-CDB", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                // Nếu không thể kiểm tra, mặc định là Non-CDB
                IsCDB = false;
                CurrentContainer = "NON-CDB";
                Console.WriteLine($"Không thể xác định CDB status: {ex.Message}");
            }
        }

        /// <summary>
        /// CHUYỂN ĐỔI CONTAINER (CHO CDB) - PHIÊN BẢN SỬA LỖI
        /// </summary>
        public static bool SwitchContainer(string containerName)
        {
            if (!IsCDB)
            {
                MessageBox.Show("Database này không phải CDB!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(CurrentUserConnectionString))
                {
                    conn.Open();

                    // THỰC THI LỆNH ALTER SESSION để chuyển container
                    string switchSql = $"ALTER SESSION SET CONTAINER = \"{containerName}\"";

                    using (OracleCommand cmd = new OracleCommand(switchSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                        CurrentContainer = containerName;

                        MessageBox.Show($"Đã chuyển sang container: {containerName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi chuyển container: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// LẤY DANH SÁCH PDBs (CHO CDB)
        /// </summary>
        public static DataTable GetPDBList()
        {
            DataTable dt = new DataTable();

            if (!IsCDB)
            {
                MessageBox.Show("Database này không phải CDB!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return dt;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(CurrentUserConnectionString))
                {
                    conn.Open();
                    string pdbSql = @"SELECT NAME, OPEN_MODE, RESTRICTED, OPEN_TIME 
                                     FROM V$PDBS 
                                     ORDER BY NAME";

                    OracleDataAdapter da = new OracleDataAdapter(pdbSql, conn);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lấy danh sách PDB: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }
        /// <summary>
        /// Kiểm tra một chuỗi kết nối bất kỳ (dùng cho nút Test)
        /// </summary>
        public static bool TestConnection(string connectionString)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (OracleException ex)
            {
                // Bắt lỗi cụ thể để hiển thị
                MessageBox.Show($"Kết nối thất bại:\n{GetOracleErrorMessage(ex)}", "Lỗi Oracle", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }





        // === PHẦN LOGIC ĐĂNG KÝ USER ===

        /// <summary>
        /// Đăng ký user mới bằng cách gọi SP_TAOUSER_TUDONG
        /// Nó PHẢI dùng chuỗi kết nối Admin (SYS) đã lưu.
        /// </summary>
        public static void RegisterNewUser(string newUsername, string newPassword)
        {
            if (string.IsNullOrEmpty(AdminConnectionString))
            {
                throw new InvalidOperationException("Kết nối Admin (SYS) chưa được thiết lập để thực hiện đăng ký.");
            }

            // Kết nối bằng quyền SYS
            using (OracleConnection adminConn = new OracleConnection(AdminConnectionString))
            {
                try
                {
                    adminConn.Open();
                    using (OracleCommand cmd = new OracleCommand("sp_TaoUser_TuDong", adminConn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Thêm tham số
                        cmd.Parameters.Add("p_username", OracleDbType.Varchar2).Value = newUsername;
                        cmd.Parameters.Add("p_password", OracleDbType.Varchar2).Value = newPassword;

                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Tạo user '{newUsername}' thành công!", "Đăng ký thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (OracleException ex)
                {
                    // Bắt các lỗi từ SP (ví dụ: "User đã tồn tại" ORA-20002)
                    throw new Exception($"Lỗi từ Oracle khi đăng ký:\n{ex.Message}", ex);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Lỗi hệ thống: {ex.Message}", ex);
                }
            }
        }

        // Hàm tiện ích lấy thông báo lỗi (từ FormConec.cs của bạn)
        private static string GetOracleErrorMessage(OracleException ex)
        {
            switch (ex.Number)
            {
                case 12154: return "TNS: Không thể xử lý tên service (SID/Service Name sai)";
                case 12541: return "TNS: Không có listener (Port sai hoặc Oracle không chạy)";
                case 12514: return "TNS: Listener không biết SID/Service Name được yêu cầu";
                case 1017: return "Tên đăng nhập hoặc mật khẩu không đúng";
                case 28000: return "Tài khoản bị khóa";
                case 28001: return "Mật khẩu đã hết hạn";
                case 28009: return "Kết nối với SYSDBA hoặc SYSOPER không hợp lệ";
                default: return ex.Message;
            }
        }
    }

    // Bạn có thể xóa lớp ConnectionInfo khỏi file này nếu nó đã ở file khác
    // Tôi để tạm ở đây vì file gốc của bạn có
    public class ConnectionInfo
    {
        public string Hostname { get; set; }
        public string Port { get; set; }
        public string Username { get; set; }
        public string ServiceType { get; set; } // "SID" hoặc "SERVICE_NAME"
        public string ServiceValue { get; set; }
        public bool IsSYSDBA { get; set; }
        public string ConnectionString { get; set; }
        public DateTime ConnectionTime { get; set; }

        public override string ToString()
        {
            return $"User: {Username} | Host: {Hostname}:{Port} | Service: {ServiceValue} ({ServiceType}) | SYSDBA: {IsSYSDBA} | Time: {ConnectionTime:HH:mm dd/MM/yyyy}";
        }
    }
}