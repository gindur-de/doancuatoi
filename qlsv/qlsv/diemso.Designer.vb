<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class diemso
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
        Label1 = New Label()
        btntimkiemds = New Button()
        txttimkiemds = New TextBox()
        data_ketqua = New DataGridView()
        CType(data_ketqua, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label1.Location = New Point(70, 41)
        Label1.Name = "Label1"
        Label1.Size = New Size(130, 23)
        Label1.TabIndex = 0
        Label1.Text = "nhập thông tin"
        ' 
        ' btntimkiemds
        ' 
        btntimkiemds.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        btntimkiemds.Location = New Point(709, 42)
        btntimkiemds.Name = "btntimkiemds"
        btntimkiemds.Size = New Size(94, 29)
        btntimkiemds.TabIndex = 1
        btntimkiemds.Text = "tìm kiếm"
        btntimkiemds.UseVisualStyleBackColor = True
        ' 
        ' txttimkiemds
        ' 
        txttimkiemds.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        txttimkiemds.Location = New Point(223, 41)
        txttimkiemds.Name = "txttimkiemds"
        txttimkiemds.Size = New Size(433, 30)
        txttimkiemds.TabIndex = 2
        ' 
        ' data_ketqua
        ' 
        data_ketqua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        data_ketqua.Location = New Point(21, 87)
        data_ketqua.Name = "data_ketqua"
        data_ketqua.RowHeadersWidth = 51
        data_ketqua.Size = New Size(895, 301)
        data_ketqua.TabIndex = 3
        ' 
        ' diemso
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(956, 427)
        Controls.Add(data_ketqua)
        Controls.Add(txttimkiemds)
        Controls.Add(btntimkiemds)
        Controls.Add(Label1)
        Name = "diemso"
        Text = "diemso"
        CType(data_ketqua, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btntimkiemds As Button
    Friend WithEvents txttimkiemds As TextBox
    Friend WithEvents data_ketqua As DataGridView
End Class
