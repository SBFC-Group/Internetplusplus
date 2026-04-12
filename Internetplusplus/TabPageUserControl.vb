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
End Class
