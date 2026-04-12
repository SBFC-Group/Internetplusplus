Public Class TabViewer
    Private Sub TabViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub LoadTabButtons()
        For Each c As Windows.Forms.Control In Tag.Controls
            If c.Name = "NewTabButton" Or c.Name = "TabViewer" Then
            Else
                NewTab(c)
            End If
        Next

    End Sub

    Public Sub NewTab(TabButton As TabButton, Optional IsFullyNew As Boolean = False)
        Dim ANewTabButton As New TabButton

        ANewTabButton.DontChangeTabThatExist = True
        ANewTabButton.Name = TabButton.Name
        ANewTabButton.Button1.Text = TabButton.Button1.Text
        'ANewTabButton.Tag = TabButton.Tag
        ANewTabButton.Tag = TabButton.Tag

        AddHandler ANewTabButton.Button2.Click, Sub()
                                                    For Each c As Windows.Forms.Control In Tag.Controls
                                                        If c.Name = ANewTabButton.Name Then
                                                            Dim NewButtonThing As TabButton = CType(c, TabButton)
                                                            TabButton.Button2.PerformClick()

                                                            Exit For
                                                        End If
                                                    Next

                                                End Sub

        AddHandler ANewTabButton.Button1.Click, Sub()
                                                    Main.MainForm.IsTabViewerOpen = False
                                                    Hide()
                                                End Sub

        FlowLayoutPanel1.Controls.Add(ANewTabButton)

        If IsFullyNew = True Then
            TabButtonTemp = TabButton
            NewTabButtonTemp = ANewTabButton

            AddHandler TabButton.Button1.TextChanged, AddressOf Button1_TextChanged
        End If
    End Sub

    Private NewTabButtonTemp As TabButton
    Private TabButtonTemp As TabButton

    Private Sub Button1_TextChanged(sender As Object, e As EventArgs)
        RemoveHandler TabButtonTemp.Button1.TextChanged, AddressOf Button1_TextChanged

        NewTabButtonTemp.Button1.Text = TabButtonTemp.Button1.Text

        NewTabButtonTemp = Nothing
        TabButtonTemp = Nothing
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Main.MainForm.IsTabViewerOpen = False
        Hide()
    End Sub

    Private Sub NewTabButton_Click(sender As Object, e As EventArgs) Handles NewTabButton.Click

        NewTab(Main.MainForm.NewTab(), True)
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        For Each Btn As Windows.Forms.Control In FlowLayoutPanel1.Controls
            If Btn.Name = "NewTabButton" Then
                FlowLayoutPanel1.Controls.SetChildIndex(NewTabButton, FlowLayoutPanel1.Controls.Count)
            End If
        Next
    End Sub
End Class