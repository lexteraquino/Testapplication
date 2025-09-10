Public Class test
    Dim strdate As Date = Date.Now
    Dim val As Double
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'val = txtval1.Text
        'strdate = "5/31/2021 06:00 AM"
        'txtval2.Text = DateAdd(DateInterval.Minute, val, strdate)
        ''lblhrs.Text = FormatDateTime(txtval2.Text, DateFormat.ShortTime)
        'lblhrs.Text = Mid(txtval2.Text, 4, 2)
        txtval2.Text = Format(strdate, "hh:mm tt")
    End Sub

    Private Sub txtval3_TextChanged(sender As Object, e As EventArgs) Handles txtval3.TextChanged

    End Sub
End Class