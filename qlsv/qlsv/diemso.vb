Imports System.Data
Imports System.Data.SqlClient
Public Class diemso




    Private ReadOnly connectionString As String =
            "Data Source=DESKTOP-DA6I4LK;Initial Catalog=QuanLySinhVien;Integrated Security=True;TrustServerCertificate=True"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            data_ketqua.AutoGenerateColumns = True
        End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btntimkiemds.Click
        Dim masv As String = txttimkiemds.Text.Trim()
        If String.IsNullOrEmpty(masv) Then
            MessageBox.Show("Vui lòng nhập mã sinh viên (masv).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txttimkiemds.Focus()
            Exit Sub
        End If


        Dim sql As String =
                "SELECT mamon AS [Mã môn], tensv AS [Tên SV], diem AS [Điểm] " &
                "FROM ketqua WHERE masv = @masv;"


        Try
            Using con As New SqlClient.SqlConnection("Data Source=DESKTOP-DA6I4LK;Initial Catalog=QuanLySinhVien;Integrated Security=True;Trust Server Certificate=True")
                con.Open()
                MessageBox.Show("Kết nối OK")
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối: " & ex.Message)
        End Try
    End Sub

    ' Nhấn Enter trong ô mã SV để tìm nhanh
    Private Sub txtMaSV_KeyDown(sender As Object, e As KeyEventArgs) Handles txttimkiemds.KeyDown
            If e.KeyCode = Keys.Enter Then
            btntimkiemds.PerformClick()
            e.SuppressKeyPress = True
            End If
        End Sub

    End Class
