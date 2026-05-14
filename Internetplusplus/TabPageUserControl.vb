Public Class TabPageUserControl
    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        WebView21.GoBack()
    End Sub

    Private Sub ForwardButton_Click(sender As Object, e As EventArgs) Handles ForwardButton.Click
        WebView21.GoForward()
    End Sub

    Private Sub RefreshButton_Click(sender As Object, e As EventArgs) Handles RefreshButton.Click
        WebView21.Reload()
    End Sub

    Private Sub SearchButton_Click(sender As Object, e As EventArgs) Handles SearchButton.Click
        Search()
    End Sub

    Public Sub Search()
        If TextBox1.Text = "" Then
        ElseIf TextBox1.Text = "cmd" Then
            Main.Controller.StartCMD("NotNew")
        ElseIf TextBox1.Text.StartsWith("command://") = True Then
            Dim newcommand As String = TextBox1.Text.Replace("command://", "")
            Main.Controller.RunCommand(newcommand)
        ElseIf TextBox1.Text.StartsWith("https://") = True Then
            WebView21.Source = New Uri(TextBox1.Text)
        ElseIf TextBox1.Text.StartsWith("http://") = True Then
            WebView21.Source = New Uri(TextBox1.Text)
        ElseIf TextBox1.Text.StartsWith("file://") = True Then
            WebView21.Source = New Uri(TextBox1.Text)
        Else
            WebView21.Source = New Uri("https://" & TextBox1.Text)
        End If
    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As Windows.Forms.KeyEventArgs) Handles TextBox1.KeyDown
        If e.KeyCode = Windows.Forms.Keys.Enter Then
            Search()
        End If
    End Sub

    Private Sub WebView21_NavigationCompleted(sender As Object, e As Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs) Handles WebView21.NavigationCompleted
        TextBox1.Text = WebView21.Source.AbsoluteUri
        Dim jj As TabButton = Tag
        jj.Button1.Text = WebView21.CoreWebView2.DocumentTitle
    End Sub

    Private IsWebView2FullScreen As Boolean = False

    Private TrueWindowState As Windows.Forms.FormWindowState = Windows.Forms.FormWindowState.Normal

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Try
            If WebView21.CoreWebView2.ContainsFullScreenElement = True Then
                Main.Controller.EnableFullscreen(True)
                Main.MainForm.FlowLayoutPanel1.Visible = False
                Panel1.Visible = False
                Panel2.BorderStyle = Windows.Forms.BorderStyle.None
                IsWebView2FullScreen = True
            ElseIf WebView21.CoreWebView2.ContainsFullScreenElement = False Then
                If IsWebView2FullScreen = True Then
                    IsWebView2FullScreen = False
                    Main.MainForm.FlowLayoutPanel1.Visible = True
                    Panel1.Visible = True
                    Panel2.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    Main.Controller.EnableFullscreen(False)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private AppEmulator As Windows.Forms.Form

    Private Sub TabPageUserControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Main.Controller.RunCommand("IsRunningInEmulator") = True Then
            AppEmulator = Main.Controller.RunCommand("GetAppEmulatorForm")
        End If
    End Sub

    'Private Sub WebView21_CoreWebView2InitializationCompleted(sender As Object, e As Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs) Handles WebView21.CoreWebView2InitializationCompleted
    '    If e.IsSuccess = True Then

    '    End If
    'End Sub
End Class
