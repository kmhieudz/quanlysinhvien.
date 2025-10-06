<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStudents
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
        GroupBox1 = New GroupBox()
        cboGioiTinh = New ComboBox()
        Txthoten = New TextBox()
        Txtlophoc = New TextBox()
        Txtngaysinh = New TextBox()
        Txtmasv = New TextBox()
        Bttsearch = New Button()
        Bttdelete = New Button()
        Bttedit = New Button()
        Bttadd = New Button()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        dgvSinhVien = New DataGridView()
        GroupBox1.SuspendLayout()
        CType(dgvSinhVien, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(cboGioiTinh)
        GroupBox1.Controls.Add(Txthoten)
        GroupBox1.Controls.Add(Txtlophoc)
        GroupBox1.Controls.Add(Txtngaysinh)
        GroupBox1.Controls.Add(Txtmasv)
        GroupBox1.Controls.Add(Bttsearch)
        GroupBox1.Controls.Add(Bttdelete)
        GroupBox1.Controls.Add(Bttedit)
        GroupBox1.Controls.Add(Bttadd)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(26, 22)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(466, 208)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Thông tin Sinh viên"
        ' 
        ' cboGioiTinh
        ' 
        cboGioiTinh.FormattingEnabled = True
        cboGioiTinh.Items.AddRange(New Object() {"Nam", "Nữ"})
        cboGioiTinh.Location = New Point(316, 75)
        cboGioiTinh.Name = "cboGioiTinh"
        cboGioiTinh.Size = New Size(120, 28)
        cboGioiTinh.TabIndex = 14
        ' 
        ' Txthoten
        ' 
        Txthoten.Location = New Point(316, 38)
        Txthoten.Name = "Txthoten"
        Txthoten.Size = New Size(120, 27)
        Txthoten.TabIndex = 12
        ' 
        ' Txtlophoc
        ' 
        Txtlophoc.Location = New Point(109, 109)
        Txtlophoc.Name = "Txtlophoc"
        Txtlophoc.Size = New Size(120, 27)
        Txtlophoc.TabIndex = 11
        ' 
        ' Txtngaysinh
        ' 
        Txtngaysinh.Location = New Point(109, 71)
        Txtngaysinh.Name = "Txtngaysinh"
        Txtngaysinh.Size = New Size(120, 27)
        Txtngaysinh.TabIndex = 10
        ' 
        ' Txtmasv
        ' 
        Txtmasv.Location = New Point(109, 34)
        Txtmasv.Name = "Txtmasv"
        Txtmasv.Size = New Size(120, 27)
        Txtmasv.TabIndex = 9
        ' 
        ' Bttsearch
        ' 
        Bttsearch.BackColor = Color.MediumTurquoise
        Bttsearch.Location = New Point(348, 149)
        Bttsearch.Name = "Bttsearch"
        Bttsearch.Size = New Size(71, 32)
        Bttsearch.TabIndex = 8
        Bttsearch.Text = "Search"
        Bttsearch.UseVisualStyleBackColor = False
        ' 
        ' Bttdelete
        ' 
        Bttdelete.BackColor = Color.Tomato
        Bttdelete.Location = New Point(245, 149)
        Bttdelete.Name = "Bttdelete"
        Bttdelete.Size = New Size(71, 32)
        Bttdelete.TabIndex = 7
        Bttdelete.Text = "Detele"
        Bttdelete.UseVisualStyleBackColor = False
        ' 
        ' Bttedit
        ' 
        Bttedit.BackColor = Color.DarkOrange
        Bttedit.Location = New Point(128, 149)
        Bttedit.Name = "Bttedit"
        Bttedit.Size = New Size(71, 32)
        Bttedit.TabIndex = 6
        Bttedit.Text = "Edit"
        Bttedit.UseVisualStyleBackColor = False
        ' 
        ' Bttadd
        ' 
        Bttadd.BackColor = Color.LimeGreen
        Bttadd.Location = New Point(15, 149)
        Bttadd.Name = "Bttadd"
        Bttadd.Size = New Size(71, 32)
        Bttadd.TabIndex = 5
        Bttadd.Text = "Add"
        Bttadd.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(245, 78)
        Label5.Name = "Label5"
        Label5.Size = New Size(65, 20)
        Label5.TabIndex = 4
        Label5.Text = "Giới tính"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(245, 41)
        Label4.Name = "Label4"
        Label4.Size = New Size(54, 20)
        Label4.TabIndex = 3
        Label4.Text = "Họ tên"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(16, 112)
        Label3.Name = "Label3"
        Label3.Size = New Size(62, 20)
        Label3.TabIndex = 2
        Label3.Text = "Lớp học"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(16, 78)
        Label2.Name = "Label2"
        Label2.Size = New Size(74, 20)
        Label2.TabIndex = 1
        Label2.Text = "Ngày sinh"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(16, 41)
        Label1.Name = "Label1"
        Label1.Size = New Size(91, 20)
        Label1.TabIndex = 0
        Label1.Text = "Mã sinh viên"
        ' 
        ' dgvSinhVien
        ' 
        dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSinhVien.Location = New Point(26, 252)
        dgvSinhVien.Name = "dgvSinhVien"
        dgvSinhVien.RowHeadersWidth = 51
        dgvSinhVien.Size = New Size(466, 95)
        dgvSinhVien.TabIndex = 1
        ' 
        ' frmStudents
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(547, 404)
        Controls.Add(dgvSinhVien)
        Controls.Add(GroupBox1)
        Name = "frmStudents"
        Text = "frmStudents"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(dgvSinhVien, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Bttsearch As Button
    Friend WithEvents Bttdelete As Button
    Friend WithEvents Bttedit As Button
    Friend WithEvents Bttadd As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvSinhVien As DataGridView
    Friend WithEvents Txtmasv As TextBox
    Friend WithEvents Txthoten As TextBox
    Friend WithEvents Txtlophoc As TextBox
    Friend WithEvents Txtngaysinh As TextBox
    Friend WithEvents cboGioiTinh As ComboBox
End Class
