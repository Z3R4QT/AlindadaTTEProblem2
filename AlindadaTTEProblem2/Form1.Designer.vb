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
        Me.txtTrack = New System.Windows.Forms.TextBox()
        Me.txtArtist = New System.Windows.Forms.TextBox()
        Me.cmbGenre = New System.Windows.Forms.ComboBox()
        Me.txtDuration = New System.Windows.Forms.TextBox()
        Me.btnTrack = New System.Windows.Forms.Button()
        Me.btnUpdateTrack = New System.Windows.Forms.Button()
        Me.bntDeleteTrack = New System.Windows.Forms.Button()
        Me.btnLoadTrack = New System.Windows.Forms.Button()
        Me.dgvTracks = New System.Windows.Forms.DataGridView()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.dgvTracks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtTrack
        '
        Me.txtTrack.Location = New System.Drawing.Point(45, 51)
        Me.txtTrack.Multiline = True
        Me.txtTrack.Name = "txtTrack"
        Me.txtTrack.Size = New System.Drawing.Size(154, 48)
        Me.txtTrack.TabIndex = 0
        '
        'txtArtist
        '
        Me.txtArtist.Location = New System.Drawing.Point(249, 51)
        Me.txtArtist.Multiline = True
        Me.txtArtist.Name = "txtArtist"
        Me.txtArtist.Size = New System.Drawing.Size(154, 48)
        Me.txtArtist.TabIndex = 1
        '
        'cmbGenre
        '
        Me.cmbGenre.FormattingEnabled = True
        Me.cmbGenre.Items.AddRange(New Object() {"Pop", "Rock", "Jazz", "Hip-Hop", "Classical"})
        Me.cmbGenre.Location = New System.Drawing.Point(249, 157)
        Me.cmbGenre.Name = "cmbGenre"
        Me.cmbGenre.Size = New System.Drawing.Size(154, 21)
        Me.cmbGenre.TabIndex = 2
        '
        'txtDuration
        '
        Me.txtDuration.Location = New System.Drawing.Point(45, 157)
        Me.txtDuration.Multiline = True
        Me.txtDuration.Name = "txtDuration"
        Me.txtDuration.Size = New System.Drawing.Size(154, 48)
        Me.txtDuration.TabIndex = 3
        '
        'btnTrack
        '
        Me.btnTrack.Location = New System.Drawing.Point(45, 248)
        Me.btnTrack.Name = "btnTrack"
        Me.btnTrack.Size = New System.Drawing.Size(95, 23)
        Me.btnTrack.TabIndex = 4
        Me.btnTrack.Text = "ADD TRACK"
        Me.btnTrack.UseVisualStyleBackColor = True
        '
        'btnUpdateTrack
        '
        Me.btnUpdateTrack.Location = New System.Drawing.Point(158, 248)
        Me.btnUpdateTrack.Name = "btnUpdateTrack"
        Me.btnUpdateTrack.Size = New System.Drawing.Size(107, 23)
        Me.btnUpdateTrack.TabIndex = 5
        Me.btnUpdateTrack.Text = "UPDATE TRACK"
        Me.btnUpdateTrack.UseVisualStyleBackColor = True
        '
        'bntDeleteTrack
        '
        Me.bntDeleteTrack.Location = New System.Drawing.Point(158, 292)
        Me.bntDeleteTrack.Name = "bntDeleteTrack"
        Me.bntDeleteTrack.Size = New System.Drawing.Size(107, 23)
        Me.bntDeleteTrack.TabIndex = 6
        Me.bntDeleteTrack.Text = "DELETE TRACK"
        Me.bntDeleteTrack.UseVisualStyleBackColor = True
        '
        'btnLoadTrack
        '
        Me.btnLoadTrack.Location = New System.Drawing.Point(45, 292)
        Me.btnLoadTrack.Name = "btnLoadTrack"
        Me.btnLoadTrack.Size = New System.Drawing.Size(95, 23)
        Me.btnLoadTrack.TabIndex = 7
        Me.btnLoadTrack.Text = "LOAD TRACK"
        Me.btnLoadTrack.UseVisualStyleBackColor = True
        '
        'dgvTracks
        '
        Me.dgvTracks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTracks.Location = New System.Drawing.Point(45, 347)
        Me.dgvTracks.Name = "dgvTracks"
        Me.dgvTracks.Size = New System.Drawing.Size(490, 150)
        Me.dgvTracks.TabIndex = 8
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(271, 295)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(154, 20)
        Me.txtID.TabIndex = 9
        Me.txtID.Visible = False
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(42, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(157, 23)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "TRACK TITLE"
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(246, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(157, 23)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "ARTIST"
        '
        'Label3
        '
        Me.Label3.Location = New System.Drawing.Point(42, 131)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(157, 23)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "DURATION"
        '
        'Label4
        '
        Me.Label4.Location = New System.Drawing.Point(246, 131)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(157, 23)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "GENRE"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GrayText
        Me.ClientSize = New System.Drawing.Size(863, 545)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtID)
        Me.Controls.Add(Me.dgvTracks)
        Me.Controls.Add(Me.btnLoadTrack)
        Me.Controls.Add(Me.bntDeleteTrack)
        Me.Controls.Add(Me.btnUpdateTrack)
        Me.Controls.Add(Me.btnTrack)
        Me.Controls.Add(Me.txtDuration)
        Me.Controls.Add(Me.cmbGenre)
        Me.Controls.Add(Me.txtArtist)
        Me.Controls.Add(Me.txtTrack)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgvTracks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtTrack As TextBox
    Friend WithEvents txtArtist As TextBox
    Friend WithEvents cmbGenre As ComboBox
    Friend WithEvents txtDuration As TextBox
    Friend WithEvents btnTrack As Button
    Friend WithEvents btnUpdateTrack As Button
    Friend WithEvents bntDeleteTrack As Button
    Friend WithEvents btnLoadTrack As Button
    Friend WithEvents dgvTracks As DataGridView
    Friend WithEvents txtID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
End Class
