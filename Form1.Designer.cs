namespace CofreSenhas;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    private TableLayoutPanel rootLayout;
    private GroupBox editorGroup;
    private TableLayoutPanel editorLayout;
    private Label lblService;
    private TextBox txtService;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private FlowLayoutPanel buttonPanel;
    private Button btnSave;
    private Button btnClear;
    private Button btnDelete;
    private GroupBox listGroup;
    private TableLayoutPanel listLayout;
    private TableLayoutPanel filterLayout;
    private Label lblFilter;
    private TextBox txtFilter;
    private Button btnClearFilter;
    private Label lblResults;
    private DataGridView dgvPasswords;
    private DataGridViewTextBoxColumn colService;
    private DataGridViewTextBoxColumn colUsername;
    private DataGridViewLinkColumn colCopy;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        rootLayout = new TableLayoutPanel();
        editorGroup = new GroupBox();
        editorLayout = new TableLayoutPanel();
        lblService = new Label();
        txtService = new TextBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        buttonPanel = new FlowLayoutPanel();
        btnSave = new Button();
        btnClear = new Button();
        btnDelete = new Button();
        listGroup = new GroupBox();
        listLayout = new TableLayoutPanel();
        filterLayout = new TableLayoutPanel();
        lblFilter = new Label();
        txtFilter = new TextBox();
        btnClearFilter = new Button();
        lblResults = new Label();
        dgvPasswords = new DataGridView();
        colService = new DataGridViewTextBoxColumn();
        colUsername = new DataGridViewTextBoxColumn();
        colCopy = new DataGridViewLinkColumn();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        rootLayout.SuspendLayout();
        editorGroup.SuspendLayout();
        editorLayout.SuspendLayout();
        buttonPanel.SuspendLayout();
        listGroup.SuspendLayout();
        listLayout.SuspendLayout();
        filterLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPasswords).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(editorGroup, 0, 0);
        rootLayout.Controls.Add(listGroup, 0, 1);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(16, 16, 16, 12);
        rootLayout.RowCount = 2;
        rootLayout.RowStyles.Add(new RowStyle());
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(884, 561);
        rootLayout.TabIndex = 0;
        // 
        // editorGroup
        // 
        editorGroup.Controls.Add(editorLayout);
        editorGroup.Dock = DockStyle.Fill;
        editorGroup.Location = new Point(19, 19);
        editorGroup.Margin = new Padding(3, 3, 3, 12);
        editorGroup.Name = "editorGroup";
        editorGroup.Padding = new Padding(14, 12, 14, 14);
        editorGroup.Size = new Size(846, 164);
        editorGroup.TabIndex = 0;
        editorGroup.TabStop = false;
        editorGroup.Text = "Cadastro";
        // 
        // editorLayout
        // 
        editorLayout.ColumnCount = 4;
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        editorLayout.Controls.Add(lblService, 0, 0);
        editorLayout.Controls.Add(txtService, 1, 0);
        editorLayout.Controls.Add(lblUsername, 2, 0);
        editorLayout.Controls.Add(txtUsername, 3, 0);
        editorLayout.Controls.Add(lblPassword, 0, 1);
        editorLayout.Controls.Add(txtPassword, 1, 1);
        editorLayout.Controls.Add(buttonPanel, 0, 2);
        editorLayout.Dock = DockStyle.Fill;
        editorLayout.Location = new Point(14, 28);
        editorLayout.Name = "editorLayout";
        editorLayout.Padding = new Padding(0, 2, 0, 0);
        editorLayout.RowCount = 3;
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        editorLayout.Size = new Size(818, 122);
        editorLayout.TabIndex = 0;
        editorLayout.SetColumnSpan(txtPassword, 3);
        editorLayout.SetColumnSpan(buttonPanel, 4);
        // 
        // lblService
        // 
        lblService.Anchor = AnchorStyles.Left;
        lblService.AutoSize = true;
        lblService.Location = new Point(3, 10);
        lblService.Margin = new Padding(3, 0, 10, 0);
        lblService.Name = "lblService";
        lblService.Size = new Size(57, 25);
        lblService.TabIndex = 0;
        lblService.Text = "Servico";
        // 
        // txtService
        // 
        txtService.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtService.Location = new Point(73, 5);
        txtService.Margin = new Padding(3, 3, 12, 3);
        txtService.Name = "txtService";
        txtService.Size = new Size(331, 31);
        txtService.TabIndex = 1;
        // 
        // lblUsername
        // 
        lblUsername.Anchor = AnchorStyles.Left;
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(416, 10);
        lblUsername.Margin = new Padding(0, 0, 10, 0);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(61, 25);
        lblUsername.TabIndex = 2;
        lblUsername.Text = "Usuario";
        // 
        // txtUsername
        // 
        txtUsername.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtUsername.Location = new Point(486, 5);
        txtUsername.Margin = new Padding(0, 3, 3, 3);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(329, 31);
        txtUsername.TabIndex = 3;
        // 
        // lblPassword
        // 
        lblPassword.Anchor = AnchorStyles.Left;
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(3, 52);
        lblPassword.Margin = new Padding(3, 0, 10, 0);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(56, 25);
        lblPassword.TabIndex = 4;
        lblPassword.Text = "Senha";
        // 
        // txtPassword
        // 
        txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPassword.Location = new Point(73, 47);
        txtPassword.Margin = new Padding(3, 5, 3, 3);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(742, 31);
        txtPassword.TabIndex = 5;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // buttonPanel
        // 
        buttonPanel.AutoSize = true;
        buttonPanel.Controls.Add(btnSave);
        buttonPanel.Controls.Add(btnClear);
        buttonPanel.Controls.Add(btnDelete);
        buttonPanel.Dock = DockStyle.Fill;
        buttonPanel.Location = new Point(3, 87);
        buttonPanel.Margin = new Padding(3, 5, 3, 0);
        buttonPanel.Name = "buttonPanel";
        buttonPanel.Padding = new Padding(0, 4, 0, 0);
        buttonPanel.Size = new Size(812, 46);
        buttonPanel.TabIndex = 6;
        buttonPanel.WrapContents = false;
        // 
        // btnSave
        // 
        btnSave.AutoSize = true;
        btnSave.Location = new Point(3, 3);
        btnSave.Margin = new Padding(3, 3, 10, 3);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(121, 35);
        btnSave.TabIndex = 0;
        btnSave.Text = "Salvar";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        // 
        // btnClear
        // 
        btnClear.AutoSize = true;
        btnClear.Location = new Point(137, 3);
        btnClear.Margin = new Padding(3, 3, 10, 3);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(121, 35);
        btnClear.TabIndex = 1;
        btnClear.Text = "Limpar";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        // 
        // btnDelete
        // 
        btnDelete.AutoSize = true;
        btnDelete.Location = new Point(271, 3);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(121, 35);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Excluir";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // listGroup
        // 
        listGroup.Controls.Add(listLayout);
        listGroup.Dock = DockStyle.Fill;
        listGroup.Location = new Point(19, 198);
        listGroup.Name = "listGroup";
        listGroup.Padding = new Padding(14, 12, 14, 14);
        listGroup.Size = new Size(846, 351);
        listGroup.TabIndex = 1;
        listGroup.TabStop = false;
        listGroup.Text = "Senhas salvas";
        // 
        // listLayout
        // 
        listLayout.ColumnCount = 1;
        listLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        listLayout.Controls.Add(filterLayout, 0, 0);
        listLayout.Controls.Add(dgvPasswords, 0, 1);
        listLayout.Dock = DockStyle.Fill;
        listLayout.Location = new Point(14, 28);
        listLayout.Name = "listLayout";
        listLayout.RowCount = 2;
        listLayout.RowStyles.Add(new RowStyle());
        listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        listLayout.Size = new Size(818, 309);
        listLayout.TabIndex = 0;
        // 
        // filterLayout
        // 
        filterLayout.ColumnCount = 4;
        filterLayout.ColumnStyles.Add(new ColumnStyle());
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterLayout.ColumnStyles.Add(new ColumnStyle());
        filterLayout.ColumnStyles.Add(new ColumnStyle());
        filterLayout.Controls.Add(lblFilter, 0, 0);
        filterLayout.Controls.Add(txtFilter, 1, 0);
        filterLayout.Controls.Add(btnClearFilter, 2, 0);
        filterLayout.Controls.Add(lblResults, 3, 0);
        filterLayout.Dock = DockStyle.Top;
        filterLayout.Location = new Point(0, 0);
        filterLayout.Margin = new Padding(0, 0, 0, 10);
        filterLayout.Name = "filterLayout";
        filterLayout.RowCount = 1;
        filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        filterLayout.Size = new Size(818, 40);
        filterLayout.TabIndex = 0;
        // 
        // lblFilter
        // 
        lblFilter.Anchor = AnchorStyles.Left;
        lblFilter.AutoSize = true;
        lblFilter.Location = new Point(3, 7);
        lblFilter.Margin = new Padding(3, 0, 10, 0);
        lblFilter.Name = "lblFilter";
        lblFilter.Size = new Size(46, 25);
        lblFilter.TabIndex = 0;
        lblFilter.Text = "Filtro";
        // 
        // txtFilter
        // 
        txtFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtFilter.Location = new Point(62, 4);
        txtFilter.Margin = new Padding(0, 3, 10, 3);
        txtFilter.Name = "txtFilter";
        txtFilter.PlaceholderText = "Buscar por servico ou usuario";
        txtFilter.Size = new Size(610, 31);
        txtFilter.TabIndex = 1;
        txtFilter.TextChanged += txtFilter_TextChanged;
        // 
        // btnClearFilter
        // 
        btnClearFilter.AutoSize = true;
        btnClearFilter.Location = new Point(685, 3);
        btnClearFilter.Margin = new Padding(3, 3, 10, 3);
        btnClearFilter.Name = "btnClearFilter";
        btnClearFilter.Size = new Size(100, 34);
        btnClearFilter.TabIndex = 2;
        btnClearFilter.Text = "Limpar";
        btnClearFilter.UseVisualStyleBackColor = true;
        btnClearFilter.Click += btnClearFilter_Click;
        // 
        // lblResults
        // 
        lblResults.Anchor = AnchorStyles.Left;
        lblResults.AutoSize = true;
        lblResults.Location = new Point(798, 7);
        lblResults.Name = "lblResults";
        lblResults.Size = new Size(17, 25);
        lblResults.TabIndex = 3;
        lblResults.Text = "0";
        // 
        // dgvPasswords
        // 
        dgvPasswords.AllowUserToAddRows = false;
        dgvPasswords.AllowUserToDeleteRows = false;
        dgvPasswords.AllowUserToResizeRows = false;
        dgvPasswords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPasswords.BackgroundColor = SystemColors.Window;
        dgvPasswords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPasswords.Columns.AddRange(new DataGridViewColumn[] { colService, colUsername, colCopy });
        dgvPasswords.Dock = DockStyle.Fill;
        dgvPasswords.Location = new Point(3, 43);
        dgvPasswords.Margin = new Padding(3, 3, 3, 0);
        dgvPasswords.MultiSelect = false;
        dgvPasswords.Name = "dgvPasswords";
        dgvPasswords.ReadOnly = true;
        dgvPasswords.RowHeadersVisible = false;
        dgvPasswords.RowTemplate.Height = 33;
        dgvPasswords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPasswords.Size = new Size(812, 266);
        dgvPasswords.TabIndex = 1;
        dgvPasswords.CellClick += dgvPasswords_CellClick;
        dgvPasswords.CellContentClick += dgvPasswords_CellContentClick;
        // 
        // colService
        // 
        colService.HeaderText = "Servico";
        colService.MinimumWidth = 120;
        colService.Name = "colService";
        colService.ReadOnly = true;
        colService.FillWeight = 36F;
        // 
        // colUsername
        // 
        colUsername.HeaderText = "Usuario";
        colUsername.MinimumWidth = 120;
        colUsername.Name = "colUsername";
        colUsername.ReadOnly = true;
        colUsername.FillWeight = 36F;
        // 
        // colCopy
        // 
        colCopy.ActiveLinkColor = Color.MidnightBlue;
        colCopy.HeaderText = "Senha";
        colCopy.LinkBehavior = LinkBehavior.HoverUnderline;
        colCopy.LinkColor = Color.RoyalBlue;
        colCopy.MinimumWidth = 120;
        colCopy.Name = "colCopy";
        colCopy.ReadOnly = true;
        colCopy.FillWeight = 28F;
        colCopy.TrackVisitedState = false;
        colCopy.VisitedLinkColor = Color.RoyalBlue;
        // 
        // statusStrip
        // 
        statusStrip.ImageScalingSize = new Size(24, 24);
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
        statusStrip.Location = new Point(0, 561);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(884, 32);
        statusStrip.TabIndex = 1;
        // 
        // lblStatus
        // 
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(148, 25);
        lblStatus.Text = "Pronto para usar.";
        // 
        // Form1
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(884, 593);
        Controls.Add(rootLayout);
        Controls.Add(statusStrip);
        MinimumSize = new Size(900, 640);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Cofre de Senhas";
        rootLayout.ResumeLayout(false);
        editorGroup.ResumeLayout(false);
        editorLayout.ResumeLayout(false);
        editorLayout.PerformLayout();
        buttonPanel.ResumeLayout(false);
        buttonPanel.PerformLayout();
        listGroup.ResumeLayout(false);
        listLayout.ResumeLayout(false);
        filterLayout.ResumeLayout(false);
        filterLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPasswords).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
