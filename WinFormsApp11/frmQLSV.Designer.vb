<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmQLSV
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtTiemKiem = New TextBox()
        btnTimKiem = New Button()
        btnThem = New Button()
        btnSua = New Button()
        btnXoa = New Button()
        Label1 = New Label()
        DataGridView1 = New DataGridView()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtTiemKiem
        ' 
        txtTiemKiem.Location = New Point(270, 84)
        txtTiemKiem.Name = "txtTiemKiem"
        txtTiemKiem.Size = New Size(656, 39)
        txtTiemKiem.TabIndex = 3
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.Location = New Point(114, 209)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(159, 48)
        btnTimKiem.TabIndex = 4
        btnTimKiem.Text = "Tìm Kiếm"
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' btnThem
        ' 
        btnThem.Location = New Point(364, 209)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(109, 48)
        btnThem.TabIndex = 4
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' btnSua
        ' 
        btnSua.Location = New Point(601, 209)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(109, 48)
        btnSua.TabIndex = 4
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' btnXoa
        ' 
        btnXoa.Location = New Point(826, 209)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(109, 48)
        btnXoa.TabIndex = 4
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(128, 84)
        Label1.Name = "Label1"
        Label1.Size = New Size(113, 32)
        Label1.TabIndex = 5
        Label1.Text = "Tìm kiếm"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(98, 318)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 82
        DataGridView1.Size = New Size(1104, 310)
        DataGridView1.TabIndex = 6
        ' 
        ' frmQLSV
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.pngtree_summer_enrollment_vouchers_picture_image_2619621
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1320, 966)
        Controls.Add(DataGridView1)
        Controls.Add(Label1)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(btnTimKiem)
        Controls.Add(txtTiemKiem)
        Name = "frmQLSV"
        Text = "QUANLYSINHVIEN"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents txtTiemKiem As TextBox
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridView1 As DataGridView

End Class
