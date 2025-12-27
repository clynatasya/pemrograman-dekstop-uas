<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLogin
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
        lblTitle = New Label()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        btnLogin = New Button()
        lblInfo = New Label()
        GroupBox1 = New GroupBox()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(270, 26)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(224, 20)
        lblTitle.TabIndex = 0
        lblTitle.Text = "SISTEM KELOLA DATA LAUNDRY"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(24, 23)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(86, 20)
        lblUsername.TabIndex = 1
        lblUsername.Text = "Username : "
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(24, 57)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(236, 27)
        txtUsername.TabIndex = 2
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(24, 105)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(81, 20)
        lblPassword.TabIndex = 3
        lblPassword.Text = "Password : "
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(24, 152)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(236, 27)
        txtPassword.TabIndex = 4
        ' 
        ' btnLogin
        ' 
        btnLogin.Location = New Point(91, 232)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(94, 29)
        btnLogin.TabIndex = 5
        btnLogin.Text = "LOGIN"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' lblInfo
        ' 
        lblInfo.AutoSize = True
        lblInfo.Location = New Point(6, 182)
        lblInfo.Name = "lblInfo"
        lblInfo.Size = New Size(246, 20)
        lblInfo.TabIndex = 6
        lblInfo.Text = "Username: admin | Password: admin"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = SystemColors.ActiveCaption
        GroupBox1.Controls.Add(lblUsername)
        GroupBox1.Controls.Add(lblInfo)
        GroupBox1.Controls.Add(txtUsername)
        GroupBox1.Controls.Add(btnLogin)
        GroupBox1.Controls.Add(lblPassword)
        GroupBox1.Controls.Add(txtPassword)
        GroupBox1.Location = New Point(252, 97)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(282, 288)
        GroupBox1.TabIndex = 7
        GroupBox1.TabStop = False
        ' 
        ' FormLogin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(830, 470)
        Controls.Add(GroupBox1)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "FormLogin"
        StartPosition = FormStartPosition.CenterParent
        Text = "Login - Aplikasi Laundry"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblInfo As Label
    Friend WithEvents GroupBox1 As GroupBox

End Class
