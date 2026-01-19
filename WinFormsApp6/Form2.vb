Imports System.Data.SQLite
Imports System.Windows.Forms
Imports System.Drawing.Printing
Imports System.IO

Public Class Form2
    Dim dbName As String = "Employees.db"

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CreateDatabase()
        LoadEmployees()
    End Sub

    Private Sub CreateDatabase()
        If Not File.Exists(dbName) Then
            SQLiteConnection.CreateFile(dbName)
        End If

        Using conn As New SQLiteConnection("Data Source=" & dbName & ";Version=3;")
            conn.Open()
            ' التأكد من إنشاء الجدول مع كافة الأعمدة
            Dim cmd As New SQLiteCommand("
                CREATE TABLE IF NOT EXISTS Employees (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeName TEXT,
                    NationalID TEXT,
                    Residence TEXT, 
                    Phone TEXT,
                    Email TEXT,
                    Notes TEXT
                )", conn)
            cmd.ExecuteNonQuery()

            ' كود احتياطي: إضافة عمود Residence و Email في حال كان الملف قديماً ولا يحتويهما
            Try
                Dim cmdAddRes As New SQLiteCommand("ALTER TABLE Employees ADD COLUMN Residence TEXT", conn)
                cmdAddRes.ExecuteNonQuery()
            Catch : End Try
            Try
                Dim cmdAddEmail As New SQLiteCommand("ALTER TABLE Employees ADD COLUMN Email TEXT", conn)
                cmdAddEmail.ExecuteNonQuery()
            Catch : End Try
        End Using
    End Sub

    ' زر الحفظ - ترتيب المدخلات لضمان عدم الاختلاط
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Using conn As New SQLiteConnection("Data Source=" & dbName & ";Version=3;")
            conn.Open()
            ' تم التعديل: TextBox3 للمهنة (Residence) و TextBox5 لمكان الإقامة (Notes)
            Dim cmd As New SQLiteCommand("INSERT INTO Employees (EmployeeName, NationalID, Residence, Phone, Email, Notes) 
                                          VALUES (@name, @nid, @res, @phone, @email, @notes)", conn)
            cmd.Parameters.AddWithValue("@name", TextBox1.Text)
            cmd.Parameters.AddWithValue("@nid", TextBox2.Text)
            cmd.Parameters.AddWithValue("@res", TextBox3.Text) ' TextBox3 للمهنة
            cmd.Parameters.AddWithValue("@phone", TextBox4.Text)
            cmd.Parameters.AddWithValue("@email", TextBox6.Text)
            cmd.Parameters.AddWithValue("@notes", TextBox5.Text) ' TextBox5 لمكان الإقامة
            cmd.ExecuteNonQuery()
        End Using
        LoadEmployees()
        ClearTextBoxes()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim id As Integer = DataGridView1.CurrentRow.Cells("Id").Value
            Using conn As New SQLiteConnection("Data Source=" & dbName & ";Version=3;")
                conn.Open()
                Dim cmd As New SQLiteCommand("UPDATE Employees 
                                              SET EmployeeName=@name, NationalID=@nid, Residence=@res, Phone=@phone, Email=@email, Notes=@notes 
                                              WHERE Id=@id", conn)
                cmd.Parameters.AddWithValue("@name", TextBox1.Text)
                cmd.Parameters.AddWithValue("@nid", TextBox2.Text)
                cmd.Parameters.AddWithValue("@res", TextBox3.Text)
                cmd.Parameters.AddWithValue("@phone", TextBox4.Text)
                cmd.Parameters.AddWithValue("@email", TextBox6.Text)
                cmd.Parameters.AddWithValue("@notes", TextBox5.Text)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
            LoadEmployees()
            ClearTextBoxes()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim id As Integer = DataGridView1.CurrentRow.Cells("Id").Value
            Using conn As New SQLiteConnection("Data Source=" & dbName & ";Version=3;")
                conn.Open()
                Dim cmd As New SQLiteCommand("DELETE FROM Employees WHERE Id=@id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
            LoadEmployees()
            ClearTextBoxes()
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If PrintDialog1.ShowDialog() = DialogResult.OK Then
            PrintDocument1.Print()
        End If
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim y As Integer = 100
        Dim x As Integer = 30
        Dim lineHeight As Integer = 30
        Dim font As New Font("Arial", 10)
        Dim titleFont As New Font("Arial", 12, FontStyle.Bold)

        e.Graphics.DrawString("قائمة الموظفين", New Font("Arial", 14, FontStyle.Bold), Brushes.Black, x, 50)
        y += lineHeight * 1.5

        e.Graphics.DrawString("ID", titleFont, Brushes.Black, x, y)
        e.Graphics.DrawString("الاسم", titleFont, Brushes.Black, x + 50, y)
        e.Graphics.DrawString("المهنة", titleFont, Brushes.Black, x + 170, y)
        e.Graphics.DrawString("الهاتف", titleFont, Brushes.Black, x + 290, y)
        e.Graphics.DrawString("مكان الإقامة", titleFont, Brushes.Black, x + 400, y)
        e.Graphics.DrawString("الرقم الوطني", titleFont, Brushes.Black, x + 550, y)
        y += lineHeight

        e.Graphics.DrawLine(Pens.Black, x, y, x + 800, y)
        y += 5

        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                e.Graphics.DrawString(row.Cells("Id").Value.ToString(), font, Brushes.Black, x, y)
                e.Graphics.DrawString(row.Cells("EmployeeName").Value.ToString(), font, Brushes.Black, x + 50, y)
                e.Graphics.DrawString(row.Cells("Residence").Value.ToString(), font, Brushes.Black, x + 170, y)
                e.Graphics.DrawString(row.Cells("Phone").Value.ToString(), font, Brushes.Black, x + 290, y)
                e.Graphics.DrawString(row.Cells("Notes").Value.ToString(), font, Brushes.Black, x + 400, y)
                e.Graphics.DrawString(row.Cells("NationalID").Value.ToString(), font, Brushes.Black, x + 550, y)
                y += lineHeight
            End If
        Next
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim saveDialog As New SaveFileDialog()
        saveDialog.Filter = "ملف Excel بسيط (*.csv)|*.csv"
        saveDialog.Title = "تصدير التقرير"

        If saveDialog.ShowDialog() = DialogResult.OK Then
            Try
                Using writer As New StreamWriter(saveDialog.FileName, False, System.Text.Encoding.UTF8)
                    writer.WriteLine("ID,اسم الموظف,المهنة الحالية,رقم الهاتف,مكان الإقامة,الرقم الوطني,البريد الإلكتروني")
                    For Each row As DataGridViewRow In DataGridView1.Rows
                        If Not row.IsNewRow Then
                            Dim line As String = String.Join(",", {
                                row.Cells("Id").Value.ToString(),
                                row.Cells("EmployeeName").Value.ToString(),
                                row.Cells("Residence").Value.ToString(),
                                row.Cells("Phone").Value.ToString(),
                                row.Cells("Notes").Value.ToString(),
                                row.Cells("NationalID").Value.ToString(),
                                row.Cells("Email").Value.ToString()
                            })
                            writer.WriteLine(line)
                        End If
                    Next
                End Using
                MessageBox.Show("تم تصدير التقرير بنجاح!", "تقرير", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("حدث خطأ أثناء التصدير: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Hide()
        Form1.Show()
    End Sub

    ' تعديل العرض لضمان ظهور كل قيمة تحت عنوانها الصحيح
    Private Sub LoadEmployees()
        Using conn As New SQLiteConnection("Data Source=" & dbName & ";Version=3;")
            conn.Open()
            Dim da As New SQLiteDataAdapter("SELECT Id, EmployeeName, NationalID, Residence, Phone, Email, Notes FROM Employees", conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            DataGridView1.DataSource = dt

            DataGridView1.Columns("Id").HeaderText = "ID"
            DataGridView1.Columns("Id").DisplayIndex = 0

            DataGridView1.Columns("EmployeeName").HeaderText = "اسم الموظف"
            DataGridView1.Columns("EmployeeName").DisplayIndex = 1

            ' Residence مخزن فيها (المهنة)
            DataGridView1.Columns("Residence").HeaderText = "مكان الإقامة"
            DataGridView1.Columns("Residence").DisplayIndex = 2

            DataGridView1.Columns("Phone").HeaderText = "رقم الهاتف"
            DataGridView1.Columns("Phone").DisplayIndex = 3

            ' Notes مخزن فيها (مكان الإقامة)
            DataGridView1.Columns("Notes").HeaderText = "المهنة الحالية"
            DataGridView1.Columns("Notes").DisplayIndex = 4

            DataGridView1.Columns("NationalID").HeaderText = "الرقم الوطني"
            DataGridView1.Columns("NationalID").DisplayIndex = 5

            DataGridView1.Columns("Email").HeaderText = "البريد الإلكتروني"
            DataGridView1.Columns("Email").DisplayIndex = 6
        End Using
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            TextBox1.Text = row.Cells("EmployeeName").Value.ToString()
            TextBox2.Text = row.Cells("NationalID").Value.ToString()
            TextBox3.Text = row.Cells("Residence").Value.ToString() ' ترجع للمهنة
            TextBox4.Text = row.Cells("Phone").Value.ToString()
            TextBox6.Text = row.Cells("Email").Value.ToString()
            TextBox5.Text = row.Cells("Notes").Value.ToString() ' ترجع لمكان الإقامة
        End If
    End Sub

    Private Sub ClearTextBoxes()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox6.Clear()
        TextBox5.Clear()
    End Sub

End Class