<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Internetplusplus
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Internetplusplus))
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.NewTabButton = New System.Windows.Forms.Button()
        Me.TabViewer = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.BackColor = System.Drawing.Color.Silver
        Me.FlowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FlowLayoutPanel1.Controls.Add(Me.NewTabButton)
        Me.FlowLayoutPanel1.Controls.Add(Me.TabViewer)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(990, 51)
        Me.FlowLayoutPanel1.TabIndex = 0
        Me.FlowLayoutPanel1.WrapContents = False
        '
        'NewTabButton
        '
        Me.NewTabButton.BackColor = System.Drawing.Color.Gainsboro
        Me.NewTabButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.NewTabButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewTabButton.Location = New System.Drawing.Point(3, 3)
        Me.NewTabButton.Name = "NewTabButton"
        Me.NewTabButton.Size = New System.Drawing.Size(43, 42)
        Me.NewTabButton.TabIndex = 0
        Me.NewTabButton.Text = "+"
        Me.NewTabButton.UseVisualStyleBackColor = False
        '
        'TabViewer
        '
        Me.TabViewer.BackColor = System.Drawing.Color.Gainsboro
        Me.TabViewer.BackgroundImage = CType(resources.GetObject("TabViewer.BackgroundImage"), System.Drawing.Image)
        Me.TabViewer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.TabViewer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.TabViewer.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabViewer.Location = New System.Drawing.Point(52, 3)
        Me.TabViewer.Name = "TabViewer"
        Me.TabViewer.Size = New System.Drawing.Size(43, 42)
        Me.TabViewer.TabIndex = 1
        Me.TabViewer.UseVisualStyleBackColor = False
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Silver
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 51)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(990, 496)
        Me.Panel1.TabIndex = 1
        '
        'Internetplusplus
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(990, 547)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.FlowLayoutPanel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Internetplusplus"
        Me.Text = "Internet++"
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents FlowLayoutPanel1 As Windows.Forms.FlowLayoutPanel
    Friend WithEvents NewTabButton As Windows.Forms.Button
    Friend WithEvents Timer1 As Windows.Forms.Timer
    Friend WithEvents Panel1 As Windows.Forms.Panel
    Friend WithEvents TabViewer As Windows.Forms.Button
End Class
