Public Class TabButton
    Public ExplorerUserControl As TabPageUserControl
    Public DontChangeTabThatExist As Boolean = False

    Private Sub TabButton_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ExplorerUserControl = Tag
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Main.MainForm.AddTabUserControl(ExplorerUserControl)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Main.Controller.RunCommand("IsRunningInEmulator") = True Then
            'Debug.WriteLine("hi")
            Dim newversion As New Version(Main.Controller.GetProgramVersion())
            If newversion.Revision > 300 Then
                Me.Dispose()
                If DontChangeTabThatExist = False Then
                    Main.MainForm.TabThatExist = Main.MainForm.TabThatExist - 1
                End If
            End If
        Else
            If My.Application.Info.Version.Revision > 300 Or My.Application.Info.Version.Revision = 0 Then
                Me.Dispose()
                If DontChangeTabThatExist = False Then
                    Main.MainForm.TabThatExist = Main.MainForm.TabThatExist - 1
                End If
            End If
        End If
    End Sub
End Class
