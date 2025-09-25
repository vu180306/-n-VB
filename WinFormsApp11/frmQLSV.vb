Imports Microsoft.Data.SqlClient
Imports System.Data
Public Class frmQLSV
    Dim conn As New SqlConnection("Data Source=LAPTOP-FIB07D4L\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True;Trust Server Certificate=True")


    Dim da As SqlDataAdapter
    Dim dt As DataTable

    Private Sub frmQLSV_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            conn.Open()
            da = New SqlDataAdapter("SELECT * FROM SinhVien", conn)
            dt = New DataTable()
            da.Fill(dt)
            ' Ví dụ hiển thị dữ liệu ra DataGridView nếu có
            ' DataGridView1.DataSource = dt
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối: " & ex.Message)
        End Try
    End Sub


    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        Dim keyword As String = txtTiemKiem.Text.Trim()

        If keyword = "" Then
            ' Nếu không nhập gì thì hiển thị lại toàn bộ
            DataGridView1.DataSource = dt
        Else
            ' Tìm theo MaSV hoặc HoTen
            Dim rows() As DataRow = dt.Select("MaSV LIKE '%" & keyword & "%' OR HoTen LIKE '%" & keyword & "%'")

            If rows.Length > 0 Then
                DataGridView1.DataSource = rows.CopyToDataTable()
            Else
                MessageBox.Show("Không tìm thấy sinh viên nào!")
                DataGridView1.DataSource = Nothing
            End If
        End If
    End Sub



    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        ' Tạo form nhập sinh viên
        Dim f As New frmStudent()

        ' Mở form nhập (dạng Dialog để nhập xong quay về Form 1)
        If f.ShowDialog() = DialogResult.OK Then
            ' Lấy dữ liệu từ frmStudent
            Dim maSV As String = f.txtMaSV.Text
            Dim hoTen As String = f.txtHoTen.Text
            Dim ngaySinh As String = f.dtpNgaySinh.Text
            Dim gioiTinh As String = f.cboGioiTinh.Text
            Dim lop As String = f.txtLop.Text

            ' Thêm vào DataGridView1
            Dim row As DataRow = dt.NewRow()
            row("MaSV") = maSV
            row("HoTen") = hoTen
            Dim dob As DateTime
            If DateTime.TryParseExact(ngaySinh, "d/M/yyyy", Nothing, Globalization.DateTimeStyles.None, dob) Then
                row("NgaySinh") = dob
            Else
                MessageBox.Show("Ngày sinh không hợp lệ!")
                Return
            End If

            row("GioiTinh") = gioiTinh
            row("Lop") = lop
            dt.Rows.Add(row)

        End If
    End Sub
    ' Nút Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim row As DataGridViewRow = DataGridView1.CurrentRow

            ' Tạo form sửa
            Dim f As New frmStudent()

            ' Truyền dữ liệu từ DataGridView sang form
            f.MaSV = row.Cells("MaSV").Value.ToString()
            f.HoTen = row.Cells("HoTen").Value.ToString()
            f.NgaySinh = Date.Parse(row.Cells("NgaySinh").Value.ToString())
            f.Lop = row.Cells("Lop").Value.ToString()
            f.GioiTinh = row.Cells("GioiTinh").Value.ToString()

            ' Hiển thị form sửa
            If f.ShowDialog() = DialogResult.OK Then
                ' Cập nhật ngược lại DataGridView sau khi người dùng bấm OK
                row.Cells("MaSV").Value = f.MaSV
                row.Cells("HoTen").Value = f.HoTen
                row.Cells("NgaySinh").Value = f.NgaySinh.ToString("dd/MM/yyyy")
                row.Cells("Lop").Value = f.Lop
                row.Cells("GioiTinh").Value = f.GioiTinh

                MessageBox.Show("Đã cập nhật thông tin sinh viên!", "Thông báo")
            End If
        Else
            MessageBox.Show("Vui lòng chọn 1 dòng để sửa!", "Thông báo")
        End If
    End Sub


    ' Nút Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If DataGridView1.CurrentRow IsNot Nothing Then
            If MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                DataGridView1.Rows.Remove(DataGridView1.CurrentRow)
                MessageBox.Show("Đã xóa sinh viên!", "Thông báo")
            End If
        Else
            MessageBox.Show("Vui lòng chọn 1 dòng để xóa!", "Thông báo")
        End If
    End Sub

    ' Khi con trỏ focus vào GroupBox1
    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs)
        MessageBox.Show("Bạn đã vào khung thông tin lớp học.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class

