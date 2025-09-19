Public Class Form1

    Private ReadOnly beveragePrices As New Dictionary(Of String, Decimal)() From {
        {"Mocha", 170D},
        {"Latte", 150D},
        {"Americano", 120D},
        {"Cappuccino", 160D}
    }

    Private Sub BtnCalculate_Click(sender As Object, e As EventArgs) Handles BtnCalculate.Click
        Try

            If String.IsNullOrWhiteSpace(txtCustomersName.Text) Then
                MessageBox.Show("Please enter a customer name.")
                txtCustomersName.Focus()
                Exit Sub
            End If


            If cmbBeverage.SelectedIndex = -1 Then
                MessageBox.Show("Please select a beverage.")
                cmbBeverage.Focus()
                Exit Sub
            End If


            Dim quantity As Integer = CInt(nudQuantityValue)
            If quantity <= 0 Then
                MessageBox.Show("Quantity must be greater than zero.")
                nudQuantity.Focus()
                Exit Sub
            End If


            Dim beverage As String = cmbBeverage.SelectedItem.ToString()
            Dim itemPrice As Decimal = beveragePrices(beverage)
            Dim subtotal As Decimal = itemPrice * quantity
            Dim discountAmount As Decimal = If(chkDiscount.Checked, subtotal * 0.1D, 0D)
            Dim finalTotal As Decimal = subtotal - discountAmount


            txtSubtotal.Text = subtotal.ToString("₱#,##0.00")
            txtFinalTotal.Text = finalTotal.ToString("₱#,##0.00")

            MessageBox.Show($"Order for {txtCustomersName.Text} submitted." & vbCrLf &
                            $"Beverage: {beverage}" & vbCrLf &
                            $"Quantity: {quantity}" & vbCrLf &
                            $"Total: {finalTotal.ToString("₱#,##0.00")}")
        Catch ex As KeyNotFoundException
            MessageBox.Show("Error: Price not found for the selected beverage.")
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message)
        End Try
    End Sub
End Class
