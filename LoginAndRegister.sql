---- quang trong neu phien ban ban la orcl 12+ tro len ban khong ðuoc phep tao user thong thuong (local user) ? CDB$ROOT.
SET SERVEROUTPUT ON;
--Phien ban moi phai vao container con truoc 
-- Ch?y b?ng SYS
---1 Kiem tra khi ðang ? CDB$ROOT ðe xem danh sách.
SHOW PDBS
--2 Ban vao Chuyen vào PDB: 
--Code da su ly ALTER SESSION SET CONTAINER = XEPDB1;

------T?o user ( ??ng k? )---
CREATE OR REPLACE PROCEDURE sp_TaoUser_TuDong (
    p_username IN VARCHAR2,
    p_password IN VARCHAR2
)
AS
    v_is_cdb VARCHAR2(3);
    v_container_name VARCHAR2(128);
    v_username_sanitized VARCHAR2(128);
    v_password_sanitized VARCHAR2(256);
    v_sql_stmt VARCHAR2(1000);
BEGIN
    -- 1. Kiem tra kien truc
    SELECT CDB INTO v_is_cdb FROM V$DATABASE;

    -- 2. Lam sach ten user va mat khau
    v_username_sanitized := DBMS_ASSERT.SIMPLE_SQL_NAME(p_username);
    v_password_sanitized := REPLACE(p_password, '"', '""'); -- De phong mat khau co dau "

    IF v_is_cdb = 'YES' THEN
        v_container_name := SYS_CONTEXT('USERENV', 'CON_NAME');
        IF v_container_name = 'CDB$ROOT' THEN
            RAISE_APPLICATION_ERROR(-20003, 'Trong CDB$ROOT, username ph?i b?t ??u b?ng C## ho?c c## ?? t?o common user.');
        ELSE
            v_sql_stmt := 'CREATE USER ' || v_username_sanitized || ' IDENTIFIED BY "' || v_password_sanitized || '"';
            EXECUTE IMMEDIATE v_sql_stmt; -- Khong dung 'USING' nua

            -------------------------------------------------
            EXECUTE IMMEDIATE 'GRANT CONNECT TO ' || v_username_sanitized;
            
            DBMS_OUTPUT.PUT_LINE('==> Da tao user ' || v_username_sanitized || ' (PDB: ' || v_container_name || ') v?i quy?n CONNECT.');
        END IF;
    ELSE
        -------------------------------------------------
        v_sql_stmt := 'CREATE USER ' || v_username_sanitized || ' IDENTIFIED BY "' || v_password_sanitized || '"';
        EXECUTE IMMEDIATE v_sql_stmt; -- Khong dung 'USING' nua
        
        EXECUTE IMMEDIATE 'GRANT CONNECT TO ' || v_username_sanitized;
        
        DBMS_OUTPUT.PUT_LINE('==> Da tao user ' || v_username_sanitized || ' (Non-CDB) v?i quy?n CONNECT.');
    END IF;
EXCEPTION
    WHEN OTHERS THEN
        DBMS_OUTPUT.PUT_LINE('Loi: ' || SQLERRM);
        RAISE;
END;
/
---test tao user --
exec sp_TaoUser_TuDong('QuanLyBenhNhan','mk123')
SELECT username, created
FROM all_users
ORDER BY created DESC;