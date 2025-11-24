Module ModuleFormHelpers
    Public Sub MoveFormToMonitorFullScreen(frm As Form)
        Dim targetScreen As Screen

        ' Use second monitor if available, otherwise primary
        If Screen.AllScreens.Length > 1 Then
            targetScreen = Screen.AllScreens(1)
        Else
            targetScreen = Screen.PrimaryScreen


        End If

        frm.StartPosition = FormStartPosition.Manual
        frm.Bounds = targetScreen.Bounds
        frm.FormBorderStyle = FormBorderStyle.None
        frm.WindowState = FormWindowState.Maximized
    End Sub
End Module
