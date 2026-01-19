<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        lblexit1 = New Label()
        Panel3_username = New Panel()
        txtusername = New TextBox()
        PictureBox3_username = New PictureBox()
        PictureBox2_adminpic = New PictureBox()
        Lbladminlogin = New Label()
        btnlogin = New Button()
        Panel2_pass = New Panel()
        TextBox1 = New TextBox()
        PictureBox1_pass = New PictureBox()
        Panel1_login = New Panel()
        Label3 = New Label()
        Label2 = New Label()
        Button2 = New Button()
        Button1 = New Button()
        Panel1 = New Panel()
        Label1 = New Label()
        CheckBox1_viewpass = New CheckBox()
        Panel2_login = New Panel()
        Panel3_username.SuspendLayout()
        CType(PictureBox3_username, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2_adminpic, ComponentModel.ISupportInitialize).BeginInit()
        Panel2_pass.SuspendLayout()
        CType(PictureBox1_pass, ComponentModel.ISupportInitialize).BeginInit()
        Panel1_login.SuspendLayout()
        Panel2_login.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblexit1
        ' 
        lblexit1.AutoSize = True
        lblexit1.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        lblexit1.Location = New Point(995, 28)
        lblexit1.Margin = New Padding(4, 0, 4, 0)
        lblexit1.Name = "lblexit1"
        lblexit1.Size = New Size(25, 30)
        lblexit1.TabIndex = 7
        lblexit1.Text = "x"
        ' 
        ' Panel3_username
        ' 
        Panel3_username.Controls.Add(txtusername)
        Panel3_username.Location = New Point(81, 332)
        Panel3_username.Margin = New Padding(4)
        Panel3_username.Name = "Panel3_username"
        Panel3_username.Size = New Size(404, 72)
        Panel3_username.TabIndex = 7
        ' 
        ' txtusername
        ' 
        txtusername.BackColor = SystemColors.Menu
        txtusername.BorderStyle = BorderStyle.FixedSingle
        txtusername.Font = New Font("Simple Bold Jut Out", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(178))
        txtusername.ForeColor = Color.Black
        txtusername.Location = New Point(39, 20)
        txtusername.Margin = New Padding(4)
        txtusername.Name = "txtusername"
        txtusername.Size = New Size(318, 40)
        txtusername.TabIndex = 1
        txtusername.TextAlign = HorizontalAlignment.Center
        ' 
        ' PictureBox3_username
        ' 
        PictureBox3_username.BackColor = Color.White
        PictureBox3_username.Image = CType(resources.GetObject("PictureBox3_username.Image"), Image)
        PictureBox3_username.Location = New Point(34, 348)
        PictureBox3_username.Margin = New Padding(4)
        PictureBox3_username.Name = "PictureBox3_username"
        PictureBox3_username.Size = New Size(39, 44)
        PictureBox3_username.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3_username.TabIndex = 0
        PictureBox3_username.TabStop = False
        ' 
        ' PictureBox2_adminpic
        ' 
        PictureBox2_adminpic.Image = CType(resources.GetObject("PictureBox2_adminpic.Image"), Image)
        PictureBox2_adminpic.Location = New Point(186, 66)
        PictureBox2_adminpic.Margin = New Padding(4)
        PictureBox2_adminpic.Name = "PictureBox2_adminpic"
        PictureBox2_adminpic.Size = New Size(195, 195)
        PictureBox2_adminpic.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2_adminpic.TabIndex = 8
        PictureBox2_adminpic.TabStop = False
        ' 
        ' Lbladminlogin
        ' 
        Lbladminlogin.AutoSize = True
        Lbladminlogin.FlatStyle = FlatStyle.Flat
        Lbladminlogin.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        Lbladminlogin.Location = New Point(196, 282)
        Lbladminlogin.Margin = New Padding(4, 0, 4, 0)
        Lbladminlogin.Name = "Lbladminlogin"
        Lbladminlogin.Size = New Size(174, 32)
        Lbladminlogin.TabIndex = 9
        Lbladminlogin.Text = "Admin Login"
        ' 
        ' btnlogin
        ' 
        btnlogin.Location = New Point(0, 0)
        btnlogin.Name = "btnlogin"
        btnlogin.Size = New Size(75, 23)
        btnlogin.TabIndex = 37
        ' 
        ' Panel2_pass
        ' 
        Panel2_pass.Controls.Add(TextBox1)
        Panel2_pass.Location = New Point(81, 412)
        Panel2_pass.Margin = New Padding(4)
        Panel2_pass.Name = "Panel2_pass"
        Panel2_pass.Size = New Size(404, 72)
        Panel2_pass.TabIndex = 13
        ' 
        ' TextBox1
        ' 
        TextBox1.BackColor = SystemColors.Menu
        TextBox1.BorderStyle = BorderStyle.FixedSingle
        TextBox1.Font = New Font("Simple Bold Jut Out", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(178))
        TextBox1.ForeColor = Color.Black
        TextBox1.Location = New Point(39, 16)
        TextBox1.Margin = New Padding(4)
        TextBox1.Name = "TextBox1"
        TextBox1.PasswordChar = "*"c
        TextBox1.Size = New Size(318, 40)
        TextBox1.TabIndex = 37
        TextBox1.TextAlign = HorizontalAlignment.Center
        ' 
        ' PictureBox1_pass
        ' 
        PictureBox1_pass.BackColor = Color.White
        PictureBox1_pass.Image = CType(resources.GetObject("PictureBox1_pass.Image"), Image)
        PictureBox1_pass.Location = New Point(34, 428)
        PictureBox1_pass.Margin = New Padding(4)
        PictureBox1_pass.Name = "PictureBox1_pass"
        PictureBox1_pass.Size = New Size(39, 44)
        PictureBox1_pass.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1_pass.TabIndex = 0
        PictureBox1_pass.TabStop = False
        ' 
        ' Panel1_login
        ' 
        Panel1_login.Controls.Add(Label3)
        Panel1_login.Controls.Add(Label2)
        Panel1_login.Controls.Add(Button2)
        Panel1_login.Controls.Add(Button1)
        Panel1_login.Controls.Add(PictureBox1_pass)
        Panel1_login.Controls.Add(PictureBox3_username)
        Panel1_login.Controls.Add(Panel1)
        Panel1_login.Controls.Add(Label1)
        Panel1_login.Controls.Add(CheckBox1_viewpass)
        Panel1_login.Controls.Add(Panel2_pass)
        Panel1_login.Controls.Add(btnlogin)
        Panel1_login.Controls.Add(Lbladminlogin)
        Panel1_login.Controls.Add(PictureBox2_adminpic)
        Panel1_login.Controls.Add(Panel3_username)
        Panel1_login.Location = New Point(298, 53)
        Panel1_login.Margin = New Padding(4)
        Panel1_login.Name = "Panel1_login"
        Panel1_login.Size = New Size(518, 1092)
        Panel1_login.TabIndex = 8
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.FlatStyle = FlatStyle.Flat
        Label3.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        Label3.Location = New Point(120, 696)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(67, 32)
        Label3.TabIndex = 40
        Label3.Text = "إغلاق"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.FlatStyle = FlatStyle.Flat
        Label2.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        Label2.Location = New Point(360, 696)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(65, 32)
        Label2.TabIndex = 39
        Label2.Text = "دخول"
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Transparent
        Button2.BackgroundImage = CType(resources.GetObject("Button2.BackgroundImage"), Image)
        Button2.BackgroundImageLayout = ImageLayout.Stretch
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        Button2.Location = New Point(312, 536)
        Button2.Margin = New Padding(4)
        Button2.Name = "Button2"
        Button2.Size = New Size(157, 144)
        Button2.TabIndex = 38
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Transparent
        Button1.BackgroundImage = CType(resources.GetObject("Button1.BackgroundImage"), Image)
        Button1.BackgroundImageLayout = ImageLayout.Stretch
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        Button1.Location = New Point(81, 536)
        Button1.Margin = New Padding(4)
        Button1.Name = "Button1"
        Button1.Size = New Size(157, 144)
        Button1.TabIndex = 36
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.PaleGreen
        Panel1.ForeColor = Color.Black
        Panel1.Location = New Point(0, 742)
        Panel1.Margin = New Padding(4)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(686, 5)
        Panel1.TabIndex = 34
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 10.2F, FontStyle.Bold)
        Label1.Location = New Point(104, 493)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(147, 24)
        Label1.TabIndex = 33
        Label1.Text = "Show password"
        ' 
        ' CheckBox1_viewpass
        ' 
        CheckBox1_viewpass.AutoSize = True
        CheckBox1_viewpass.Location = New Point(71, 496)
        CheckBox1_viewpass.Margin = New Padding(4)
        CheckBox1_viewpass.Name = "CheckBox1_viewpass"
        CheckBox1_viewpass.Size = New Size(22, 21)
        CheckBox1_viewpass.TabIndex = 32
        CheckBox1_viewpass.UseVisualStyleBackColor = True
        ' 
        ' Panel2_login
        ' 
        Panel2_login.BackColor = Color.DarkBlue
        Panel2_login.Controls.Add(lblexit1)
        Panel2_login.ForeColor = SystemColors.Control
        Panel2_login.Location = New Point(-1, -19)
        Panel2_login.Margin = New Padding(4)
        Panel2_login.Name = "Panel2_login"
        Panel2_login.Size = New Size(1059, 78)
        Panel2_login.TabIndex = 9
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(244), CByte(247))
        BackgroundImage = My.Resources.Resources.High_Tech_Computer_GIF_by_Matthew_Butler
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1055, 1110)
        Controls.Add(Panel2_login)
        Controls.Add(Panel1_login)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.None
        ImeMode = ImeMode.On
        Margin = New Padding(4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "login"
        Panel3_username.ResumeLayout(False)
        Panel3_username.PerformLayout()
        CType(PictureBox3_username, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2_adminpic, ComponentModel.ISupportInitialize).EndInit()
        Panel2_pass.ResumeLayout(False)
        Panel2_pass.PerformLayout()
        CType(PictureBox1_pass, ComponentModel.ISupportInitialize).EndInit()
        Panel1_login.ResumeLayout(False)
        Panel1_login.PerformLayout()
        Panel2_login.ResumeLayout(False)
        Panel2_login.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents lblexit1 As Label
    Friend WithEvents Panel3_username As Panel
    Friend WithEvents txtusername As TextBox
    Friend WithEvents PictureBox3_username As PictureBox
    Friend WithEvents PictureBox2_adminpic As PictureBox
    Friend WithEvents Lbladminlogin As Label
    Friend WithEvents btnlogin As Button
    Friend WithEvents Panel2_pass As Panel
    Friend WithEvents PictureBox1_pass As PictureBox
    Friend WithEvents Panel1_login As Panel
    Friend WithEvents Panel2_login As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents CheckBox1_viewpass As CheckBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
End Class
