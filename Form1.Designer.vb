<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        TextBox1 = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        DateTimePicker1 = New DateTimePicker()
        PictureBox1 = New PictureBox()
        Label3 = New Label()
        TextBox2 = New TextBox()
        Label4 = New Label()
        CheckedListBox1 = New CheckedListBox()
        Label5 = New Label()
        NumericUpDown1 = New NumericUpDown()
        Label6 = New Label()
        btnHitung = New Button()
        btnKeluar = New Button()
        Label7 = New Label()
        txtTotal = New TextBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Palatino Linotype", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(221, 12)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(377, 32)
        TextBox1.TabIndex = 0
        TextBox1.Text = "BTS (ARIRANG) IN JAKARTA 2026 - DAY 1"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(12, 57)
        Label1.Name = "Label1"
        Label1.Size = New Size(138, 28)
        Label1.TabIndex = 1
        Label1.Text = "Detail Pesanan"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(368, 92)
        Label2.Name = "Label2"
        Label2.Size = New Size(121, 25)
        Label2.TabIndex = 2
        Label2.Text = "Jadwal Event :"
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Font = New Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DateTimePicker1.Location = New Point(491, 89)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(293, 29)
        DateTimePicker1.TabIndex = 3
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Location = New Point(19, 104)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(326, 213)
        PictureBox1.TabIndex = 4
        PictureBox1.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(370, 132)
        Label3.Name = "Label3"
        Label3.Size = New Size(118, 25)
        Label3.TabIndex = 5
        Label3.Text = "Lokasi Event :"
        ' 
        ' TextBox2
        ' 
        TextBox2.Font = New Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox2.Location = New Point(491, 129)
        TextBox2.Multiline = True
        TextBox2.Name = "TextBox2"
        TextBox2.ScrollBars = ScrollBars.Horizontal
        TextBox2.Size = New Size(293, 31)
        TextBox2.TabIndex = 6
        TextBox2.Text = "Gelora Bung Karno Stadium, Jakarta"
        ' 
        ' Label4
        ' 
        Label4.AccessibleRole = AccessibleRole.Cursor
        Label4.AutoSize = True
        Label4.Location = New Point(371, 171)
        Label4.Name = "Label4"
        Label4.Size = New Size(117, 25)
        Label4.TabIndex = 7
        Label4.Text = "Kategori       :"
        ' 
        ' CheckedListBox1
        ' 
        CheckedListBox1.FormattingEnabled = True
        CheckedListBox1.Items.AddRange(New Object() {"VIP", "CAT1", "CAT2"})
        CheckedListBox1.Location = New Point(496, 174)
        CheckedListBox1.Name = "CheckedListBox1"
        CheckedListBox1.Size = New Size(289, 88)
        CheckedListBox1.TabIndex = 8
        ' 
        ' Label5
        ' 
        Label5.AccessibleRole = AccessibleRole.Cursor
        Label5.AutoSize = True
        Label5.Location = New Point(370, 272)
        Label5.Name = "Label5"
        Label5.Size = New Size(116, 25)
        Label5.TabIndex = 11
        Label5.Text = "Jumlah         :"
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(496, 271)
        NumericUpDown1.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        NumericUpDown1.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(180, 31)
        NumericUpDown1.TabIndex = 12
        NumericUpDown1.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(371, 328)
        Label6.Name = "Label6"
        Label6.Size = New Size(118, 25)
        Label6.TabIndex = 13
        Label6.Text = "Total             :"
        ' 
        ' btnHitung
        ' 
        btnHitung.Location = New Point(491, 377)
        btnHitung.Name = "btnHitung"
        btnHitung.Size = New Size(148, 33)
        btnHitung.TabIndex = 14
        btnHitung.Text = "Hitung Total"
        btnHitung.UseVisualStyleBackColor = True
        ' 
        ' btnKeluar
        ' 
        btnKeluar.Location = New Point(678, 377)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(110, 33)
        btnKeluar.TabIndex = 15
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(497, 329)
        Label7.Name = "Label7"
        Label7.Size = New Size(0, 25)
        Label7.TabIndex = 16
        ' 
        ' txtTotal
        ' 
        txtTotal.Font = New Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTotal.Location = New Point(491, 328)
        txtTotal.Multiline = True
        txtTotal.Name = "txtTotal"
        txtTotal.ReadOnly = True
        txtTotal.ScrollBars = ScrollBars.Horizontal
        txtTotal.Size = New Size(293, 31)
        txtTotal.TabIndex = 17
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(txtTotal)
        Controls.Add(Label7)
        Controls.Add(btnKeluar)
        Controls.Add(btnHitung)
        Controls.Add(Label6)
        Controls.Add(NumericUpDown1)
        Controls.Add(Label5)
        Controls.Add(CheckedListBox1)
        Controls.Add(Label4)
        Controls.Add(TextBox2)
        Controls.Add(Label3)
        Controls.Add(PictureBox1)
        Controls.Add(DateTimePicker1)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(TextBox1)
        Name = "Form1"
        Text = "Pemesanan Tiket"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents CheckedListBox1 As CheckedListBox
    Friend WithEvents Label5 As Label
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents Label6 As Label
    Friend WithEvents btnHitung As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents txtTotal As TextBox

End Class
