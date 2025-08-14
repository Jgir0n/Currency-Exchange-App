<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CurrencyExchangeForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.DollarsLabel = New System.Windows.Forms.Label()
        Me.CurrencyLabel = New System.Windows.Forms.Label()
        Me.DollarsTextBox = New System.Windows.Forms.TextBox()
        Me.CurrencyTextBox = New System.Windows.Forms.TextBox()
        Me.PoundsButton = New System.Windows.Forms.Button()
        Me.YuanButton = New System.Windows.Forms.Button()
        Me.CanadianButton = New System.Windows.Forms.Button()
        Me.EuroButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'DollarsLabel
        '
        Me.DollarsLabel.AutoSize = True
        Me.DollarsLabel.Location = New System.Drawing.Point(44, 98)
        Me.DollarsLabel.Name = "DollarsLabel"
        Me.DollarsLabel.Size = New System.Drawing.Size(39, 13)
        Me.DollarsLabel.TabIndex = 0
        Me.DollarsLabel.Text = "Dollars"
        '
        'CurrencyLabel
        '
        Me.CurrencyLabel.AutoSize = True
        Me.CurrencyLabel.Location = New System.Drawing.Point(47, 162)
        Me.CurrencyLabel.Name = "CurrencyLabel"
        Me.CurrencyLabel.Size = New System.Drawing.Size(49, 13)
        Me.CurrencyLabel.TabIndex = 1
        Me.CurrencyLabel.Text = "Currency"
        '
        'DollarsTextBox
        '
        Me.DollarsTextBox.Location = New System.Drawing.Point(228, 90)
        Me.DollarsTextBox.Name = "DollarsTextBox"
        Me.DollarsTextBox.Size = New System.Drawing.Size(100, 20)
        Me.DollarsTextBox.TabIndex = 2
        '
        'CurrencyTextBox
        '
        Me.CurrencyTextBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.CurrencyTextBox.Location = New System.Drawing.Point(228, 154)
        Me.CurrencyTextBox.Name = "CurrencyTextBox"
        Me.CurrencyTextBox.Size = New System.Drawing.Size(100, 20)
        Me.CurrencyTextBox.TabIndex = 3
        '
        'PoundsButton
        '
        Me.PoundsButton.Location = New System.Drawing.Point(47, 232)
        Me.PoundsButton.Name = "PoundsButton"
        Me.PoundsButton.Size = New System.Drawing.Size(75, 23)
        Me.PoundsButton.TabIndex = 4
        Me.PoundsButton.Text = "Pounds"
        Me.PoundsButton.UseVisualStyleBackColor = True
        '
        'YuanButton
        '
        Me.YuanButton.Location = New System.Drawing.Point(228, 232)
        Me.YuanButton.Name = "YuanButton"
        Me.YuanButton.Size = New System.Drawing.Size(75, 23)
        Me.YuanButton.TabIndex = 5
        Me.YuanButton.Text = "Yuan"
        Me.YuanButton.UseVisualStyleBackColor = True
        '
        'CanadianButton
        '
        Me.CanadianButton.Location = New System.Drawing.Point(228, 296)
        Me.CanadianButton.Name = "CanadianButton"
        Me.CanadianButton.Size = New System.Drawing.Size(75, 23)
        Me.CanadianButton.TabIndex = 6
        Me.CanadianButton.Text = "Canadian"
        Me.CanadianButton.UseVisualStyleBackColor = True
        '
        'EuroButton
        '
        Me.EuroButton.Location = New System.Drawing.Point(47, 296)
        Me.EuroButton.Name = "EuroButton"
        Me.EuroButton.Size = New System.Drawing.Size(75, 23)
        Me.EuroButton.TabIndex = 7
        Me.EuroButton.Text = "Euro"
        Me.EuroButton.UseVisualStyleBackColor = True
        '
        'CurrencyExchangeForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(384, 365)
        Me.Controls.Add(Me.EuroButton)
        Me.Controls.Add(Me.CanadianButton)
        Me.Controls.Add(Me.YuanButton)
        Me.Controls.Add(Me.PoundsButton)
        Me.Controls.Add(Me.CurrencyTextBox)
        Me.Controls.Add(Me.DollarsTextBox)
        Me.Controls.Add(Me.CurrencyLabel)
        Me.Controls.Add(Me.DollarsLabel)
        Me.Name = "CurrencyExchangeForm"
        Me.Text = "Currency Exchange - Jhonatan Giron"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DollarsLabel As Label
    Friend WithEvents CurrencyLabel As Label
    Friend WithEvents DollarsTextBox As TextBox
    Friend WithEvents CurrencyTextBox As TextBox
    Friend WithEvents PoundsButton As Button
    Friend WithEvents YuanButton As Button
    Friend WithEvents CanadianButton As Button
    Friend WithEvents EuroButton As Button
End Class
