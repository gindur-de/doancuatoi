Imports System.Data
Imports System.Data.SqlClient
Imports Windows.Win32.System

Public Class qlsv
    Dim connectionString As String = "Data Source=DESKTOP-DA6I4LK;Initial Catalog=QuanLySinhVien;Integrated Security=True;TrustServerCertificate=True"

    ' Load danh sách sinh viên
    Private Sub LoadSinhVien()
        Using conn As New System.Data.SqlClient.SqlConnection(connectionString)

            Dim cmd As New SqlCommand("SELECT * FROM SinhVien", conn)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            data_thongtin.DataSource = dt
        End Using
    End Sub

    Private Sub qlsv_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSinhVien()
    End Sub

    ' ===== Nút thêm sinh viên =====
    Private Sub bt_them_Click(sender As Object, e As EventArgs) Handles bt_them.Click
        Dim f As New sinhvien()
        If f.ShowDialog() = DialogResult.OK Then
            Using conn As New System.Data.SqlClient.SqlConnection(connectionString)

                conn.Open()
                Dim sql As String = "INSERT INTO SinhVien(MaSV, HoTen, GioiTinh, DiaChi, MaLop) VALUES(@MaSV,@HoTen,@GioiTinh,@DiaChi,@MaLop)"
                Dim cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaSV", f.txtmasv.Text)
                cmd.Parameters.AddWithValue("@HoTen", f.txthoten.Text)
                cmd.Parameters.AddWithValue("@GioiTinh", f.txtgioitinh.Text)
                cmd.Parameters.AddWithValue("@DiaChi", f.txtdiachi.Text)
                cmd.Parameters.AddWithValue("@MaLop", f.txtmalop.Text)
                cmd.Parameters.Add(("@NgaySinh", f.txtngaysinh.Text))
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
            LoadSinhVien()
        End If
    End Sub

    ' ===== Nút sửa sinh viên =====
    Private Sub bt_sua_Click(sender As Object, e As EventArgs) Handles bt_sua.Click
        If data_thongtin.CurrentRow Is Nothing Then Return
        Dim row As DataGridViewRow = data_thongtin.CurrentRow
        Dim f As New sinhvien()
        ' Gán dữ liệu vào form con
        f.txtmasv.Text = row.Cells("MaSV").Value.ToString()
        f.txthoten.Text = row.Cells("HoTen").Value.ToString()
        f.txtgioitinh.Text = row.Cells("GioiTinh").Value.ToString()
        f.txtdiachi.Text = row.Cells("DiaChi").Value.ToString()
        f.txtmalop.Text = row.Cells("MaLop").Value.ToString()

        If f.ShowDialog() = DialogResult.OK Then
            Using conn As New System.Data.SqlClient.SqlConnection(connectionString)

                conn.Open()
                Dim sql As String = "UPDATE SinhVien SET HoTen=@HoTen, GioiTinh=@GioiTinh, DiaChi=@DiaChi, MaLop=@MaLop WHERE MaSV=@MaSV"
                Dim cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaSV", f.txtmasv.Text)
                cmd.Parameters.AddWithValue("@HoTen", f.txthoten.Text)
                cmd.Parameters.AddWithValue("@GioiTinh", f.txtgioitinh.Text)
                cmd.Parameters.AddWithValue("@DiaChi", f.txtdiachi.Text)
                cmd.Parameters.AddWithValue("@MaLop", f.txtmalop.Text)
                cmd.ExecuteNonQuery()
            End Using
            LoadSinhVien()
        End If
    End Sub

    ' ===== Nút xóa sinh viên =====
    Private Sub bt_xoa_Click(sender As Object, e As EventArgs) Handles bt_xoa.Click
        If data_thongtin.CurrentRow Is Nothing Then Return
        Dim maSV As String = data_thongtin.CurrentRow.Cells("MaSV").Value.ToString()
        If MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xóa", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Using conn As New System.Data.SqlClient.SqlConnection(connectionString)

                conn.Open()
                Dim sql As String = "DELETE FROM SinhVien WHERE MaSV=@MaSV"
                Dim cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaSV", maSV)
                cmd.ExecuteNonQuery()
            End Using
            LoadSinhVien()
        End If
    End Sub

    ' ===== Nút tìm kiếm =====
    Private Sub bttimkiem_Click(sender As Object, e As EventArgs) Handles bt_timkiem.Click
        Dim keyword As String = bt_timkiem.Text.Trim()
        Using conn As New System.Data.SqlClient.SqlConnection(connectionString)

            Dim sql As String = "SELECT * FROM SinhVien WHERE HoTen LIKE @kw OR MaSV LIKE @kw"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@kw", "%" & keyword & "%")
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            data_thongtin.DataSource = dt
        End Using
    End Sub
End Class
