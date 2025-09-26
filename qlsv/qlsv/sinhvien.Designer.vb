<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class sinhvien
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(sinhvien))
        Label1 = New Label()
        txthoten = New TextBox()
        txtgioitinh = New TextBox()
        Label2 = New Label()
        txtmasv = New TextBox()
        Label3 = New Label()
        txtdiachi = New TextBox()
        Label4 = New Label()
        txtmalop = New TextBox()
        Label5 = New Label()
        bt_ok = New Button()
        bt_huy = New Button()
        SqlCommand1 = New Microsoft.Data.SqlClient.SqlCommand()
        Label6 = New Label()
        txtngaysinh = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label1.ForeColor = Color.Fuchsia
        Label1.Location = New Point(99, 101)
        Label1.Name = "Label1"
        Label1.Size = New Size(70, 23)
        Label1.TabIndex = 0
        Label1.Text = "Họ Tên "
        ' 
        ' txthoten
        ' 
        txthoten.Location = New Point(215, 98)
        txthoten.Name = "txthoten"
        txthoten.Size = New Size(272, 27)
        txthoten.TabIndex = 1
        ' 
        ' txtgioitinh
        ' 
        txtgioitinh.Location = New Point(215, 149)
        txtgioitinh.Name = "txtgioitinh"
        txtgioitinh.Size = New Size(272, 27)
        txtgioitinh.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label2.ForeColor = Color.Fuchsia
        Label2.Location = New Point(99, 152)
        Label2.Name = "Label2"
        Label2.Size = New Size(83, 23)
        Label2.TabIndex = 2
        Label2.Text = "Giới Tính"
        ' 
        ' txtmasv
        ' 
        txtmasv.Location = New Point(215, 261)
        txtmasv.Name = "txtmasv"
        txtmasv.Size = New Size(272, 27)
        txtmasv.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label3.ForeColor = Color.Fuchsia
        Label3.Location = New Point(99, 264)
        Label3.Name = "Label3"
        Label3.Size = New Size(110, 23)
        Label3.TabIndex = 6
        Label3.Text = "Mã sinh viên"
        ' 
        ' txtdiachi
        ' 
        txtdiachi.Location = New Point(215, 210)
        txtdiachi.Name = "txtdiachi"
        txtdiachi.Size = New Size(272, 27)
        txtdiachi.TabIndex = 5
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label4.ForeColor = Color.Fuchsia
        Label4.Location = New Point(99, 213)
        Label4.Name = "Label4"
        Label4.Size = New Size(65, 23)
        Label4.TabIndex = 4
        Label4.Text = "Địa chỉ"
        ' 
        ' txtmalop
        ' 
        txtmalop.Location = New Point(215, 52)
        txtmalop.Name = "txtmalop"
        txtmalop.Size = New Size(272, 27)
        txtmalop.TabIndex = 9
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label5.ForeColor = Color.Fuchsia
        Label5.Location = New Point(99, 55)
        Label5.Name = "Label5"
        Label5.Size = New Size(67, 23)
        Label5.TabIndex = 8
        Label5.Text = "Mã lớp"
        ' 
        ' bt_ok
        ' 
        bt_ok.ForeColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        bt_ok.Location = New Point(99, 349)
        bt_ok.Name = "bt_ok"
        bt_ok.Size = New Size(125, 44)
        bt_ok.TabIndex = 10
        bt_ok.Text = "OK"
        bt_ok.UseVisualStyleBackColor = True
        ' 
        ' bt_huy
        ' 
        bt_huy.ForeColor = Color.Goldenrod
        bt_huy.Location = New Point(335, 349)
        bt_huy.Name = "bt_huy"
        bt_huy.Size = New Size(125, 44)
        bt_huy.TabIndex = 11
        bt_huy.Text = "Cancel"
        bt_huy.UseVisualStyleBackColor = True
        ' 
        ' SqlCommand1
        ' 
        SqlCommand1.CommandTimeout = 30
        SqlCommand1.EnableOptimizedParameterBinding = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label6.ForeColor = Color.Fuchsia
        Label6.Location = New Point(99, 314)
        Label6.Name = "Label6"
        Label6.Size = New Size(86, 23)
        Label6.TabIndex = 12
        Label6.Text = "ngày sinh"
        ' 
        ' txtngaysinh
        ' 
        txtngaysinh.Location = New Point(215, 316)
        txtngaysinh.Name = "txtngaysinh"
        txtngaysinh.Size = New Size(272, 27)
        txtngaysinh.TabIndex = 13
        ' 
        ' sinhvien
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(580, 450)
        Controls.Add(txtngaysinh)
        Controls.Add(Label6)
        Controls.Add(bt_huy)
        Controls.Add(bt_ok)
        Controls.Add(txtmalop)
        Controls.Add(Label5)
        Controls.Add(txtmasv)
        Controls.Add(Label3)
        Controls.Add(txtdiachi)
        Controls.Add(Label4)
        Controls.Add(txtgioitinh)
        Controls.Add(Label2)
        Controls.Add(txthoten)
        Controls.Add(Label1)
        Name = "sinhvien"
        Text = "sinhvien"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txthoten As TextBox
    Friend WithEvents txtgioitinh As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtmasv As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtdiachi As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtmalop As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents bt_ok As Button
    Friend WithEvents bt_huy As Button
    Friend WithEvents SqlCommand1 As Microsoft.Data.SqlClient.SqlCommand
    Friend WithEvents Label6 As Label
    Friend WithEvents txtngaysinh As TextBox
End Class
