Public Class TabViewer
    Private Sub TabViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub LoadTabButtons()
        For Each c As Windows.Forms.Control In Tag.Controls

        Next

    End Sub
End Class