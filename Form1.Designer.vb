<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        tlpMain = New TableLayoutPanel()
        tlpInner = New TableLayoutPanel()
        TableLayoutPanel5 = New TableLayoutPanel()
        TableLayoutPanel8 = New TableLayoutPanel()
        pnlActionItemsB = New Panel()
        tlpActionItemsB = New TableLayoutPanel()
        TableLayoutPanel10 = New TableLayoutPanel()
        pnlTeamEngaged = New Panel()
        tlpTeamEngaged = New TableLayoutPanel()
        TableLayoutPanel11 = New TableLayoutPanel()
        TableLayoutPanel12 = New TableLayoutPanel()
        btnChangeScrubAdd = New Button()
        btnChangeScrubEdit = New Button()
        lblChangeScrub = New Label()
        TableLayoutPanel9 = New TableLayoutPanel()
        btnExport = New Button()
        btnOpen = New Button()
        btnAddActionItem = New Button()
        btnTeamEngaged = New Button()
        TableLayoutPanel1 = New TableLayoutPanel()
        picboxPrio = New TableLayoutPanel()
        lblMIState = New Label()
        lblPrio = New Label()
        pbPrio = New PictureBox()
        picboxMIState = New PictureBox()
        TableLayoutPanel7 = New TableLayoutPanel()
        tbStartTime = New TextBox()
        lblStartTime = New Label()
        tbDesc = New TextBox()
        tbINC = New TextBox()
        TableLayoutPanel2 = New TableLayoutPanel()
        TableLayoutPanel3 = New TableLayoutPanel()
        lblBusinessImpact = New Label()
        lblFindings = New Label()
        pnlFindings = New Panel()
        tlpFindings = New TableLayoutPanel()
        rtbBusinessImpact = New RichTextBox()
        TableLayoutPanel6 = New TableLayoutPanel()
        btnClear = New Button()
        btnFindings = New Button()
        btnBusinessImpact = New Button()
        btnPromoted = New Button()
        btnPrio = New Button()
        TableLayoutPanel4 = New TableLayoutPanel()
        lblCCEngagementDurationTimer = New Label()
        lblIssueDurationTimer = New Label()
        lblIssueDuration = New Label()
        tbTechLead = New TextBox()
        tbLogisticsLead = New TextBox()
        tbCommsLead = New TextBox()
        tbCommander = New TextBox()
        lblCommsLead = New Label()
        lblLogisticsLead = New Label()
        lblTechnicalLead = New Label()
        lblCCEngagementDuration = New Label()
        lblCommander = New Label()
        Timer1 = New Timer(components)
        tmrIssueDuration = New Timer(components)
        tlpMain.SuspendLayout()
        tlpInner.SuspendLayout()
        TableLayoutPanel5.SuspendLayout()
        TableLayoutPanel8.SuspendLayout()
        pnlActionItemsB.SuspendLayout()
        TableLayoutPanel10.SuspendLayout()
        pnlTeamEngaged.SuspendLayout()
        TableLayoutPanel11.SuspendLayout()
        TableLayoutPanel12.SuspendLayout()
        TableLayoutPanel9.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        picboxPrio.SuspendLayout()
        CType(pbPrio, ComponentModel.ISupportInitialize).BeginInit()
        CType(picboxMIState, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel7.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        pnlFindings.SuspendLayout()
        TableLayoutPanel6.SuspendLayout()
        TableLayoutPanel4.SuspendLayout()
        SuspendLayout()
        ' 
        ' tlpMain
        ' 
        tlpMain.ColumnCount = 1
        tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.5291023F))
        tlpMain.Controls.Add(tlpInner, 0, 0)
        tlpMain.Dock = DockStyle.Fill
        tlpMain.Location = New Point(0, 0)
        tlpMain.Margin = New Padding(3, 4, 3, 4)
        tlpMain.Name = "tlpMain"
        tlpMain.RowCount = 1
        tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tlpMain.Size = New Size(1429, 988)
        tlpMain.TabIndex = 1
        ' 
        ' tlpInner
        ' 
        tlpInner.ColumnCount = 2
        tlpInner.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpInner.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpInner.Controls.Add(TableLayoutPanel5, 1, 1)
        tlpInner.Controls.Add(TableLayoutPanel1, 0, 0)
        tlpInner.Controls.Add(TableLayoutPanel2, 0, 1)
        tlpInner.Controls.Add(TableLayoutPanel4, 1, 0)
        tlpInner.Dock = DockStyle.Fill
        tlpInner.Location = New Point(3, 4)
        tlpInner.Margin = New Padding(3, 4, 3, 4)
        tlpInner.Name = "tlpInner"
        tlpInner.RowCount = 2
        tlpInner.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        tlpInner.RowStyles.Add(New RowStyle(SizeType.Percent, 75.0F))
        tlpInner.Size = New Size(1423, 980)
        tlpInner.TabIndex = 0
        ' 
        ' TableLayoutPanel5
        ' 
        TableLayoutPanel5.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        TableLayoutPanel5.ColumnCount = 1
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel5.Controls.Add(TableLayoutPanel8, 0, 0)
        TableLayoutPanel5.Controls.Add(TableLayoutPanel9, 0, 1)
        TableLayoutPanel5.Dock = DockStyle.Fill
        TableLayoutPanel5.Location = New Point(714, 249)
        TableLayoutPanel5.Margin = New Padding(3, 4, 3, 4)
        TableLayoutPanel5.Name = "TableLayoutPanel5"
        TableLayoutPanel5.RowCount = 2
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Absolute, 53.0F))
        TableLayoutPanel5.Size = New Size(706, 727)
        TableLayoutPanel5.TabIndex = 3
        ' 
        ' TableLayoutPanel8
        ' 
        TableLayoutPanel8.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        TableLayoutPanel8.ColumnCount = 1
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel8.Controls.Add(pnlActionItemsB, 0, 0)
        TableLayoutPanel8.Controls.Add(TableLayoutPanel10, 0, 1)
        TableLayoutPanel8.Dock = DockStyle.Fill
        TableLayoutPanel8.Location = New Point(4, 5)
        TableLayoutPanel8.Margin = New Padding(3, 4, 3, 4)
        TableLayoutPanel8.Name = "TableLayoutPanel8"
        TableLayoutPanel8.RowCount = 2
        TableLayoutPanel8.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel8.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel8.Size = New Size(698, 663)
        TableLayoutPanel8.TabIndex = 0
        ' 
        ' pnlActionItemsB
        ' 
        pnlActionItemsB.AutoScroll = True
        pnlActionItemsB.BackgroundImage = My.Resources.Resources.bg_texture
        pnlActionItemsB.Controls.Add(tlpActionItemsB)
        pnlActionItemsB.Dock = DockStyle.Fill
        pnlActionItemsB.Location = New Point(4, 5)
        pnlActionItemsB.Margin = New Padding(3, 4, 3, 4)
        pnlActionItemsB.Name = "pnlActionItemsB"
        pnlActionItemsB.Size = New Size(690, 322)
        pnlActionItemsB.TabIndex = 19
        ' 
        ' tlpActionItemsB
        ' 
        tlpActionItemsB.AutoSize = True
        tlpActionItemsB.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpActionItemsB.ColumnCount = 5
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 169.0F))
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 133.0F))
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 103.0F))
        tlpActionItemsB.Dock = DockStyle.Top
        tlpActionItemsB.Location = New Point(0, 0)
        tlpActionItemsB.Margin = New Padding(3, 4, 3, 4)
        tlpActionItemsB.Name = "tlpActionItemsB"
        tlpActionItemsB.RowCount = 1
        tlpActionItemsB.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tlpActionItemsB.Size = New Size(690, 0)
        tlpActionItemsB.TabIndex = 0
        ' 
        ' TableLayoutPanel10
        ' 
        TableLayoutPanel10.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        TableLayoutPanel10.ColumnCount = 2
        TableLayoutPanel10.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60.0F))
        TableLayoutPanel10.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.0F))
        TableLayoutPanel10.Controls.Add(pnlTeamEngaged, 0, 0)
        TableLayoutPanel10.Controls.Add(TableLayoutPanel11, 1, 0)
        TableLayoutPanel10.Dock = DockStyle.Fill
        TableLayoutPanel10.Location = New Point(4, 336)
        TableLayoutPanel10.Margin = New Padding(3, 4, 3, 4)
        TableLayoutPanel10.Name = "TableLayoutPanel10"
        TableLayoutPanel10.RowCount = 1
        TableLayoutPanel10.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel10.Size = New Size(690, 322)
        TableLayoutPanel10.TabIndex = 20
        ' 
        ' pnlTeamEngaged
        ' 
        pnlTeamEngaged.AutoScroll = True
        pnlTeamEngaged.BackgroundImage = My.Resources.Resources.bg_texture
        pnlTeamEngaged.Controls.Add(tlpTeamEngaged)
        pnlTeamEngaged.Dock = DockStyle.Fill
        pnlTeamEngaged.Location = New Point(4, 5)
        pnlTeamEngaged.Margin = New Padding(3, 4, 3, 4)
        pnlTeamEngaged.Name = "pnlTeamEngaged"
        pnlTeamEngaged.Size = New Size(406, 312)
        pnlTeamEngaged.TabIndex = 0
        ' 
        ' tlpTeamEngaged
        ' 
        tlpTeamEngaged.AutoSize = True
        tlpTeamEngaged.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpTeamEngaged.ColumnCount = 2
        tlpTeamEngaged.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpTeamEngaged.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpTeamEngaged.Dock = DockStyle.Top
        tlpTeamEngaged.Location = New Point(0, 0)
        tlpTeamEngaged.Margin = New Padding(3, 4, 3, 4)
        tlpTeamEngaged.Name = "tlpTeamEngaged"
        tlpTeamEngaged.RowCount = 1
        tlpTeamEngaged.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tlpTeamEngaged.Size = New Size(406, 0)
        tlpTeamEngaged.TabIndex = 0
        ' 
        ' TableLayoutPanel11
        ' 
        TableLayoutPanel11.BackgroundImage = My.Resources.Resources.bg_texture
        TableLayoutPanel11.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        TableLayoutPanel11.ColumnCount = 1
        TableLayoutPanel11.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel11.Controls.Add(TableLayoutPanel12, 0, 2)
        TableLayoutPanel11.Controls.Add(lblChangeScrub, 0, 0)
        TableLayoutPanel11.Dock = DockStyle.Fill
        TableLayoutPanel11.Location = New Point(417, 4)
        TableLayoutPanel11.Name = "TableLayoutPanel11"
        TableLayoutPanel11.RowCount = 3
        TableLayoutPanel11.RowStyles.Add(New RowStyle(SizeType.Percent, 15.0F))
        TableLayoutPanel11.RowStyles.Add(New RowStyle(SizeType.Percent, 70.0F))
        TableLayoutPanel11.RowStyles.Add(New RowStyle(SizeType.Percent, 15.0F))
        TableLayoutPanel11.Size = New Size(269, 314)
        TableLayoutPanel11.TabIndex = 1
        ' 
        ' TableLayoutPanel12
        ' 
        TableLayoutPanel12.ColumnCount = 2
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel12.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel12.Controls.Add(btnChangeScrubAdd, 0, 0)
        TableLayoutPanel12.Controls.Add(btnChangeScrubEdit, 1, 0)
        TableLayoutPanel12.Dock = DockStyle.Fill
        TableLayoutPanel12.Location = New Point(4, 269)
        TableLayoutPanel12.Name = "TableLayoutPanel12"
        TableLayoutPanel12.RowCount = 1
        TableLayoutPanel12.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel12.Size = New Size(261, 41)
        TableLayoutPanel12.TabIndex = 0
        ' 
        ' btnChangeScrubAdd
        ' 
        btnChangeScrubAdd.Anchor = AnchorStyles.None
        btnChangeScrubAdd.Location = New Point(18, 6)
        btnChangeScrubAdd.Name = "btnChangeScrubAdd"
        btnChangeScrubAdd.Size = New Size(94, 29)
        btnChangeScrubAdd.TabIndex = 0
        btnChangeScrubAdd.Text = "Add"
        btnChangeScrubAdd.UseVisualStyleBackColor = True
        ' 
        ' btnChangeScrubEdit
        ' 
        btnChangeScrubEdit.Anchor = AnchorStyles.None
        btnChangeScrubEdit.Location = New Point(148, 6)
        btnChangeScrubEdit.Name = "btnChangeScrubEdit"
        btnChangeScrubEdit.Size = New Size(94, 29)
        btnChangeScrubEdit.TabIndex = 1
        btnChangeScrubEdit.Text = "Edit"
        btnChangeScrubEdit.UseVisualStyleBackColor = True
        ' 
        ' lblChangeScrub
        ' 
        lblChangeScrub.Anchor = AnchorStyles.None
        lblChangeScrub.AutoSize = True
        lblChangeScrub.Location = New Point(84, 14)
        lblChangeScrub.Name = "lblChangeScrub"
        lblChangeScrub.Size = New Size(100, 20)
        lblChangeScrub.TabIndex = 1
        lblChangeScrub.Text = "Change Scrub"
        ' 
        ' TableLayoutPanel9
        ' 
        TableLayoutPanel9.ColumnCount = 4
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel9.Controls.Add(btnExport, 1, 0)
        TableLayoutPanel9.Controls.Add(btnOpen, 0, 0)
        TableLayoutPanel9.Controls.Add(btnAddActionItem, 3, 0)
        TableLayoutPanel9.Controls.Add(btnTeamEngaged, 2, 0)
        TableLayoutPanel9.Dock = DockStyle.Fill
        TableLayoutPanel9.Location = New Point(4, 677)
        TableLayoutPanel9.Margin = New Padding(3, 4, 3, 4)
        TableLayoutPanel9.Name = "TableLayoutPanel9"
        TableLayoutPanel9.RowCount = 1
        TableLayoutPanel9.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel9.Size = New Size(698, 45)
        TableLayoutPanel9.TabIndex = 1
        ' 
        ' btnExport
        ' 
        btnExport.Anchor = AnchorStyles.None
        btnExport.Location = New Point(198, 7)
        btnExport.Margin = New Padding(3, 4, 3, 4)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(125, 31)
        btnExport.TabIndex = 5
        btnExport.Text = "Export"
        btnExport.UseVisualStyleBackColor = True
        ' 
        ' btnOpen
        ' 
        btnOpen.Anchor = AnchorStyles.None
        btnOpen.Location = New Point(24, 7)
        btnOpen.Margin = New Padding(3, 4, 3, 4)
        btnOpen.Name = "btnOpen"
        btnOpen.Size = New Size(125, 31)
        btnOpen.TabIndex = 4
        btnOpen.Text = "Open/Load"
        btnOpen.UseVisualStyleBackColor = True
        ' 
        ' btnAddActionItem
        ' 
        btnAddActionItem.Anchor = AnchorStyles.None
        btnAddActionItem.Location = New Point(541, 7)
        btnAddActionItem.Margin = New Padding(3, 4, 3, 4)
        btnAddActionItem.Name = "btnAddActionItem"
        btnAddActionItem.Size = New Size(138, 31)
        btnAddActionItem.TabIndex = 3
        btnAddActionItem.Text = "Add Action Item"
        btnAddActionItem.UseVisualStyleBackColor = True
        ' 
        ' btnTeamEngaged
        ' 
        btnTeamEngaged.Anchor = AnchorStyles.None
        btnTeamEngaged.Location = New Point(372, 7)
        btnTeamEngaged.Margin = New Padding(3, 4, 3, 4)
        btnTeamEngaged.Name = "btnTeamEngaged"
        btnTeamEngaged.Size = New Size(125, 31)
        btnTeamEngaged.TabIndex = 2
        btnTeamEngaged.Text = "Team Engaged"
        btnTeamEngaged.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0324669F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 44.9675331F))
        TableLayoutPanel1.Controls.Add(picboxPrio, 1, 0)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel7, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(3, 4)
        TableLayoutPanel1.Margin = New Padding(3, 4, 3, 4)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 49.1525421F))
        TableLayoutPanel1.Size = New Size(705, 237)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' picboxPrio
        ' 
        picboxPrio.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        picboxPrio.ColumnCount = 2
        picboxPrio.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        picboxPrio.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        picboxPrio.Controls.Add(lblMIState, 1, 0)
        picboxPrio.Controls.Add(lblPrio, 0, 0)
        picboxPrio.Controls.Add(pbPrio, 0, 1)
        picboxPrio.Controls.Add(picboxMIState, 1, 1)
        picboxPrio.Dock = DockStyle.Fill
        picboxPrio.Location = New Point(391, 5)
        picboxPrio.Margin = New Padding(3, 4, 3, 4)
        picboxPrio.Name = "picboxPrio"
        picboxPrio.RowCount = 2
        picboxPrio.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        picboxPrio.RowStyles.Add(New RowStyle(SizeType.Percent, 75.0F))
        picboxPrio.Size = New Size(310, 227)
        picboxPrio.TabIndex = 0
        ' 
        ' lblMIState
        ' 
        lblMIState.Anchor = AnchorStyles.None
        lblMIState.AutoSize = True
        lblMIState.Location = New Point(198, 19)
        lblMIState.Name = "lblMIState"
        lblMIState.Size = New Size(67, 20)
        lblMIState.TabIndex = 18
        lblMIState.Text = "MI State:"
        ' 
        ' lblPrio
        ' 
        lblPrio.Anchor = AnchorStyles.None
        lblPrio.AutoSize = True
        lblPrio.Location = New Point(48, 19)
        lblPrio.Name = "lblPrio"
        lblPrio.Size = New Size(59, 20)
        lblPrio.TabIndex = 17
        lblPrio.Text = "Priority:"
        ' 
        ' pbPrio
        ' 
        pbPrio.Dock = DockStyle.Fill
        pbPrio.Image = My.Resources.Resources.icon_P2
        pbPrio.Location = New Point(4, 62)
        pbPrio.Margin = New Padding(3, 4, 3, 4)
        pbPrio.Name = "pbPrio"
        pbPrio.Size = New Size(147, 160)
        pbPrio.SizeMode = PictureBoxSizeMode.StretchImage
        pbPrio.TabIndex = 0
        pbPrio.TabStop = False
        ' 
        ' picboxMIState
        ' 
        picboxMIState.Dock = DockStyle.Fill
        picboxMIState.Image = My.Resources.Resources.Non_MI
        picboxMIState.Location = New Point(158, 62)
        picboxMIState.Margin = New Padding(3, 4, 3, 4)
        picboxMIState.Name = "picboxMIState"
        picboxMIState.Size = New Size(148, 160)
        picboxMIState.SizeMode = PictureBoxSizeMode.StretchImage
        picboxMIState.TabIndex = 1
        picboxMIState.TabStop = False
        ' 
        ' TableLayoutPanel7
        ' 
        TableLayoutPanel7.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        TableLayoutPanel7.ColumnCount = 1
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel7.Controls.Add(tbStartTime, 0, 3)
        TableLayoutPanel7.Controls.Add(lblStartTime, 0, 2)
        TableLayoutPanel7.Controls.Add(tbDesc, 0, 1)
        TableLayoutPanel7.Controls.Add(tbINC, 0, 0)
        TableLayoutPanel7.Dock = DockStyle.Fill
        TableLayoutPanel7.Location = New Point(4, 5)
        TableLayoutPanel7.Margin = New Padding(3, 4, 3, 4)
        TableLayoutPanel7.Name = "TableLayoutPanel7"
        TableLayoutPanel7.RowCount = 4
        TableLayoutPanel7.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        TableLayoutPanel7.RowStyles.Add(New RowStyle(SizeType.Percent, 40.0F))
        TableLayoutPanel7.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        TableLayoutPanel7.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        TableLayoutPanel7.Size = New Size(380, 227)
        TableLayoutPanel7.TabIndex = 1
        ' 
        ' tbStartTime
        ' 
        tbStartTime.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tbStartTime.Location = New Point(4, 189)
        tbStartTime.Margin = New Padding(3, 4, 3, 4)
        tbStartTime.Name = "tbStartTime"
        tbStartTime.Size = New Size(372, 27)
        tbStartTime.TabIndex = 19
        ' 
        ' lblStartTime
        ' 
        lblStartTime.Anchor = AnchorStyles.Left
        lblStartTime.AutoSize = True
        lblStartTime.Location = New Point(4, 147)
        lblStartTime.Name = "lblStartTime"
        lblStartTime.Size = New Size(80, 20)
        lblStartTime.TabIndex = 18
        lblStartTime.Text = "Start Time:"
        ' 
        ' tbDesc
        ' 
        tbDesc.Dock = DockStyle.Fill
        tbDesc.Location = New Point(4, 50)
        tbDesc.Margin = New Padding(3, 4, 3, 4)
        tbDesc.Multiline = True
        tbDesc.Name = "tbDesc"
        tbDesc.Size = New Size(372, 80)
        tbDesc.TabIndex = 4
        tbDesc.Text = "<Desc>"
        ' 
        ' tbINC
        ' 
        tbINC.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tbINC.Location = New Point(4, 9)
        tbINC.Margin = New Padding(3, 4, 3, 4)
        tbINC.Name = "tbINC"
        tbINC.Size = New Size(372, 27)
        tbINC.TabIndex = 3
        tbINC.Text = "<INC #>"
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        TableLayoutPanel2.ColumnCount = 1
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel2.Controls.Add(TableLayoutPanel3, 0, 0)
        TableLayoutPanel2.Controls.Add(TableLayoutPanel6, 0, 1)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 249)
        TableLayoutPanel2.Margin = New Padding(3, 4, 3, 4)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 2
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Absolute, 53.0F))
        TableLayoutPanel2.Size = New Size(705, 727)
        TableLayoutPanel2.TabIndex = 1
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        TableLayoutPanel3.ColumnCount = 2
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 80.0F))
        TableLayoutPanel3.Controls.Add(lblBusinessImpact, 0, 0)
        TableLayoutPanel3.Controls.Add(lblFindings, 0, 1)
        TableLayoutPanel3.Controls.Add(pnlFindings, 1, 1)
        TableLayoutPanel3.Controls.Add(rtbBusinessImpact, 1, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(4, 5)
        TableLayoutPanel3.Margin = New Padding(3, 4, 3, 4)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 2
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 80.0F))
        TableLayoutPanel3.Size = New Size(697, 663)
        TableLayoutPanel3.TabIndex = 0
        ' 
        ' lblBusinessImpact
        ' 
        lblBusinessImpact.Anchor = AnchorStyles.None
        lblBusinessImpact.AutoSize = True
        lblBusinessImpact.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblBusinessImpact.Location = New Point(30, 44)
        lblBusinessImpact.Name = "lblBusinessImpact"
        lblBusinessImpact.Size = New Size(79, 46)
        lblBusinessImpact.TabIndex = 17
        lblBusinessImpact.Text = "Business Impact:"
        ' 
        ' lblFindings
        ' 
        lblFindings.Anchor = AnchorStyles.None
        lblFindings.AutoSize = True
        lblFindings.Font = New Font("Segoe UI Light", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFindings.Location = New Point(4, 386)
        lblFindings.Name = "lblFindings"
        lblFindings.Size = New Size(132, 23)
        lblFindings.TabIndex = 18
        lblFindings.Text = "Findings / Notes:"
        ' 
        ' pnlFindings
        ' 
        pnlFindings.AutoScroll = True
        pnlFindings.BackgroundImage = My.Resources.Resources.bg_texture
        pnlFindings.Controls.Add(tlpFindings)
        pnlFindings.Dock = DockStyle.Fill
        pnlFindings.Location = New Point(143, 138)
        pnlFindings.Margin = New Padding(3, 4, 3, 4)
        pnlFindings.Name = "pnlFindings"
        pnlFindings.Size = New Size(550, 520)
        pnlFindings.TabIndex = 19
        ' 
        ' tlpFindings
        ' 
        tlpFindings.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpFindings.BackgroundImage = My.Resources.Resources.bg_texture
        tlpFindings.ColumnCount = 2
        tlpFindings.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpFindings.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 183.0F))
        tlpFindings.Dock = DockStyle.Top
        tlpFindings.Location = New Point(0, 0)
        tlpFindings.Margin = New Padding(3, 4, 3, 4)
        tlpFindings.Name = "tlpFindings"
        tlpFindings.RowCount = 1
        tlpFindings.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpFindings.Size = New Size(550, 41)
        tlpFindings.TabIndex = 0
        ' 
        ' rtbBusinessImpact
        ' 
        rtbBusinessImpact.Dock = DockStyle.Fill
        rtbBusinessImpact.Location = New Point(143, 5)
        rtbBusinessImpact.Margin = New Padding(3, 4, 3, 4)
        rtbBusinessImpact.Name = "rtbBusinessImpact"
        rtbBusinessImpact.Size = New Size(550, 124)
        rtbBusinessImpact.TabIndex = 20
        rtbBusinessImpact.Text = ""
        ' 
        ' TableLayoutPanel6
        ' 
        TableLayoutPanel6.ColumnCount = 5
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        TableLayoutPanel6.Controls.Add(btnClear, 0, 0)
        TableLayoutPanel6.Controls.Add(btnFindings, 4, 0)
        TableLayoutPanel6.Controls.Add(btnBusinessImpact, 3, 0)
        TableLayoutPanel6.Controls.Add(btnPromoted, 2, 0)
        TableLayoutPanel6.Controls.Add(btnPrio, 1, 0)
        TableLayoutPanel6.Dock = DockStyle.Fill
        TableLayoutPanel6.Location = New Point(4, 677)
        TableLayoutPanel6.Margin = New Padding(3, 4, 3, 4)
        TableLayoutPanel6.Name = "TableLayoutPanel6"
        TableLayoutPanel6.RowCount = 1
        TableLayoutPanel6.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel6.Size = New Size(697, 45)
        TableLayoutPanel6.TabIndex = 1
        ' 
        ' btnClear
        ' 
        btnClear.Anchor = AnchorStyles.None
        btnClear.Location = New Point(26, 7)
        btnClear.Margin = New Padding(3, 4, 3, 4)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(86, 31)
        btnClear.TabIndex = 4
        btnClear.Text = "Clear/Reset"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnFindings
        ' 
        btnFindings.Anchor = AnchorStyles.None
        btnFindings.Location = New Point(573, 7)
        btnFindings.Margin = New Padding(3, 4, 3, 4)
        btnFindings.Name = "btnFindings"
        btnFindings.Size = New Size(106, 31)
        btnFindings.TabIndex = 3
        btnFindings.Text = "Add Findings"
        btnFindings.UseVisualStyleBackColor = True
        ' 
        ' btnBusinessImpact
        ' 
        btnBusinessImpact.Anchor = AnchorStyles.None
        btnBusinessImpact.Location = New Point(424, 7)
        btnBusinessImpact.Margin = New Padding(3, 4, 3, 4)
        btnBusinessImpact.Name = "btnBusinessImpact"
        btnBusinessImpact.Size = New Size(125, 31)
        btnBusinessImpact.TabIndex = 2
        btnBusinessImpact.Text = "Add/Edit Impact"
        btnBusinessImpact.UseVisualStyleBackColor = True
        ' 
        ' btnPromoted
        ' 
        btnPromoted.Anchor = AnchorStyles.None
        btnPromoted.Location = New Point(304, 7)
        btnPromoted.Margin = New Padding(3, 4, 3, 4)
        btnPromoted.Name = "btnPromoted"
        btnPromoted.Size = New Size(86, 31)
        btnPromoted.TabIndex = 1
        btnPromoted.Text = "Promoted"
        btnPromoted.UseVisualStyleBackColor = True
        ' 
        ' btnPrio
        ' 
        btnPrio.Anchor = AnchorStyles.None
        btnPrio.Location = New Point(165, 7)
        btnPrio.Margin = New Padding(3, 4, 3, 4)
        btnPrio.Name = "btnPrio"
        btnPrio.Size = New Size(86, 31)
        btnPrio.TabIndex = 0
        btnPrio.Text = "Raise to P1"
        btnPrio.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        TableLayoutPanel4.ColumnCount = 3
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel4.Controls.Add(lblCCEngagementDurationTimer, 2, 3)
        TableLayoutPanel4.Controls.Add(lblIssueDurationTimer, 2, 1)
        TableLayoutPanel4.Controls.Add(lblIssueDuration, 2, 0)
        TableLayoutPanel4.Controls.Add(tbTechLead, 1, 3)
        TableLayoutPanel4.Controls.Add(tbLogisticsLead, 1, 2)
        TableLayoutPanel4.Controls.Add(tbCommsLead, 1, 1)
        TableLayoutPanel4.Controls.Add(tbCommander, 1, 0)
        TableLayoutPanel4.Controls.Add(lblCommsLead, 0, 1)
        TableLayoutPanel4.Controls.Add(lblLogisticsLead, 0, 2)
        TableLayoutPanel4.Controls.Add(lblTechnicalLead, 0, 3)
        TableLayoutPanel4.Controls.Add(lblCCEngagementDuration, 2, 2)
        TableLayoutPanel4.Controls.Add(lblCommander, 0, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(714, 4)
        TableLayoutPanel4.Margin = New Padding(3, 4, 3, 4)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 4
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Absolute, 27.0F))
        TableLayoutPanel4.Size = New Size(706, 237)
        TableLayoutPanel4.TabIndex = 2
        ' 
        ' lblCCEngagementDurationTimer
        ' 
        lblCCEngagementDurationTimer.Anchor = AnchorStyles.None
        lblCCEngagementDurationTimer.AutoSize = True
        lblCCEngagementDurationTimer.Location = New Point(389, 197)
        lblCCEngagementDurationTimer.Name = "lblCCEngagementDurationTimer"
        lblCCEngagementDurationTimer.Size = New Size(279, 20)
        lblCCEngagementDurationTimer.TabIndex = 19
        lblCCEngagementDurationTimer.Text = "<CC Engagement Duration Placeholder>"
        ' 
        ' lblIssueDurationTimer
        ' 
        lblIssueDurationTimer.Anchor = AnchorStyles.None
        lblIssueDurationTimer.AutoSize = True
        lblIssueDurationTimer.Location = New Point(426, 79)
        lblIssueDurationTimer.Name = "lblIssueDurationTimer"
        lblIssueDurationTimer.Size = New Size(205, 20)
        lblIssueDurationTimer.TabIndex = 18
        lblIssueDurationTimer.Text = "<Issue Duration Placeholder>"
        ' 
        ' lblIssueDuration
        ' 
        lblIssueDuration.Anchor = AnchorStyles.None
        lblIssueDuration.AutoSize = True
        lblIssueDuration.Location = New Point(476, 20)
        lblIssueDuration.Name = "lblIssueDuration"
        lblIssueDuration.Size = New Size(106, 20)
        lblIssueDuration.TabIndex = 16
        lblIssueDuration.Text = "Issue Duration:"
        ' 
        ' tbTechLead
        ' 
        tbTechLead.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tbTechLead.Location = New Point(180, 193)
        tbTechLead.Margin = New Padding(3, 4, 3, 4)
        tbTechLead.Name = "tbTechLead"
        tbTechLead.Size = New Size(169, 27)
        tbTechLead.TabIndex = 11
        ' 
        ' tbLogisticsLead
        ' 
        tbLogisticsLead.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tbLogisticsLead.Location = New Point(180, 134)
        tbLogisticsLead.Margin = New Padding(3, 4, 3, 4)
        tbLogisticsLead.Name = "tbLogisticsLead"
        tbLogisticsLead.Size = New Size(169, 27)
        tbLogisticsLead.TabIndex = 8
        ' 
        ' tbCommsLead
        ' 
        tbCommsLead.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tbCommsLead.Location = New Point(180, 75)
        tbCommsLead.Margin = New Padding(3, 4, 3, 4)
        tbCommsLead.Name = "tbCommsLead"
        tbCommsLead.Size = New Size(169, 27)
        tbCommsLead.TabIndex = 5
        ' 
        ' tbCommander
        ' 
        tbCommander.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        tbCommander.Location = New Point(180, 16)
        tbCommander.Margin = New Padding(3, 4, 3, 4)
        tbCommander.Name = "tbCommander"
        tbCommander.Size = New Size(169, 27)
        tbCommander.TabIndex = 2
        ' 
        ' lblCommsLead
        ' 
        lblCommsLead.Anchor = AnchorStyles.Left
        lblCommsLead.AutoSize = True
        lblCommsLead.Location = New Point(4, 79)
        lblCommsLead.Name = "lblCommsLead"
        lblCommsLead.Size = New Size(159, 20)
        lblCommsLead.TabIndex = 13
        lblCommsLead.Text = "Communications Lead:"
        ' 
        ' lblLogisticsLead
        ' 
        lblLogisticsLead.Anchor = AnchorStyles.Left
        lblLogisticsLead.AutoSize = True
        lblLogisticsLead.Location = New Point(4, 138)
        lblLogisticsLead.Name = "lblLogisticsLead"
        lblLogisticsLead.Size = New Size(105, 20)
        lblLogisticsLead.TabIndex = 14
        lblLogisticsLead.Text = "Logistics Lead:"
        ' 
        ' lblTechnicalLead
        ' 
        lblTechnicalLead.Anchor = AnchorStyles.Left
        lblTechnicalLead.AutoSize = True
        lblTechnicalLead.Location = New Point(4, 197)
        lblTechnicalLead.Name = "lblTechnicalLead"
        lblTechnicalLead.Size = New Size(102, 20)
        lblTechnicalLead.TabIndex = 15
        lblTechnicalLead.Text = "TechnicalLead"
        ' 
        ' lblCCEngagementDuration
        ' 
        lblCCEngagementDuration.Anchor = AnchorStyles.None
        lblCCEngagementDuration.AutoSize = True
        lblCCEngagementDuration.Location = New Point(439, 138)
        lblCCEngagementDuration.Name = "lblCCEngagementDuration"
        lblCCEngagementDuration.Size = New Size(180, 20)
        lblCCEngagementDuration.TabIndex = 17
        lblCCEngagementDuration.Text = "CC Engagement Duration:"
        ' 
        ' lblCommander
        ' 
        lblCommander.Anchor = AnchorStyles.Left
        lblCommander.AutoSize = True
        lblCommander.Location = New Point(4, 20)
        lblCommander.Name = "lblCommander"
        lblCommander.Size = New Size(151, 20)
        lblCommander.TabIndex = 12
        lblCommander.Text = "Incident Commander:"
        ' 
        ' Timer1
        ' 
        ' 
        ' tmrIssueDuration
        ' 
        tmrIssueDuration.Interval = 500
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1429, 988)
        Controls.Add(tlpMain)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(3, 4, 3, 4)
        Name = "Form1"
        Text = "LiveView Console"
        tlpMain.ResumeLayout(False)
        tlpInner.ResumeLayout(False)
        TableLayoutPanel5.ResumeLayout(False)
        TableLayoutPanel8.ResumeLayout(False)
        pnlActionItemsB.ResumeLayout(False)
        pnlActionItemsB.PerformLayout()
        TableLayoutPanel10.ResumeLayout(False)
        pnlTeamEngaged.ResumeLayout(False)
        pnlTeamEngaged.PerformLayout()
        TableLayoutPanel11.ResumeLayout(False)
        TableLayoutPanel11.PerformLayout()
        TableLayoutPanel12.ResumeLayout(False)
        TableLayoutPanel9.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        picboxPrio.ResumeLayout(False)
        picboxPrio.PerformLayout()
        CType(pbPrio, ComponentModel.ISupportInitialize).EndInit()
        CType(picboxMIState, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel7.ResumeLayout(False)
        TableLayoutPanel7.PerformLayout()
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        pnlFindings.ResumeLayout(False)
        TableLayoutPanel6.ResumeLayout(False)
        TableLayoutPanel4.ResumeLayout(False)
        TableLayoutPanel4.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents tlpMain As TableLayoutPanel
    Friend WithEvents tlpInner As TableLayoutPanel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents tbTechLead As TextBox
    Friend WithEvents tbLogisticsLead As TextBox
    Friend WithEvents tbCommsLead As TextBox
    Friend WithEvents tbCommander As TextBox
    Friend WithEvents lblCommander As Label
    Friend WithEvents lblCommsLead As Label
    Friend WithEvents lblLogisticsLead As Label
    Friend WithEvents lblTechnicalLead As Label
    Friend WithEvents lblCCEngagementDurationTimer As Label
    Friend WithEvents lblIssueDurationTimer As Label
    Friend WithEvents lblIssueDuration As Label
    Friend WithEvents lblCCEngagementDuration As Label
    Friend WithEvents picboxPrio As TableLayoutPanel
    Friend WithEvents lblMIState As Label
    Friend WithEvents lblPrio As Label
    Friend WithEvents pbPrio As PictureBox
    Friend WithEvents picboxMIState As PictureBox
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents tbStartTime As TextBox
    Friend WithEvents lblStartTime As Label
    Friend WithEvents tbDesc As TextBox
    Friend WithEvents tbINC As TextBox
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents lblBusinessImpact As Label
    Friend WithEvents lblFindings As Label
    Friend WithEvents btnFindings As Button
    Friend WithEvents btnPromoted As Button
    Friend WithEvents btnPrio As Button
    Friend WithEvents btnBusinessImpact As Button
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel8 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel9 As TableLayoutPanel
    Friend WithEvents btnAddActionItem As Button
    Friend WithEvents btnTeamEngaged As Button
    Friend WithEvents pnlFindings As Panel
    Friend WithEvents tlpFindings As TableLayoutPanel
    Friend WithEvents pnlActionItemsB As Panel
    Friend WithEvents tlpActionItemsB As TableLayoutPanel
    Friend WithEvents TableLayoutPanel10 As TableLayoutPanel
    Friend WithEvents pnlTeamEngaged As Panel
    Friend WithEvents tlpTeamEngaged As TableLayoutPanel
    Friend WithEvents tmrIssueDuration As Timer
    Friend WithEvents rtbBusinessImpact As RichTextBox
    Friend WithEvents btnExport As Button
    Friend WithEvents btnOpen As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents TableLayoutPanel11 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel12 As TableLayoutPanel
    Friend WithEvents btnChangeScrubAdd As Button
    Friend WithEvents btnChangeScrubEdit As Button
    Friend WithEvents lblChangeScrub As Label

End Class
