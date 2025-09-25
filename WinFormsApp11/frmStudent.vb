Public Class frmStudent
    ' Mã sinh viên
    Public Property MaSV As String
        Get
            Return txtMaSV.Text.Trim()
        End Get
        Set(value As String)
            txtMaSV.Text = value
        End Set
    End Property

    ' Họ tên
    Public Property HoTen As String
        Get
            Return txtHoTen.Text.Trim()
        End Get
        Set(value As String)
            txtHoTen.Text = value
        End Set
    End Property

    ' Ngày sinh
    Public Property NgaySinh As Date
        Get
            Return Date.Parse(dtpNgaySinh.Text)
        End Get
        Set(value As Date)
            dtpNgaySinh.Text = value.ToString("dd/MM/yyyy")
        End Set
    End Property

    ' Lớp
    Public Property Lop As String
        Get
            Return txtLop.Text.Trim()
        End Get
        Set(value As String)
            txtLop.Text = value
        End Set
    End Property

    ' Giới tính
    Public Property GioiTinh As String
        Get
            Return cboGioiTinh.Text.Trim()
        End Get
        Set(value As String)
            cboGioiTinh.Text = value
        End Set
    End Property

    ' Khi form load
    Private Sub frmStudent_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Thêm dữ liệu mẫu cho combobox giới tính
        cboGioiTinh.Items.Clear()
        cboGioiTinh.Items.Add("Nam")
        cboGioiTinh.Items.Add("Nữ")
        cboGioiTinh.Items.Add("Khác")
    End Sub

    ' Nút OK -> Lưu thông tin
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        ' Kiểm tra dữ liệu nhập vào
        If txtMaSV.Text = "" Or txtHoTen.Text = "" Or cboGioiTinh.Text = "" Or txtLop.Text = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Tạo chuỗi thông tin sinh viên
        Dim thongTin As String = "Mã SV: " & txtMaSV.Text & vbCrLf &
                                 "Họ tên: " & txtHoTen.Text & vbCrLf &
                                 "Ngày sinh: " & dtpNgaySinh.Value.ToShortDateString() & vbCrLf &
                                 "Giới tính: " & cboGioiTinh.Text & vbCrLf &
                                 "Lớp: " & txtLop.Text

        ' Hiển thị thông tin (ở đây demo, bạn có thể lưu vào CSDL)
        MessageBox.Show("Thông tin sinh viên:" & vbCrLf & thongTin, "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Đóng form sau khi nhấn OK
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    ' Nút Cancel -> Thoát
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
