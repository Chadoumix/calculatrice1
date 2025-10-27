<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.nbr1 = New System.Windows.Forms.TextBox()
        Me.nbr2 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.plus = New System.Windows.Forms.Button()
        Me.div = New System.Windows.Forms.Button()
        Me.prod = New System.Windows.Forms.Button()
        Me.moins = New System.Windows.Forms.Button()
        Me.res = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'nbr1
        '
        Me.nbr1.Location = New System.Drawing.Point(57, 104)
        Me.nbr1.Name = "nbr1"
        Me.nbr1.Size = New System.Drawing.Size(139, 22)
        Me.nbr1.TabIndex = 0
        '
        'nbr2
        '
        Me.nbr2.Location = New System.Drawing.Point(57, 222)
        Me.nbr2.Name = "nbr2"
        Me.nbr2.Size = New System.Drawing.Size(139, 22)
        Me.nbr2.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Coral
        Me.Label1.Location = New System.Drawing.Point(275, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(170, 36)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Calculatrice"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'plus
        '
        Me.plus.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.plus.Location = New System.Drawing.Point(502, 104)
        Me.plus.Name = "plus"
        Me.plus.Size = New System.Drawing.Size(101, 64)
        Me.plus.TabIndex = 3
        Me.plus.Text = "+"
        Me.plus.UseVisualStyleBackColor = True
        '
        'div
        '
        Me.div.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.div.Location = New System.Drawing.Point(627, 182)
        Me.div.Name = "div"
        Me.div.Size = New System.Drawing.Size(107, 62)
        Me.div.TabIndex = 5
        Me.div.Text = "/"
        Me.div.UseVisualStyleBackColor = True
        '
        'prod
        '
        Me.prod.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.prod.Location = New System.Drawing.Point(502, 182)
        Me.prod.Name = "prod"
        Me.prod.Size = New System.Drawing.Size(101, 62)
        Me.prod.TabIndex = 6
        Me.prod.Text = "*"
        Me.prod.UseVisualStyleBackColor = True
        '
        'moins
        '
        Me.moins.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.moins.Location = New System.Drawing.Point(627, 104)
        Me.moins.Name = "moins"
        Me.moins.Size = New System.Drawing.Size(107, 64)
        Me.moins.TabIndex = 7
        Me.moins.Text = "-"
        Me.moins.UseVisualStyleBackColor = True
        '
        'res
        '
        Me.res.Location = New System.Drawing.Point(165, 302)
        Me.res.Multiline = True
        Me.res.Name = "res"
        Me.res.Size = New System.Drawing.Size(438, 102)
        Me.res.TabIndex = 8
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.res)
        Me.Controls.Add(Me.moins)
        Me.Controls.Add(Me.prod)
        Me.Controls.Add(Me.div)
        Me.Controls.Add(Me.plus)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.nbr2)
        Me.Controls.Add(Me.nbr1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents nbr1 As TextBox
    Friend WithEvents nbr2 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents plus As Button
    Friend WithEvents div As Button
    Friend WithEvents prod As Button
    Friend WithEvents moins As Button
    Friend WithEvents res As TextBox
End Class
