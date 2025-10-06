Imports System.Data
Imports System.Data.OleDb

Public Class frmStudents
    ' 🔹 Cập nhật đường dẫn file Access của bạn ở đây:
    Private connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Application.StartupPath & "\students.accdb;Persist Security Info=False;"
    Private conn As New OleDbConnection(connectionString)

    Private Sub frmStudents_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Khởi tạo combobox giới tính
        If cboGioiTinh.Items.Count = 0 Then
            cboGioiTinh.Items.AddRange(New String() {"Nam", "Nữ"})
        End If

        LoadData()
    End Sub

    ' 🔹 Load danh sách sinh viên
    Private Sub LoadData(Optional ByVal keyword As String = "")
        Try
            Dim sql As String = "SELECT StudentID AS [Mã sinh viên], FullName AS [Họ tên], DOB AS [Ngày sinh], Gender AS [Giới tính], ClassID AS [Lớp học] FROM Students"
            If Not String.IsNullOrWhiteSpace(keyword) Then
                sql &= " WHERE StudentID LIKE ? OR FullName LIKE ? OR ClassID LIKE ?"
            End If

            Using da As New OleDbDataAdapter(sql, conn)
                If Not String.IsNullOrWhiteSpace(keyword) Then
                    da.SelectCommand.Parameters.AddWithValue("@p1", "%" & keyword & "%")
                    da.SelectCommand.Parameters.AddWithValue("@p2", "%" & keyword & "%")
                    da.SelectCommand.Parameters.AddWithValue("@p3", "%" & keyword & "%")
                End If

                Dim dt As New DataTable()
                da.Fill(dt)
                dgvSinhVien.DataSource = dt

            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' 🔹 Thêm sinh viên
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles Bttadd.Click
        If String.IsNullOrWhiteSpace(Txtmasv.Text) OrElse String.IsNullOrWhiteSpace(Txthoten.Text) Then
            MessageBox.Show("Mã sinh viên và Họ tên không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim sql As String = "INSERT INTO Students (StudentID, FullName, DOB, Gender, ClassID) VALUES (?, ?, ?, ?, ?)"
        Using cmd As New OleDbCommand(sql, conn)
            cmd.Parameters.AddWithValue("@p1", Txtmasv.Text.Trim())
            cmd.Parameters.AddWithValue("@p2", Txthoten.Text.Trim())
            cmd.Parameters.AddWithValue("@p3", Txtngaysinh.Text.Trim())
            cmd.Parameters.AddWithValue("@p4", If(cboGioiTinh.SelectedItem IsNot Nothing, cboGioiTinh.SelectedItem.ToString(), ""))
            cmd.Parameters.AddWithValue("@p5", Txtlophoc.Text.Trim())

            Try
                conn.Open()
                cmd.ExecuteNonQuery()
                MessageBox.Show("✅ Thêm sinh viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                ClearForm()
            Catch ex As Exception
                MessageBox.Show("❌ Lỗi khi thêm: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End Using
    End Sub

    ' 🔹 Sửa sinh viên
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles Bttedit.Click
        If String.IsNullOrWhiteSpace(Txtmasv.Text) Then
            MessageBox.Show("Chọn sinh viên để sửa (Mã SV không được để trống).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim sql As String = "UPDATE Students SET FullName = ?, DOB = ?, Gender = ?, ClassID = ? WHERE StudentID = ?"
        Using cmd As New OleDbCommand(sql, conn)
            cmd.Parameters.AddWithValue("@p1", Txthoten.Text.Trim())
            cmd.Parameters.AddWithValue("@p2", Txtngaysinh.Text.Trim())
            cmd.Parameters.AddWithValue("@p3", If(cboGioiTinh.SelectedItem IsNot Nothing, cboGioiTinh.SelectedItem.ToString(), ""))
            cmd.Parameters.AddWithValue("@p4", Txtlophoc.Text.Trim())
            cmd.Parameters.AddWithValue("@p5", Txtmasv.Text.Trim())

            Try
                conn.Open()
                Dim rows As Integer = cmd.ExecuteNonQuery()
                If rows > 0 Then
                    MessageBox.Show("✅ Cập nhật thành công.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadData()
                    ClearForm()
                Else
                    MessageBox.Show("Không tìm thấy sinh viên để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("❌ Lỗi khi cập nhật: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End Using
    End Sub

    ' 🔹 Xóa sinh viên
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles Bttdelete.Click
        If String.IsNullOrWhiteSpace(Txtmasv.Text) Then
            MessageBox.Show("Chọn sinh viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Dim sql As String = "DELETE FROM Students WHERE StudentID = ?"
        Using cmd As New OleDbCommand(sql, conn)
            cmd.Parameters.AddWithValue("@p1", Txtmasv.Text.Trim())
            Try
                conn.Open()
                Dim rows As Integer = cmd.ExecuteNonQuery()
                If rows > 0 Then
                    MessageBox.Show("🗑️ Xóa thành công.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadData()
                    ClearForm()
                Else
                    MessageBox.Show("Không tìm thấy sinh viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("❌ Lỗi khi xóa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End Using
    End Sub

    ' 🔹 Tìm kiếm
    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles Bttsearch.Click
        Dim keyword As String = txtTimKiem.Text.Trim()
        LoadData(keyword)
    End Sub

    ' 🔹 Khi chọn hàng trong DataGridView → đổ dữ liệu lên form
    Private Sub dgvSinhVien_SelectionChanged(sender As Object, e As EventArgs) Handles dgvSinhVien.SelectionChanged
        If dgvSinhVien.CurrentRow Is Nothing Then Return

        Try
            Dim row As DataGridViewRow = dgvSinhVien.CurrentRow
            Txtmasv.Text = Convert.ToString(row.Cells("Mã sinh viên").Value)
            Txthoten.Text = Convert.ToString(row.Cells("Họ tên").Value)
            Txtlophoc.Text = Convert.ToString(row.Cells("Lớp học").Value)
            Txtngaysinh.Text = Convert.ToString(row.Cells("Ngày sinh").Value) ' 🟡 Đổ giá trị ngày sinh vào TextBox

            Dim gt As String = Convert.ToString(row.Cells("Giới tính").Value)
            If cboGioiTinh.Items.Contains(gt) Then
                cboGioiTinh.SelectedItem = gt
            Else
                cboGioiTinh.SelectedIndex = -1
            End If
        Catch
            ' bỏ qua lỗi nhỏ
        End Try
    End Sub

    ' 🔹 Xóa trắng form nhập
    Private Sub ClearForm()
        Txtmasv.Clear()
        Txthoten.Clear()
        Txtlophoc.Clear()
        Txtngaysinh.Clear()
        txtTimKiem.Clear()
        cboGioiTinh.SelectedIndex = -1
    End Sub
End Class
