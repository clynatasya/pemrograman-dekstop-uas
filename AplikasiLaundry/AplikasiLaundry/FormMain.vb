Public Class FormMain
    Private dataTable As New DataTable()
    Private selectedIndex As Integer = -1

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize DataTable dengan kolom-kolom
        dataTable.Columns.Add("No", GetType(Integer))
        dataTable.Columns.Add("Nama Pelanggan", GetType(String))
        dataTable.Columns.Add("No HP", GetType(String))
        dataTable.Columns.Add("Alamat", GetType(String))
        dataTable.Columns.Add("Jenis Layanan", GetType(String))
        dataTable.Columns.Add("Berat (Kg)", GetType(Decimal))
        dataTable.Columns.Add("Total Biaya", GetType(String))

        ' Set DataGridView data source
        dgvData.DataSource = dataTable
    End Sub

    ' Button Hitung - Menghitung total biaya
    Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click
        If cboLayanan.SelectedIndex = -1 Then
            MessageBox.Show("Pilih jenis layanan terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim harga As Decimal = 0

        ' Tentukan harga berdasarkan jenis layanan
        Select Case cboLayanan.SelectedIndex
            Case 0 ' Cuci Kering
                harga = 5000
            Case 1 ' Cuci Setrika
                harga = 7000
            Case 2 ' Setrika Saja
                harga = 3000
            Case 3 ' Express
                harga = 10000
        End Select

        ' Hitung total
        Dim total As Decimal = harga * numBerat.Value
        txtTotal.Text = "Rp " & total.ToString("N0")

        MessageBox.Show("Total biaya berhasil dihitung!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Button Simpan - Menyimpan data baru
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        ' Validasi input
        If txtNama.Text = "" Then
            MessageBox.Show("Nama pelanggan harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNama.Focus()
            Return
        End If

        If txtHP.Text.Replace("-", "").Trim() = "" Then
            MessageBox.Show("No HP harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHP.Focus()
            Return
        End If

        If txtAlamat.Text = "" Then
            MessageBox.Show("Alamat harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAlamat.Focus()
            Return
        End If

        If cboLayanan.SelectedIndex = -1 Then
            MessageBox.Show("Pilih jenis layanan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboLayanan.Focus()
            Return
        End If

        If txtTotal.Text = "" Then
            MessageBox.Show("Hitung total biaya terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Tambah data ke DataTable
        Dim row As DataRow = dataTable.NewRow()
        row("No") = dataTable.Rows.Count + 1
        row("Nama Pelanggan") = txtNama.Text
        row("No HP") = txtHP.Text
        row("Alamat") = txtAlamat.Text
        row("Jenis Layanan") = cboLayanan.Text.Split("("c)(0).Trim()
        row("Berat (Kg)") = numBerat.Value
        row("Total Biaya") = txtTotal.Text
        dataTable.Rows.Add(row)

        MessageBox.Show("Data berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Bersihkan form
        ClearForm()
    End Sub

    ' Button Update - Mengupdate data yang dipilih
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedIndex = -1 Then
            MessageBox.Show("Pilih data yang ingin diupdate dari tabel!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validasi input
        If txtNama.Text = "" Or txtHP.Text.Replace("-", "").Trim() = "" Or txtAlamat.Text = "" Or cboLayanan.SelectedIndex = -1 Or txtTotal.Text = "" Then
            MessageBox.Show("Semua data harus diisi dan dihitung!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Update data
        dataTable.Rows(selectedIndex)("Nama Pelanggan") = txtNama.Text
        dataTable.Rows(selectedIndex)("No HP") = txtHP.Text
        dataTable.Rows(selectedIndex)("Alamat") = txtAlamat.Text
        dataTable.Rows(selectedIndex)("Jenis Layanan") = cboLayanan.Text.Split("("c)(0).Trim()
        dataTable.Rows(selectedIndex)("Berat (Kg)") = numBerat.Value
        dataTable.Rows(selectedIndex)("Total Biaya") = txtTotal.Text

        MessageBox.Show("Data berhasil diupdate!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ClearForm()
        selectedIndex = -1
    End Sub

    ' Button Hapus - Menghapus data yang dipilih
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If selectedIndex = -1 Then
            MessageBox.Show("Pilih data yang ingin dihapus dari tabel!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus data ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            dataTable.Rows.RemoveAt(selectedIndex)
            MessageBox.Show("Data berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Update nomor urut
            UpdateRowNumbers()

            ClearForm()
            selectedIndex = -1
        End If
    End Sub

    ' Button Bersihkan - Membersihkan semua input
    Private Sub btnBersih_Click(sender As Object, e As EventArgs) Handles btnBersih.Click
        ClearForm()
        selectedIndex = -1
    End Sub

    ' DataGridView Cell Click - Mengisi form saat data diklik
    Private Sub dgvData_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvData.CellClick
        If e.RowIndex >= 0 Then
            selectedIndex = e.RowIndex
            Dim row As DataRow = dataTable.Rows(e.RowIndex)

            ' Isi form dengan data yang dipilih
            txtNama.Text = row("Nama Pelanggan").ToString()
            txtHP.Text = row("No HP").ToString()
            txtAlamat.Text = row("Alamat").ToString()

            ' Pilih jenis layanan di ComboBox
            Dim layanan As String = row("Jenis Layanan").ToString().Trim()
            For i As Integer = 0 To cboLayanan.Items.Count - 1
                If cboLayanan.Items(i).ToString().StartsWith(layanan) Then
                    cboLayanan.SelectedIndex = i
                    Exit For
                End If
            Next

            numBerat.Value = CDec(row("Berat (Kg)"))
            txtTotal.Text = row("Total Biaya").ToString()
        End If
    End Sub

    ' Button Logout - Kembali ke halaman login
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            ' Buka form login
            Dim formLogin As New FormLogin()
            formLogin.Show()

            ' Tutup form ini
            Me.Close()
        End If
    End Sub

    ' Fungsi untuk membersihkan form
    Private Sub ClearForm()
        txtNama.Clear()
        txtHP.Clear()
        txtAlamat.Clear()
        cboLayanan.SelectedIndex = -1
        numBerat.Value = 1
        txtTotal.Clear()
    End Sub

    ' Fungsi untuk update nomor urut setelah hapus
    Private Sub UpdateRowNumbers()
        For i As Integer = 0 To dataTable.Rows.Count - 1
            dataTable.Rows(i)("No") = i + 1
        Next
    End Sub
End Class