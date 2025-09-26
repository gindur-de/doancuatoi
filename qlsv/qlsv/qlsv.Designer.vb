<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class qlsv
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(qlsv))
        data_thongtin = New DataGridView()
        Label1 = New Label()
        bt_them = New Button()
        bt_timkiem = New Button()
        bt_xoa = New Button()
        bt_sua = New Button()
        TextBox1 = New TextBox()
        GroupBox1 = New GroupBox()
        Label2 = New Label()
        ComboBox1 = New ComboBox()
        CType(data_thongtin, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' data_thongtin
        ' 
        data_thongtin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        data_thongtin.Location = New Point(16, 112)
        data_thongtin.Margin = New Padding(4)
        data_thongtin.Name = "data_thongtin"
        data_thongtin.RowHeadersWidth = 51
        data_thongtin.Size = New Size(1114, 549)
        data_thongtin.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.ForeColor = Color.Red
        Label1.Location = New Point(63, 49)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(86, 25)
        Label1.TabIndex = 1
        Label1.Text = "tìm kiếm"
        ' 
        ' bt_them
        ' 
        bt_them.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        bt_them.ForeColor = SystemColors.ActiveCaption
        bt_them.Location = New Point(1175, 131)
        bt_them.Margin = New Padding(4)
        bt_them.Name = "bt_them"
        bt_them.Size = New Size(129, 36)
        bt_them.TabIndex = 2
        bt_them.Text = "thêm"
        bt_them.UseVisualStyleBackColor = True
        ' 
        ' bt_timkiem
        ' 
        bt_timkiem.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        bt_timkiem.ForeColor = SystemColors.ActiveCaption
        bt_timkiem.Location = New Point(946, 49)
        bt_timkiem.Margin = New Padding(4)
        bt_timkiem.Name = "bt_timkiem"
        bt_timkiem.Size = New Size(129, 36)
        bt_timkiem.TabIndex = 3
        bt_timkiem.Text = "tìm kiếm"
        bt_timkiem.UseVisualStyleBackColor = True
        ' 
        ' bt_xoa
        ' 
        bt_xoa.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        bt_xoa.ForeColor = SystemColors.ActiveCaption
        bt_xoa.Location = New Point(1175, 273)
        bt_xoa.Margin = New Padding(4)
        bt_xoa.Name = "bt_xoa"
        bt_xoa.Size = New Size(129, 36)
        bt_xoa.TabIndex = 4
        bt_xoa.Text = "xóa"
        bt_xoa.UseVisualStyleBackColor = True
        ' 
        ' bt_sua
        ' 
        bt_sua.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        bt_sua.ForeColor = SystemColors.ActiveCaption
        bt_sua.Location = New Point(1175, 207)
        bt_sua.Margin = New Padding(4)
        bt_sua.Name = "bt_sua"
        bt_sua.Size = New Size(129, 36)
        bt_sua.TabIndex = 5
        bt_sua.Text = "sửa"
        bt_sua.UseVisualStyleBackColor = True
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(176, 51)
        TextBox1.Margin = New Padding(4)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(733, 31)
        TextBox1.TabIndex = 6
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(ComboBox1)
        GroupBox1.ForeColor = Color.Red
        GroupBox1.Location = New Point(1155, 410)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(191, 219)
        GroupBox1.TabIndex = 7
        GroupBox1.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(20, 43)
        Label2.Name = "Label2"
        Label2.Size = New Size(39, 25)
        Label2.TabIndex = 1
        Label2.Text = "lớp"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(20, 81)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(151, 33)
        ComboBox1.TabIndex = 0
        ' 
        ' qlsv
        ' 
        AutoScaleDimensions = New SizeF(11F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1380, 699)
        Controls.Add(GroupBox1)
        Controls.Add(TextBox1)
        Controls.Add(bt_sua)
        Controls.Add(bt_xoa)
        Controls.Add(bt_timkiem)
        Controls.Add(bt_them)
        Controls.Add(Label1)
        Controls.Add(data_thongtin)
        Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        Margin = New Padding(4)
        Name = "qlsv"
        Text = "quản lí sinh viên"
        CType(data_thongtin, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents data_thongtin As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents bt_them As Button
    Friend WithEvents bt_timkiem As Button
    Friend WithEvents bt_xoa As Button
    Friend WithEvents bt_sua As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ComboBox1 As ComboBox
End Class
