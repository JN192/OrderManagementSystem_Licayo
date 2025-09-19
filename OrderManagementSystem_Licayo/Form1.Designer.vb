<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblCustomerName = New System.Windows.Forms.Label()
        Me.lblSelectBeverage = New System.Windows.Forms.Label()
        Me.nudQuantity = New System.Windows.Forms.Label()
        Me.txtSubtotal = New System.Windows.Forms.Label()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.txtFinalTotal = New System.Windows.Forms.Label()
        Me.txtCustomersName = New System.Windows.Forms.TextBox()
        Me.cmbBeverage = New System.Windows.Forms.ComboBox()
        Me.nmcQuantity = New System.Windows.Forms.NumericUpDown()
        Me.chkDiscount = New System.Windows.Forms.CheckBox()
        Me.btnPlaceOrder = New System.Windows.Forms.Button()
        Me.BtnCalculate = New System.Windows.Forms.Button()
        CType(Me.nmcQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblCustomerName
        '
        Me.lblCustomerName.AutoSize = True
        Me.lblCustomerName.Location = New System.Drawing.Point(149, 32)
        Me.lblCustomerName.Name = "lblCustomerName"
        Me.lblCustomerName.Size = New System.Drawing.Size(82, 13)
        Me.lblCustomerName.TabIndex = 0
        Me.lblCustomerName.Text = "Customer Name"
        '
        'lblSelectBeverage
        '
        Me.lblSelectBeverage.AutoSize = True
        Me.lblSelectBeverage.Location = New System.Drawing.Point(149, 83)
        Me.lblSelectBeverage.Name = "lblSelectBeverage"
        Me.lblSelectBeverage.Size = New System.Drawing.Size(86, 13)
        Me.lblSelectBeverage.TabIndex = 1
        Me.lblSelectBeverage.Text = "Select Beverage"
        '
        'nudQuantity
        '
        Me.nudQuantity.AutoSize = True
        Me.nudQuantity.Location = New System.Drawing.Point(171, 132)
        Me.nudQuantity.Name = "nudQuantity"
        Me.nudQuantity.Size = New System.Drawing.Size(46, 13)
        Me.nudQuantity.TabIndex = 2
        Me.nudQuantity.Text = "Quantity"
        '
        'txtSubtotal
        '
        Me.txtSubtotal.AutoSize = True
        Me.txtSubtotal.Location = New System.Drawing.Point(140, 324)
        Me.txtSubtotal.Name = "txtSubtotal"
        Me.txtSubtotal.Size = New System.Drawing.Size(46, 13)
        Me.txtSubtotal.TabIndex = 3
        Me.txtSubtotal.Text = "Subtotal"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.Location = New System.Drawing.Point(149, 187)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(49, 13)
        Me.lblDiscount.TabIndex = 4
        Me.lblDiscount.Text = "Discount"
        '
        'txtFinalTotal
        '
        Me.txtFinalTotal.AutoSize = True
        Me.txtFinalTotal.Location = New System.Drawing.Point(139, 360)
        Me.txtFinalTotal.Name = "txtFinalTotal"
        Me.txtFinalTotal.Size = New System.Drawing.Size(56, 13)
        Me.txtFinalTotal.TabIndex = 5
        Me.txtFinalTotal.Text = "Final Total"
        '
        'txtCustomersName
        '
        Me.txtCustomersName.Location = New System.Drawing.Point(142, 48)
        Me.txtCustomersName.Name = "txtCustomersName"
        Me.txtCustomersName.Size = New System.Drawing.Size(100, 20)
        Me.txtCustomersName.TabIndex = 6
        '
        'cmbBeverage
        '
        Me.cmbBeverage.FormattingEnabled = True
        Me.cmbBeverage.Items.AddRange(New Object() {" ""Espresso"", 120PHP", " ""Latte"", 150PHP", " ""Cappuccino"", 160PHP", " ""Americano"", 130PHP", " ""Mocha"", 170PHP"})
        Me.cmbBeverage.Location = New System.Drawing.Point(142, 99)
        Me.cmbBeverage.Name = "cmbBeverage"
        Me.cmbBeverage.Size = New System.Drawing.Size(121, 21)
        Me.cmbBeverage.TabIndex = 7
        '
        'nmcQuantity
        '
        Me.nmcQuantity.Location = New System.Drawing.Point(143, 148)
        Me.nmcQuantity.Name = "nmcQuantity"
        Me.nmcQuantity.Size = New System.Drawing.Size(120, 20)
        Me.nmcQuantity.TabIndex = 8
        '
        'chkDiscount
        '
        Me.chkDiscount.AutoSize = True
        Me.chkDiscount.Location = New System.Drawing.Point(152, 203)
        Me.chkDiscount.Name = "chkDiscount"
        Me.chkDiscount.Size = New System.Drawing.Size(15, 14)
        Me.chkDiscount.TabIndex = 9
        Me.chkDiscount.UseVisualStyleBackColor = True
        '
        'btnPlaceOrder
        '
        Me.btnPlaceOrder.Location = New System.Drawing.Point(143, 235)
        Me.btnPlaceOrder.Name = "btnPlaceOrder"
        Me.btnPlaceOrder.Size = New System.Drawing.Size(75, 23)
        Me.btnPlaceOrder.TabIndex = 10
        Me.btnPlaceOrder.Text = "Place Order"
        Me.btnPlaceOrder.UseVisualStyleBackColor = True
        '
        'BtnCalculate
        '
        Me.BtnCalculate.Location = New System.Drawing.Point(143, 280)
        Me.BtnCalculate.Name = "BtnCalculate"
        Me.BtnCalculate.Size = New System.Drawing.Size(75, 23)
        Me.BtnCalculate.TabIndex = 11
        Me.BtnCalculate.Text = "Calculate"
        Me.BtnCalculate.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.BtnCalculate)
        Me.Controls.Add(Me.btnPlaceOrder)
        Me.Controls.Add(Me.chkDiscount)
        Me.Controls.Add(Me.nmcQuantity)
        Me.Controls.Add(Me.cmbBeverage)
        Me.Controls.Add(Me.txtCustomersName)
        Me.Controls.Add(Me.txtFinalTotal)
        Me.Controls.Add(Me.lblDiscount)
        Me.Controls.Add(Me.txtSubtotal)
        Me.Controls.Add(Me.nudQuantity)
        Me.Controls.Add(Me.lblSelectBeverage)
        Me.Controls.Add(Me.lblCustomerName)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.nmcQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblCustomerName As Label
    Friend WithEvents lblSelectBeverage As Label
    Friend WithEvents nudQuantity As Label
    Friend WithEvents txtSubtotal As Label
    Friend WithEvents lblDiscount As Label
    Friend WithEvents txtFinalTotal As Label
    Friend WithEvents txtCustomersName As TextBox
    Friend WithEvents cmbBeverage As ComboBox
    Friend WithEvents nmcQuantity As NumericUpDown
    Friend WithEvents chkDiscount As CheckBox
    Friend WithEvents btnPlaceOrder As Button
    Friend WithEvents BtnCalculate As Button
End Class
