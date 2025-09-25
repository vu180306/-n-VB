Imports Microsoft.Data.SqlClient


Public Class DatabaseAccess
    ' Biến kết nối
    Private ConnectionString As String = "Data Source=LAPTOP-FIB07D4L\SQLEXPRESS.;Initial Catalog=QuanLySinhVien;Integrated Security=True"
    Private SqlCon As New SqlConnection(ConnectionString)

    ' Hàm mở kết nối
    Private Function OpenConnection() As Boolean
        Try
            If SqlCon.State = ConnectionState.Closed Then
                SqlCon.Open()
            End If
            Return True
        Catch ex As Exception
            MsgBox("Không thể kết nối CSDL: " & ex.Message, MsgBoxStyle.Critical, "Lỗi")
            Return False
        End Try
    End Function

    ' Hàm đóng kết nối
    Private Sub CloseConnection()
        If SqlCon.State = ConnectionState.Open Then
            SqlCon.Close()
        End If
    End Sub

    ' Lấy dữ liệu thành DataTable
    Public Function GetDataTable(ByVal TableName As String, ByVal Condition As String) As DataTable
        Dim dtable As New DataTable(TableName)
        Dim SqlDa As New SqlDataAdapter("SELECT * FROM " & TableName & " WHERE " & Condition, SqlCon)

        If OpenConnection() Then
            Try
                SqlDa.Fill(dtable)
            Catch ex As SqlException
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Get DataTable")
            Finally
                ' Đóng kết nối
                CloseConnection()
                SqlDa.Dispose()
            End Try
        End If
        Return dtable
    End Function

    ' Cập nhật dữ liệu (INSERT/UPDATE/DELETE)
    Public Function UpdateDataTable(ByVal vSqlString As String, ByVal vTable As DataTable,
                                    Optional ByVal ShowErrorMessage As Boolean = False) As Boolean
        Dim result As Boolean = False
        Try
            If OpenConnection() Then
                Dim SqlDa As New SqlDataAdapter(vSqlString, SqlCon)
                Dim cmdBuilder As New SqlCommandBuilder(SqlDa)
                SqlDa.Update(vTable)
                result = True
            End If
        Catch ex As Exception
            If ShowErrorMessage Then
                MsgBox("Lỗi UpdateDataTable: " & ex.Message, MsgBoxStyle.Critical)
            End If
        Finally
            CloseConnection()
        End Try
        Return result
    End Function
End Class
