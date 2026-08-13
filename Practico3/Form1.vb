Partial Public Class Form1
    Private Sub TDni_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TDni.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True ' Cancela la tecla pulsada
        End If
    End Sub

    Private Sub TSalir_Click(sender As Object, e As EventArgs) Handles TSalir.Click
        ' Cierra la aplicación
        Me.Close()
    End Sub

    Private Sub RBVaron_CheckedChanged(sender As Object, e As EventArgs) Handles RBVaron.CheckedChanged
        If RBVaron.Checked Then
            ' Intentar cargar recurso llamado "Varon"; si no existe, intentar archivo en disco, si no, fallback
            Try
                ' Intentar cargar desde recursos (prueba mayúsculas/minúsculas)
                Dim res = My.Resources.ResourceManager.GetObject("Varon")
                If res Is Nothing Then res = My.Resources.ResourceManager.GetObject("varon")
                If res IsNot Nothing Then
                    PictureBox1.Image = CType(res, Drawing.Image)
                Else
                    Dim p = FindImageFile("varon.png")
                    If Not String.IsNullOrEmpty(p) Then
                        PictureBox1.Image = Drawing.Image.FromFile(p)
                    Else
                        PictureBox1.Image = SystemIcons.Application.ToBitmap()
                    End If
                End If
            Catch ex As Exception
                PictureBox1.Image = SystemIcons.Application.ToBitmap()
            End Try
        End If
    End Sub

    Private Sub RBMujer_CheckedChanged(sender As Object, e As EventArgs) Handles RBMujer.CheckedChanged
        If RBMujer.Checked Then
            Try
                ' Intentar cargar desde recursos (prueba mayúsculas/minúsculas)
                Dim res = My.Resources.ResourceManager.GetObject("Mujer")
                If res Is Nothing Then res = My.Resources.ResourceManager.GetObject("mujer")
                If res IsNot Nothing Then
                    PictureBox1.Image = CType(res, Drawing.Image)
                Else
                    Dim p = FindImageFile("mujer.png")
                    If Not String.IsNullOrEmpty(p) Then
                        PictureBox1.Image = Drawing.Image.FromFile(p)
                    Else
                        PictureBox1.Image = SystemIcons.Question.ToBitmap()
                    End If
                End If
            Catch ex As Exception
                PictureBox1.Image = SystemIcons.Question.ToBitmap()
            End Try
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Establecer imagen inicial según el radio button seleccionado
        If RBVaron.Checked Then
            RBVaron_CheckedChanged(RBVaron, EventArgs.Empty)
        ElseIf RBMujer.Checked Then
            RBMujer_CheckedChanged(RBMujer, EventArgs.Empty)
        End If
    End Sub

    Private Function FindImageFile(fileName As String) As String
        ' Busca el fichero en el directorio de ejecución y sube hasta 6 niveles
        Try
            Dim dir = Application.StartupPath
            For i As Integer = 0 To 6
                Dim p = System.IO.Path.Combine(dir, fileName)
                If System.IO.File.Exists(p) Then
                    Return p
                End If
                ' También buscar dentro de una carpeta llamada "Practico3" si existe en este nivel
                Dim pProj = System.IO.Path.Combine(dir, "Practico3", fileName)
                If System.IO.File.Exists(pProj) Then
                    Return pProj
                End If
                dir = System.IO.Path.GetDirectoryName(dir)
                If String.IsNullOrEmpty(dir) Then Exit For
            Next
        Catch ex As Exception
            ' ignorar
        End Try
        Return String.Empty
    End Function

    Private Sub TNombre_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TNombre.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsSeparator(e.KeyChar) Then
            e.Handled = True ' Si no es una letra, cancela la tecla pulsada
        End If
    End Sub

    Private Sub TApellido_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TApellido.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsSeparator(e.KeyChar) Then
            e.Handled = True ' Si no es una letra, cancela la tecla pulsada
        End If
    End Sub

    Private Sub TGuardar_Click(sender As Object, e As EventArgs) Handles TGuardar.Click
        If TDni.Text = "" Or TNombre.Text = "" Or TApellido.Text = "" Then
            MsgBox("Debe Completar todos los campos", MsgBoxStyle.Critical, "Error")
        Else
            ' Paso 8: Crear la variable ask
            Dim ask As MsgBoxResult

            ' Paso 9: MsgBox de consulta con focus en SI (DefaultButton1)
            ' Al usar YesNo, el botón 1 es "Sí" y el botón 2 es "No".
            ask = MsgBox("¿Seguro que desea insertar un nuevo Cliente?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo Or MsgBoxStyle.DefaultButton1, "Confirmar Insercion")

            ' Evaluamos qué botón presionó el usuario
            If ask = MsgBoxResult.Yes Then
                ' Se actualiza el label
                LModificar.Text = TNombre.Text & " " & TApellido.Text

                ' Paso 10: Mensaje de información
                MsgBox("El Cliente: " & TNombre.Text & " " & TApellido.Text & " se insertó correctamente", MsgBoxStyle.Information, "Guardar")
            End If
            ' Si presiona "No", el If no se ejecuta y no sucede nada.
        End If
    End Sub

    Private Sub TEliminar_Click(sender As Object, e As EventArgs) Handles TEliminar.Click
        Dim nombreCompleto As String = TNombre.Text & " " & TApellido.Text

        ' Paso 11: MsgBox de Exclamación con focus en NO (DefaultButton2)
        Dim ask As MsgBoxResult
        ask = MsgBox("Está a punto de eliminar el Cliente: " & nombreCompleto, MsgBoxStyle.Exclamation Or MsgBoxStyle.YesNo Or MsgBoxStyle.DefaultButton2, "Confirmar Eliminación")

        ' Paso 12: Si presiona SI, limpiamos todo. Si es NO, no pasa nada.
        If ask = MsgBoxResult.Yes Then
            ' Limpiar los TextBox
            TDni.Clear()
            TNombre.Clear()
            TApellido.Clear()

            ' Limpiar el Label (lo dejamos vacío o le devolvemos su texto original)
            LModificar.Text = "Modificar"

            ' Mensaje confirmando la eliminación
            MsgBox("El Cliente: " & nombreCompleto & " se eliminó correctamente", MsgBoxStyle.Information, "Eliminar")
        End If
    End Sub
End Class
