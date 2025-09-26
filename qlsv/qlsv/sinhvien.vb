Imports System.Windows.Forms

Public Class sinhvien

    Public ReadOnly Property MaLop As String
        Get
            Return txtmalop.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property HoTen As String
        Get
            Return txthoten.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property GioiTinh As String
        Get
            Return txtgioitinh.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property DiaChi As String
        Get
            Return txtdiachi.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property MaSV As String
        Get
            Return txtmasv.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property NgaySinh As Date
        Get
            Dim d As Date
            Date.TryParse(txtngaysinh.Text.Trim(), d)
            Return d
        End Get
    End Property

    Public Sub SetData(maSV As String, hoTen As String, gioiTinh As String, diaChi As String, maLop As String, ngaySinh As Date)
        txtmasv.Text = maSV
        txthoten.Text = hoTen
        txtgioitinh.Text = gioiTinh
        txtdiachi.Text = diaChi
        txtmalop.Text = maLop
        txtngaysinh.Text = ngaySinh

        txtmasv.ReadOnly = True
    End Sub

    Private Sub sinhvien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = bt_ok
        Me.CancelButton = bt_huy

        If String.IsNullOrWhiteSpace(txtngaysinh.Text) Then
            txtngaysinh.Text = Date.Today.AddYears(-18).ToString("yyyy-MM-dd")
        End If

    End Sub

    Private Sub bt_ok_Click(sender As Object, e As EventArgs) Handles bt_ok.Click
        Dim d As Date
        If String.IsNullOrWhiteSpace(MaSV) OrElse
           String.IsNullOrWhiteSpace(HoTen) OrElse
           String.IsNullOrWhiteSpace(GioiTinh) OrElse
           String.IsNullOrWhiteSpace(DiaChi) OrElse
           String.IsNullOrWhiteSpace(MaLop) OrElse
           String.IsNullOrWhiteSpace(txtngaysinh.Text.Trim()) OrElse
           Not Date.TryParse(txtngaysinh.Text.Trim(), d) Then

            MessageBox.Show("Vui lòng nhập đầy đủ thông tin và Ngày sinh hợp lệ (ví dụ: 2005-10-01).",
                            "Thiếu/không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub bt_huy_Click(sender As Object, e As EventArgs) Handles bt_huy.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
