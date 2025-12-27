<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMain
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
        lblTitle = New Label()
        lblNama = New Label()
        txtNama = New TextBox()
        lblHP = New Label()
        txtHP = New MaskedTextBox()
        lblAlamat = New Label()
        txtAlamat = New TextBox()
        lblLayanan = New Label()
        cboLayanan = New ComboBox()
        lblBerat = New Label()
        numBerat = New NumericUpDown()
        lblTotal = New Label()
        txtTotal = New TextBox()
        btnHitung = New Button()
        btnSimpan = New Button()
        btnUpdate = New Button()
        btnHapus = New Button()
        btnBersih = New Button()
        dgvData = New DataGridView()
        btnLogout = New Button()
        CType(numBerat, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvData, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(335, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(391, 33)
        lblTitle.TabIndex = 0
        lblTitle.Text = "SISTEM KELOLA DATA LAUNDRY"
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(27, 74)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(133, 20)
        lblNama.TabIndex = 1
        lblNama.Text = "Nama Pelanggan : "
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(40, 105)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(155, 27)
        txtNama.TabIndex = 2
        ' 
        ' lblHP
        ' 
        lblHP.AutoSize = True
        lblHP.Location = New Point(30, 135)
        lblHP.Name = "lblHP"
        lblHP.Size = New Size(59, 20)
        lblHP.TabIndex = 3
        lblHP.Text = "No HP :"
        ' 
        ' txtHP
        ' 
        txtHP.Location = New Point(40, 169)
        txtHP.Mask = "0000-0000-0000"
        txtHP.Name = "txtHP"
        txtHP.Size = New Size(155, 27)
        txtHP.TabIndex = 4
        ' 
        ' lblAlamat
        ' 
        lblAlamat.AutoSize = True
        lblAlamat.Location = New Point(33, 199)
        lblAlamat.Name = "lblAlamat"
        lblAlamat.Size = New Size(68, 20)
        lblAlamat.TabIndex = 5
        lblAlamat.Text = "Alamat : "
        ' 
        ' txtAlamat
        ' 
        txtAlamat.Location = New Point(40, 239)
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(166, 27)
        txtAlamat.TabIndex = 6
        ' 
        ' lblLayanan
        ' 
        lblLayanan.AutoSize = True
        lblLayanan.Location = New Point(38, 269)
        lblLayanan.Name = "lblLayanan"
        lblLayanan.Size = New Size(105, 20)
        lblLayanan.TabIndex = 7
        lblLayanan.Text = "Jenis Layanan :"
        ' 
        ' cboLayanan
        ' 
        cboLayanan.DropDownStyle = ComboBoxStyle.DropDownList
        cboLayanan.FormattingEnabled = True
        cboLayanan.Items.AddRange(New Object() {"Cuci Kering (Rp 5.000/kg)", "  ", "Cuci Setrika (Rp 7.000/kg)", "  ", "Setrika Saja (Rp 3.000/kg)", "  ", "Express (Rp 10.000/kg)"})
        cboLayanan.Location = New Point(37, 298)
        cboLayanan.Name = "cboLayanan"
        cboLayanan.Size = New Size(169, 28)
        cboLayanan.TabIndex = 8
        ' 
        ' lblBerat
        ' 
        lblBerat.AutoSize = True
        lblBerat.Location = New Point(38, 337)
        lblBerat.Name = "lblBerat"
        lblBerat.Size = New Size(83, 20)
        lblBerat.TabIndex = 9
        lblBerat.Text = "Berat (Kg) :"
        ' 
        ' numBerat
        ' 
        numBerat.DecimalPlaces = 1
        numBerat.Location = New Point(45, 366)
        numBerat.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numBerat.Name = "numBerat"
        numBerat.Size = New Size(150, 27)
        numBerat.TabIndex = 10
        numBerat.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Location = New Point(40, 400)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(93, 20)
        lblTotal.TabIndex = 11
        lblTotal.Text = "Total Biaya : "
        ' 
        ' txtTotal
        ' 
        txtTotal.BackColor = Color.LightGray
        txtTotal.Location = New Point(45, 423)
        txtTotal.Name = "txtTotal"
        txtTotal.ReadOnly = True
        txtTotal.Size = New Size(150, 27)
        txtTotal.TabIndex = 12
        ' 
        ' btnHitung
        ' 
        btnHitung.BackColor = SystemColors.ActiveCaption
        btnHitung.Location = New Point(220, 74)
        btnHitung.Name = "btnHitung"
        btnHitung.Size = New Size(94, 29)
        btnHitung.TabIndex = 13
        btnHitung.Text = "Hitung"
        btnHitung.UseVisualStyleBackColor = False
        ' 
        ' btnSimpan
        ' 
        btnSimpan.BackColor = Color.SpringGreen
        btnSimpan.Location = New Point(221, 111)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(94, 29)
        btnSimpan.TabIndex = 14
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        btnUpdate.Location = New Point(320, 74)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(94, 29)
        btnUpdate.TabIndex = 15
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnHapus
        ' 
        btnHapus.BackColor = Color.IndianRed
        btnHapus.Location = New Point(320, 111)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(94, 29)
        btnHapus.TabIndex = 16
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = False
        ' 
        ' btnBersih
        ' 
        btnBersih.BackColor = Color.DarkGray
        btnBersih.Location = New Point(420, 74)
        btnBersih.Name = "btnBersih"
        btnBersih.Size = New Size(94, 29)
        btnBersih.TabIndex = 17
        btnBersih.Text = "Bersihkan"
        btnBersih.UseVisualStyleBackColor = False
        ' 
        ' dgvData
        ' 
        dgvData.AllowUserToAddRows = False
        dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvData.BackgroundColor = SystemColors.ControlLightLight
        dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvData.Location = New Point(232, 169)
        dgvData.MultiSelect = False
        dgvData.Name = "dgvData"
        dgvData.ReadOnly = True
        dgvData.RowHeadersWidth = 51
        dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvData.Size = New Size(832, 251)
        dgvData.TabIndex = 18
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.IndianRed
        btnLogout.Location = New Point(906, 37)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(94, 29)
        btnLogout.TabIndex = 19
        btnLogout.Text = "LOGOUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' FormMain
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1109, 553)
        Controls.Add(btnLogout)
        Controls.Add(dgvData)
        Controls.Add(btnBersih)
        Controls.Add(btnHapus)
        Controls.Add(btnUpdate)
        Controls.Add(btnSimpan)
        Controls.Add(btnHitung)
        Controls.Add(txtTotal)
        Controls.Add(lblTotal)
        Controls.Add(numBerat)
        Controls.Add(lblBerat)
        Controls.Add(cboLayanan)
        Controls.Add(lblLayanan)
        Controls.Add(txtAlamat)
        Controls.Add(lblAlamat)
        Controls.Add(txtHP)
        Controls.Add(lblHP)
        Controls.Add(txtNama)
        Controls.Add(lblNama)
        Controls.Add(lblTitle)
        Name = "FormMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Kelola Data Laundry"
        CType(numBerat, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvData, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblHP As Label
    Friend WithEvents txtHP As MaskedTextBox
    Friend WithEvents lblAlamat As Label
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents lblLayanan As Label
    Friend WithEvents cboLayanan As ComboBox
    Friend WithEvents lblBerat As Label
    Friend WithEvents numBerat As NumericUpDown
    Friend WithEvents lblTotal As Label
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents btnHitung As Button
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersih As Button
    Friend WithEvents dgvData As DataGridView
    Friend WithEvents btnLogout As Button
End Class
