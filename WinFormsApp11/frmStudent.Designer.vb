<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStudent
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStudent))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        txtMaSV = New TextBox()
        txtHoTen = New TextBox()
        txtLop = New TextBox()
        cboGioiTinh = New ComboBox()
        btnOK = New Button()
        btnCancel = New Button()
        dtpNgaySinh = New DateTimePicker()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(274, 63)
        Label1.Name = "Label1"
        Label1.Size = New Size(83, 32)
        Label1.TabIndex = 0
        Label1.Text = "Mã SV"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(274, 125)
        Label2.Name = "Label2"
        Label2.Size = New Size(118, 32)
        Label2.TabIndex = 0
        Label2.Text = "Họ và tên"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(274, 199)
        Label3.Name = "Label3"
        Label3.Size = New Size(117, 32)
        Label3.TabIndex = 0
        Label3.Text = "ngày sinh"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(274, 278)
        Label4.Name = "Label4"
        Label4.Size = New Size(103, 32)
        Label4.TabIndex = 0
        Label4.Text = "giới tính"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(274, 353)
        Label5.Name = "Label5"
        Label5.Size = New Size(48, 32)
        Label5.TabIndex = 1
        Label5.Text = "lớp"
        ' 
        ' txtMaSV
        ' 
        txtMaSV.Location = New Point(505, 63)
        txtMaSV.Name = "txtMaSV"
        txtMaSV.Size = New Size(355, 39)
        txtMaSV.TabIndex = 2
        ' 
        ' txtHoTen
        ' 
        txtHoTen.Location = New Point(505, 125)
        txtHoTen.Name = "txtHoTen"
        txtHoTen.Size = New Size(355, 39)
        txtHoTen.TabIndex = 2
        ' 
        ' txtLop
        ' 
        txtLop.Location = New Point(505, 346)
        txtLop.Name = "txtLop"
        txtLop.Size = New Size(355, 39)
        txtLop.TabIndex = 2
        ' 
        ' cboGioiTinh
        ' 
        cboGioiTinh.FormattingEnabled = True
        cboGioiTinh.Location = New Point(505, 270)
        cboGioiTinh.Name = "cboGioiTinh"
        cboGioiTinh.Size = New Size(355, 40)
        cboGioiTinh.TabIndex = 3
        ' 
        ' btnOK
        ' 
        btnOK.Location = New Point(358, 467)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(115, 49)
        btnOK.TabIndex = 4
        btnOK.Text = "OK"
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(745, 467)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(115, 49)
        btnCancel.TabIndex = 4
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' dtpNgaySinh
        ' 
        dtpNgaySinh.Location = New Point(505, 194)
        dtpNgaySinh.Name = "dtpNgaySinh"
        dtpNgaySinh.Size = New Size(400, 39)
        dtpNgaySinh.TabIndex = 5
        ' 
        ' frmStudent
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1312, 670)
        Controls.Add(dtpNgaySinh)
        Controls.Add(btnCancel)
        Controls.Add(btnOK)
        Controls.Add(cboGioiTinh)
        Controls.Add(txtLop)
        Controls.Add(txtHoTen)
        Controls.Add(txtMaSV)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmStudent"
        Text = "frmStudent"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtMaSV As TextBox
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents txtLop As TextBox
    Friend WithEvents cboGioiTinh As ComboBox
    Friend WithEvents btnOK As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents dtpNgaySinh As DateTimePicker
End Class
