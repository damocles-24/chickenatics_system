Module mod_textboxextensions
    ' Attach Ctrl+A to all textboxes inside a form
    Public Sub EnableCtrlAForTextBoxes(frm As Form)
        AddCtrlAHandler(frm)
    End Sub

    ' Recursive loop for nested controls (panels, groupboxes, etc.)
    Private Sub AddCtrlAHandler(parent As Control)
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is TextBox Then
                AddHandler ctrl.KeyDown, AddressOf TextBox_CtrlA
            ElseIf ctrl.HasChildren Then
                AddCtrlAHandler(ctrl)
            End If
        Next
    End Sub

    ' Actual Ctrl+A logic
    Private Sub TextBox_CtrlA(sender As Object, e As KeyEventArgs)
        If e.Control AndAlso e.KeyCode = Keys.A Then
            DirectCast(sender, TextBox).SelectAll()
            e.SuppressKeyPress = True
        End If
    End Sub
End Module
