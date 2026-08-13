<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.LDni = New System.Windows.Forms.Label()
        Me.LNombre = New System.Windows.Forms.Label()
        Me.LApellido = New System.Windows.Forms.Label()
        Me.LNya = New System.Windows.Forms.Label()
        Me.LModificar = New System.Windows.Forms.Label()
        Me.TDni = New System.Windows.Forms.TextBox()
        Me.TNombre = New System.Windows.Forms.TextBox()
        Me.TApellido = New System.Windows.Forms.TextBox()
        Me.TGuardar = New System.Windows.Forms.Button()
        Me.TEliminar = New System.Windows.Forms.Button()
        Me.TSalir = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.RBVaron = New System.Windows.Forms.RadioButton()
        Me.RBMujer = New System.Windows.Forms.RadioButton()
        Me.CBNaranja = New System.Windows.Forms.CheckBox()
        Me.CBVisa = New System.Windows.Forms.CheckBox()
        Me.CBMastercard = New System.Windows.Forms.CheckBox()
        Me.SuspendLayout()
        '
        'LDni
        '
        Me.LDni.AutoSize = True
        Me.LDni.Location = New System.Drawing.Point(34, 12)
        Me.LDni.Name = "LDni"
        Me.LDni.Size = New System.Drawing.Size(30, 16)
        Me.LDni.TabIndex = 0
        Me.LDni.Text = "DNI"
        '
        'LNombre
        '
        Me.LNombre.AutoSize = True
        Me.LNombre.Location = New System.Drawing.Point(8, 40)
        Me.LNombre.Name = "LNombre"
        Me.LNombre.Size = New System.Drawing.Size(56, 16)
        Me.LNombre.TabIndex = 1
        Me.LNombre.Text = "Nombre"
        '
        'LApellido
        '
        Me.LApellido.AutoSize = True
        Me.LApellido.Location = New System.Drawing.Point(8, 70)
        Me.LApellido.Name = "LApellido"
        Me.LApellido.Size = New System.Drawing.Size(57, 16)
        Me.LApellido.TabIndex = 2
        Me.LApellido.Text = "Apellido"
        '
        'LNya
        '
        Me.LNya.AutoSize = True
        Me.LNya.Location = New System.Drawing.Point(156, 29)
        Me.LNya.Name = "LNya"
        Me.LNya.Size = New System.Drawing.Size(119, 16)
        Me.LNya.TabIndex = 3
        Me.LNya.Text = "Nombre y Apellido"
        '
        'LModificar
        '
        Me.LModificar.AutoSize = True
        Me.LModificar.ForeColor = System.Drawing.Color.Red
        Me.LModificar.Location = New System.Drawing.Point(281, 29)
        Me.LModificar.Name = "LModificar"
        Me.LModificar.Size = New System.Drawing.Size(62, 16)
        Me.LModificar.TabIndex = 4
        Me.LModificar.Text = "Modificar"
        '
        'TDni
        '
        Me.TDni.Location = New System.Drawing.Point(70, 12)
        Me.TDni.Name = "TDni"
        Me.TDni.Size = New System.Drawing.Size(100, 22)
        Me.TDni.TabIndex = 5
        '
        'TNombre
        '
        Me.TNombre.Location = New System.Drawing.Point(65, 40)
        Me.TNombre.Name = "TNombre"
        Me.TNombre.Size = New System.Drawing.Size(100, 22)
        Me.TNombre.TabIndex = 6
        '
        'TApellido
        '
        Me.TApellido.Location = New System.Drawing.Point(65, 70)
        Me.TApellido.Name = "TApellido"
        Me.TApellido.Size = New System.Drawing.Size(100, 22)
        Me.TApellido.TabIndex = 7
        '
        'TGuardar
        '
        Me.TGuardar.Location = New System.Drawing.Point(314, 226)
        Me.TGuardar.Name = "TGuardar"
        Me.TGuardar.Size = New System.Drawing.Size(75, 23)
        Me.TGuardar.TabIndex = 8
        Me.TGuardar.Text = "Guardar"
        Me.TGuardar.UseVisualStyleBackColor = True
        Me.TGuardar.Image = CType(System.Drawing.SystemIcons.Information.ToBitmap(), System.Drawing.Image)
        Me.TGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TGuardar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TEliminar
        '
        Me.TEliminar.Location = New System.Drawing.Point(200, 226)
        Me.TEliminar.Name = "TEliminar"
        Me.TEliminar.Size = New System.Drawing.Size(75, 23)
        Me.TEliminar.TabIndex = 9
        Me.TEliminar.Text = "Eliminar"
        Me.TEliminar.UseVisualStyleBackColor = True
        Me.TEliminar.Image = CType(System.Drawing.SystemIcons.Error.ToBitmap(), System.Drawing.Image)
        Me.TEliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleRight

        'TSalir
        '
        Me.TSalir.Location = New System.Drawing.Point(80, 226)
        Me.TSalir.Name = "TSalir"
        Me.TSalir.Size = New System.Drawing.Size(75, 23)
        Me.TSalir.TabIndex = 10
        Me.TSalir.Text = "Salir"
        Me.TSalir.UseVisualStyleBackColor = True
        Me.TSalir.Image = CType(System.Drawing.SystemIcons.Shield.ToBitmap(), System.Drawing.Image)
        Me.TSalir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TSalir.TextAlign = System.Drawing.ContentAlignment.MiddleRight

        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightBlue
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Location = New System.Drawing.Point(40, 60)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(230, 110)
        Me.Panel1.TabIndex = 10

        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.LightGray
        Me.PictureBox1.Location = New System.Drawing.Point(400, 60)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(120, 120)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 11
        Me.PictureBox1.TabStop = False

        'RBVaron
        '
        Me.RBVaron.AutoSize = True
        Me.RBVaron.Location = New System.Drawing.Point(400, 190)
        Me.RBVaron.Name = "RBVaron"
        Me.RBVaron.Size = New System.Drawing.Size(63, 20)
        Me.RBVaron.TabIndex = 12
        Me.RBVaron.TabStop = True
        Me.RBVaron.Text = "Varon"
        Me.RBVaron.UseVisualStyleBackColor = True
        Me.RBVaron.Checked = True

        'RBMujer
        '
        Me.RBMujer.AutoSize = True
        Me.RBMujer.Location = New System.Drawing.Point(470, 190)
        Me.RBMujer.Name = "RBMujer"
        Me.RBMujer.Size = New System.Drawing.Size(62, 20)
        Me.RBMujer.TabIndex = 13
        Me.RBMujer.TabStop = True
        Me.RBMujer.Text = "Mujer"
        Me.RBMujer.UseVisualStyleBackColor = True

        'CBNaranja
        '
        Me.CBNaranja.AutoSize = True
        Me.CBNaranja.Location = New System.Drawing.Point(400, 220)
        Me.CBNaranja.Name = "CBNaranja"
        Me.CBNaranja.Size = New System.Drawing.Size(72, 20)
        Me.CBNaranja.TabIndex = 14
        Me.CBNaranja.Text = "Naranja"
        Me.CBNaranja.UseVisualStyleBackColor = True

        'CBVisa
        '
        Me.CBVisa.AutoSize = True
        Me.CBVisa.Location = New System.Drawing.Point(400, 250)
        Me.CBVisa.Name = "CBVisa"
        Me.CBVisa.Size = New System.Drawing.Size(50, 20)
        Me.CBVisa.TabIndex = 15
        Me.CBVisa.Text = "Visa"
        Me.CBVisa.UseVisualStyleBackColor = True

        'CBMastercard
        '
        Me.CBMastercard.AutoSize = True
        Me.CBMastercard.Location = New System.Drawing.Point(400, 280)
        Me.CBMastercard.Name = "CBMastercard"
        Me.CBMastercard.Size = New System.Drawing.Size(92, 20)
        Me.CBMastercard.TabIndex = 16
        Me.CBMastercard.Text = "Mastercard"
        Me.CBMastercard.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        ' Añadir controles al panel
        Me.Panel1.Controls.Add(Me.LDni)
        Me.Panel1.Controls.Add(Me.LNombre)
        Me.Panel1.Controls.Add(Me.LApellido)
        Me.Panel1.Controls.Add(Me.TDni)
        Me.Panel1.Controls.Add(Me.TNombre)
        Me.Panel1.Controls.Add(Me.TApellido)
        ' Añadir controles al formulario
        Me.Controls.Add(Me.TEliminar)
        Me.Controls.Add(Me.TGuardar)
        Me.Controls.Add(Me.TSalir)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.RBVaron)
        Me.Controls.Add(Me.RBMujer)
        Me.Controls.Add(Me.CBNaranja)
        Me.Controls.Add(Me.CBVisa)
        Me.Controls.Add(Me.CBMastercard)
        Me.Controls.Add(Me.LModificar)
        Me.Controls.Add(Me.LNya)
        Me.Name = "Form1"
        Me.Text = "Pequeño Formulario"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LDni As Label
    Friend WithEvents LNombre As Label
    Friend WithEvents LApellido As Label
    Friend WithEvents LNya As Label
    Friend WithEvents LModificar As Label
    Friend WithEvents TDni As TextBox
    Friend WithEvents TNombre As TextBox
    Friend WithEvents TApellido As TextBox
    Friend WithEvents TGuardar As Button
    Friend WithEvents TEliminar As Button
    Friend WithEvents TSalir As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RBVaron As RadioButton
    Friend WithEvents RBMujer As RadioButton
    Friend WithEvents CBNaranja As CheckBox
    Friend WithEvents CBVisa As CheckBox
    Friend WithEvents CBMastercard As CheckBox
End Class
