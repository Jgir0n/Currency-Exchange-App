Public Class CurrencyExchangeForm
    Dim firstbox, result As Double

    Private Sub YuanButton_Click(sender As Object, e As EventArgs) Handles YuanButton.Click
        CurrencyLabel.Text = "Yuan "
        firstbox = Integer.Parse(DollarsTextBox.Text)
        result = firstbox * 7.12
        CurrencyTextBox.Text = result.ToString
    End Sub

    Private Sub EuroButton_Click(sender As Object, e As EventArgs) Handles EuroButton.Click
        CurrencyLabel.Text = "Euro"
        firstbox = Integer.Parse(DollarsTextBox.Text)
        result = firstbox * 0.92
        CurrencyTextBox.Text = result.ToString
    End Sub

    Private Sub CanadianButton_Click(sender As Object, e As EventArgs) Handles CanadianButton.Click
        CurrencyLabel.Text = "Canadian"
        firstbox = Integer.Parse(DollarsTextBox.Text)
        result = firstbox * 1.36
        CurrencyTextBox.Text = result.ToString
    End Sub

    Private Sub PoundsButton_Click(sender As Object, e As EventArgs) Handles PoundsButton.Click
        CurrencyLabel.Text = "Pound "
        firstbox = Integer.Parse(DollarsTextBox.Text)
        result = firstbox * 0.79
        CurrencyTextBox.Text = result.ToString
    End Sub
End Class
