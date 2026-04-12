Option Explicit On
Public Class Internetplusplus
    Private Sub Internetplusplus_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Icon = My.Resources._4213462_communication_global_internet_network_web_worldwide_www_115426

        If Main.Controller.SetOrGetArguments() = "" Then
            NewTab(Main.Controller.SetOrGetArguments())
        Else
            NewTab()
        End If
        Timer1.Start()

        Dim tempversion As String = Main.Controller.GetProgramVersion()

        If Main.Controller.RunCommand("IsRunningInEmulator") = True Then
            For Each c As Windows.Forms.Control In Main.Controller.RunCommand("GetAppEmulatorForm").Controls
                If c.Name = "AppPanel" Then
                    AppPanelForAppEmulator = CType(c, Windows.Forms.Panel)
                End If
            Next
        End If


    End Sub

    Private Sub NewTabButton_Click(sender As Object, e As EventArgs) Handles NewTabButton.Click
        NewTab()
    End Sub

    Public TabThatExist As Int64 = 0

    Public Function NewTab(Optional URL As String = Nothing) As TabButton
        Dim ANewTabButton As New TabButton
        Dim NewExplorer As New TabPageUserControl

        Debug.WriteLine(TabThatExist)

        ANewTabButton.Name = "TabButton" & TabThatExist.ToString
        'If URL = Nothing Then
        '    URL = Main.Controller.GetUserFolder()
        'End If
        'NewExplorer.CurrentPath = URL

        ANewTabButton.Tag = NewExplorer
        NewExplorer.Tag = ANewTabButton

        FlowLayoutPanel1.Controls.Add(ANewTabButton)

        TabThatExist = TabThatExist + 1

        Return ANewTabButton
    End Function

    Public Sub AddTabUserControl(explorer As TabPageUserControl)
        Panel1.Controls.Clear()
        Panel1.Controls.Add(explorer)
        explorer.Dock = Windows.Forms.DockStyle.Fill
        explorer.BringToFront()
    End Sub

    Private Sub FlowLayoutPanel1_ControlAdded(sender As Object, e As Windows.Forms.ControlEventArgs) Handles FlowLayoutPanel1.ControlAdded
        For Each Btn As Windows.Forms.Control In FlowLayoutPanel1.Controls
            If Btn.Name = "NewTabButton" Then
                FlowLayoutPanel1.Controls.SetChildIndex(NewTabButton, FlowLayoutPanel1.Controls.Count)
            End If
        Next
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If TabThatExist = 0 Then
            If Main.Controller.RunCommand("IsRunningInEmulator") = True Then
                Debug.WriteLine("hi")
                Dim newversion As New Version(Main.Controller.GetProgramVersion())
                If newversion.Revision > 300 Then
                    Main.Controller.CloseApp(Me)
                End If
            Else
                If My.Application.Info.Version.Revision > 300 Then
                    Main.Controller.CloseApp(Me)
                ElseIf My.Application.Info.Version.Revision = 0 Then
                    Main.Controller.RunCommand("end")
                End If
            End If
        End If
    End Sub

    Public TabViewerForm As New TabViewer
    Public IsTabViewerOpen As Boolean = False

    Private Sub TabViewer_Click(sender As Object, e As EventArgs) Handles TabViewer.Click
        If IsTabViewerOpen = True Then
            IsTabViewerOpen = False
            TabViewerForm.Hide()
        Else
            IsTabViewerOpen = True
            TabViewerForm.Tag = FlowLayoutPanel1
            TabViewerForm.Show()
            TabViewerForm.FlowLayoutPanel1.Controls.Clear()
            TabViewerForm.FlowLayoutPanel1.Controls.Add(TabViewerForm.Button1)
            TabViewerForm.FlowLayoutPanel1.Controls.Add(TabViewerForm.NewTabButton)
            TabViewerForm.LoadTabButtons()
        End If
    End Sub

    Private AppPanelForAppEmulator As Windows.Forms.Panel

    Private Sub TabViewer_MouseDown(sender As Object, e As Windows.Forms.MouseEventArgs) Handles TabViewer.MouseDown

    End Sub

End Class