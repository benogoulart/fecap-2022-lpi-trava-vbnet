<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmlogin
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
        Me.btnentrar = New System.Windows.Forms.Button()
        Me.lblsenha = New System.Windows.Forms.Label()
        Me.txtsenha = New System.Windows.Forms.TextBox()
        Me.lbluser = New System.Windows.Forms.Label()
        Me.txtuser = New System.Windows.Forms.TextBox()
        Me.pctlogo = New System.Windows.Forms.PictureBox()
        Me.pctfecap = New System.Windows.Forms.PictureBox()
        CType(Me.pctlogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pctfecap, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnentrar
        '
        Me.btnentrar.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnentrar.Location = New System.Drawing.Point(130, 241)
        Me.btnentrar.Name = "btnentrar"
        Me.btnentrar.Size = New System.Drawing.Size(74, 34)
        Me.btnentrar.TabIndex = 13
        Me.btnentrar.Text = "Entrar"
        Me.btnentrar.UseVisualStyleBackColor = True
        '
        'lblsenha
        '
        Me.lblsenha.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsenha.Location = New System.Drawing.Point(115, 189)
        Me.lblsenha.Name = "lblsenha"
        Me.lblsenha.Size = New System.Drawing.Size(100, 23)
        Me.lblsenha.TabIndex = 12
        Me.lblsenha.Text = "Senha"
        Me.lblsenha.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'txtsenha
        '
        Me.txtsenha.Location = New System.Drawing.Point(46, 215)
        Me.txtsenha.Name = "txtsenha"
        Me.txtsenha.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtsenha.Size = New System.Drawing.Size(232, 20)
        Me.txtsenha.TabIndex = 11
        '
        'lbluser
        '
        Me.lbluser.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbluser.Location = New System.Drawing.Point(115, 128)
        Me.lbluser.Name = "lbluser"
        Me.lbluser.Size = New System.Drawing.Size(100, 23)
        Me.lbluser.TabIndex = 10
        Me.lbluser.Text = "Usuário"
        Me.lbluser.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'txtuser
        '
        Me.txtuser.Location = New System.Drawing.Point(46, 154)
        Me.txtuser.Name = "txtuser"
        Me.txtuser.Size = New System.Drawing.Size(232, 20)
        Me.txtuser.TabIndex = 8
        '
        'pctlogo
        '
        Me.pctlogo.Image = Global.LPI_desafio.My.Resources.Resources._230_2302047_fundao_escola_de_comrcio_lvares_penteado
        Me.pctlogo.Location = New System.Drawing.Point(55, 9)
        Me.pctlogo.Name = "pctlogo"
        Me.pctlogo.Size = New System.Drawing.Size(195, 101)
        Me.pctlogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pctlogo.TabIndex = 9
        Me.pctlogo.TabStop = False
        '
        'pctfecap
        '
        Me.pctfecap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.pctfecap.Image = Global.LPI_desafio.My.Resources.Resources.download__1_
        Me.pctfecap.Location = New System.Drawing.Point(46, 307)
        Me.pctfecap.Name = "pctfecap"
        Me.pctfecap.Size = New System.Drawing.Size(249, 40)
        Me.pctfecap.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.pctfecap.TabIndex = 7
        Me.pctfecap.TabStop = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(147, Byte), Integer), CType(CType(201, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(327, 372)
        Me.Controls.Add(Me.btnentrar)
        Me.Controls.Add(Me.lblsenha)
        Me.Controls.Add(Me.txtsenha)
        Me.Controls.Add(Me.lbluser)
        Me.Controls.Add(Me.pctlogo)
        Me.Controls.Add(Me.txtuser)
        Me.Controls.Add(Me.pctfecap)
        Me.Name = "Form1"
        Me.Text = "frmlogin"
        CType(Me.pctlogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pctfecap, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnentrar As System.Windows.Forms.Button
    Friend WithEvents lblsenha As System.Windows.Forms.Label
    Friend WithEvents txtsenha As System.Windows.Forms.TextBox
    Friend WithEvents lbluser As System.Windows.Forms.Label
    Friend WithEvents pctlogo As System.Windows.Forms.PictureBox
    Friend WithEvents txtuser As System.Windows.Forms.TextBox
    Friend WithEvents pctfecap As System.Windows.Forms.PictureBox

End Class
