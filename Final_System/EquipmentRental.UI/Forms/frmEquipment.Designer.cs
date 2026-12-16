namespace EquipmentRental.UI.Forms
{
    partial class frmEquipment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle eqHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle eqAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle eqDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle eqRateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle eqDepStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle eqQtyStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle eqStatusStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle catHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle catAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle catDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle catCountStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabEquipmentMain = new System.Windows.Forms.TabControl();
            this.tpEquipments = new System.Windows.Forms.TabPage();
            this.pnlEqLeft = new System.Windows.Forms.Panel();
            this.pnlEqGridCard = new System.Windows.Forms.Panel();
            this.dgvEquipments = new System.Windows.Forms.DataGridView();
            this.colEqCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqDailyRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqDeposit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqAvailable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEqSpacer = new System.Windows.Forms.Panel();
            this.pnlEqSearchBar = new System.Windows.Forms.Panel();
            this.btnSearchEquipment = new System.Windows.Forms.Button();
            this.cboSearchCategory = new System.Windows.Forms.ComboBox();
            this.lblSearchCat = new System.Windows.Forms.Label();
            this.txtSearchEquipment = new System.Windows.Forms.TextBox();
            this.lblSearchEq = new System.Windows.Forms.Label();
            this.pnlEqRightSpacer = new System.Windows.Forms.Panel();
            this.pnlEqEditor = new System.Windows.Forms.Panel();
            this.btnEqClear = new System.Windows.Forms.Button();
            this.btnEqDelete = new System.Windows.Forms.Button();
            this.btnEqUpdate = new System.Windows.Forms.Button();
            this.btnEqAdd = new System.Windows.Forms.Button();
            this.cboEqStatus = new System.Windows.Forms.ComboBox();
            this.lblEqStatus = new System.Windows.Forms.Label();
            this.nudEqAvailableQty = new System.Windows.Forms.NumericUpDown();
            this.lblEqAvailableQty = new System.Windows.Forms.Label();
            this.nudEqTotalQty = new System.Windows.Forms.NumericUpDown();
            this.lblEqTotalQty = new System.Windows.Forms.Label();
            this.nudEqDeposit = new System.Windows.Forms.NumericUpDown();
            this.lblEqDeposit = new System.Windows.Forms.Label();
            this.nudEqDailyRate = new System.Windows.Forms.NumericUpDown();
            this.lblEqDailyRate = new System.Windows.Forms.Label();
            this.cboEqCategory = new System.Windows.Forms.ComboBox();
            this.lblEqCategory = new System.Windows.Forms.Label();
            this.txtEqName = new System.Windows.Forms.TextBox();
            this.lblEqName = new System.Windows.Forms.Label();
            this.txtEqCode = new System.Windows.Forms.TextBox();
            this.lblEqCode = new System.Windows.Forms.Label();
            this.lblEqEditorTitle = new System.Windows.Forms.Label();
            this.tpCategories = new System.Windows.Forms.TabPage();
            this.pnlCatGridCard = new System.Windows.Forms.Panel();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.colCatId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCatName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCatDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCatEqCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCatSpacer = new System.Windows.Forms.Panel();
            this.pnlCatEditor = new System.Windows.Forms.Panel();
            this.btnCatClear = new System.Windows.Forms.Button();
            this.btnCatDelete = new System.Windows.Forms.Button();
            this.btnCatUpdate = new System.Windows.Forms.Button();
            this.btnCatAdd = new System.Windows.Forms.Button();
            this.txtCatDescription = new System.Windows.Forms.TextBox();
            this.lblCatDescription = new System.Windows.Forms.Label();
            this.txtCatName = new System.Windows.Forms.TextBox();
            this.lblCatName = new System.Windows.Forms.Label();
            this.lblCatEditorTitle = new System.Windows.Forms.Label();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabEquipmentMain.SuspendLayout();
            this.tpEquipments.SuspendLayout();
            this.pnlEqLeft.SuspendLayout();
            this.pnlEqGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipments)).BeginInit();
            this.pnlEqSearchBar.SuspendLayout();
            this.pnlEqEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEqAvailableQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEqTotalQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEqDeposit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEqDailyRate)).BeginInit();
            this.tpCategories.SuspendLayout();
            this.pnlCatGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.pnlCatEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabEquipmentMain
            // 
            this.tabEquipmentMain.Controls.Add(this.tpEquipments);
            this.tabEquipmentMain.Controls.Add(this.tpCategories);
            this.tabEquipmentMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabEquipmentMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabEquipmentMain.Location = new System.Drawing.Point(0, 0);
            this.tabEquipmentMain.Name = "tabEquipmentMain";
            this.tabEquipmentMain.SelectedIndex = 0;
            this.tabEquipmentMain.Size = new System.Drawing.Size(1040, 650);
            this.tabEquipmentMain.TabIndex = 0;
            // 
            // tpEquipments
            // 
            this.tpEquipments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tpEquipments.Controls.Add(this.pnlEqLeft);
            this.tpEquipments.Controls.Add(this.pnlEqRightSpacer);
            this.tpEquipments.Controls.Add(this.pnlEqEditor);
            this.tpEquipments.Location = new System.Drawing.Point(4, 26);
            this.tpEquipments.Name = "tpEquipments";
            this.tpEquipments.Padding = new System.Windows.Forms.Padding(8);
            this.tpEquipments.Size = new System.Drawing.Size(1032, 620);
            this.tpEquipments.TabIndex = 0;
            this.tpEquipments.Text = "Quản lý Thiết bị";
            // 
            // pnlEqLeft
            // 
            this.pnlEqLeft.Controls.Add(this.pnlEqGridCard);
            this.pnlEqLeft.Controls.Add(this.pnlEqSpacer);
            this.pnlEqLeft.Controls.Add(this.pnlEqSearchBar);
            this.pnlEqLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEqLeft.Location = new System.Drawing.Point(8, 8);
            this.pnlEqLeft.Name = "pnlEqLeft";
            this.pnlEqLeft.Size = new System.Drawing.Size(654, 604);
            this.pnlEqLeft.TabIndex = 0;
            // 
            // pnlEqGridCard
            // 
            this.pnlEqGridCard.BackColor = System.Drawing.Color.White;
            this.pnlEqGridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEqGridCard.Controls.Add(this.dgvEquipments);
            this.pnlEqGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEqGridCard.Location = new System.Drawing.Point(0, 74);
            this.pnlEqGridCard.Name = "pnlEqGridCard";
            this.pnlEqGridCard.Padding = new System.Windows.Forms.Padding(10);
            this.pnlEqGridCard.Size = new System.Drawing.Size(654, 530);
            this.pnlEqGridCard.TabIndex = 2;
            // 
            // dgvEquipments
            // 
            this.dgvEquipments.AllowUserToAddRows = false;
            this.dgvEquipments.AllowUserToDeleteRows = false;
            this.dgvEquipments.AllowUserToResizeRows = false;
            eqAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            eqAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            eqAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            eqAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            eqAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            eqAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvEquipments.AlternatingRowsDefaultCellStyle = eqAltStyle;
            this.dgvEquipments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEquipments.BackgroundColor = System.Drawing.Color.White;
            this.dgvEquipments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvEquipments.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvEquipments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            eqHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            eqHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            eqHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            eqHeaderStyle.ForeColor = System.Drawing.Color.White;
            eqHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            eqHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            eqHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            eqHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEquipments.ColumnHeadersDefaultCellStyle = eqHeaderStyle;
            this.dgvEquipments.ColumnHeadersHeight = 40;
            this.dgvEquipments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEquipments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEqCode,
            this.colEqName,
            this.colEqCategory,
            this.colEqDailyRate,
            this.colEqDeposit,
            this.colEqAvailable,
            this.colEqStatus});
            eqDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            eqDefStyle.BackColor = System.Drawing.Color.White;
            eqDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            eqDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            eqDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            eqDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            eqDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            eqDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvEquipments.DefaultCellStyle = eqDefStyle;
            this.dgvEquipments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEquipments.EnableHeadersVisualStyles = false;
            this.dgvEquipments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvEquipments.Location = new System.Drawing.Point(10, 10);
            this.dgvEquipments.MultiSelect = false;
            this.dgvEquipments.Name = "dgvEquipments";
            this.dgvEquipments.ReadOnly = true;
            this.dgvEquipments.RowHeadersVisible = false;
            this.dgvEquipments.RowTemplate.Height = 36;
            this.dgvEquipments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEquipments.Size = new System.Drawing.Size(632, 508);
            this.dgvEquipments.TabIndex = 0;
            this.dgvEquipments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvEquipments_CellFormatting);
            this.dgvEquipments.SelectionChanged += new System.EventHandler(this.dgvEquipments_SelectionChanged);
            // 
            // colEqCode
            // 
            this.colEqCode.DataPropertyName = "Code";
            this.colEqCode.FillWeight = 13F;
            this.colEqCode.HeaderText = "Mã TB";
            this.colEqCode.Name = "colEqCode";
            this.colEqCode.ReadOnly = true;
            // 
            // colEqName
            // 
            this.colEqName.DataPropertyName = "Name";
            this.colEqName.FillWeight = 24F;
            this.colEqName.HeaderText = "Tên thiết bị";
            this.colEqName.Name = "colEqName";
            this.colEqName.ReadOnly = true;
            // 
            // colEqCategory
            // 
            this.colEqCategory.DataPropertyName = "CategoryName";
            this.colEqCategory.FillWeight = 16F;
            this.colEqCategory.HeaderText = "Danh mục";
            this.colEqCategory.Name = "colEqCategory";
            this.colEqCategory.ReadOnly = true;
            // 
            // colEqDailyRate
            // 
            this.colEqDailyRate.DataPropertyName = "DailyRate";
            eqRateStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            eqRateStyle.Format = "N0";
            this.colEqDailyRate.DefaultCellStyle = eqRateStyle;
            this.colEqDailyRate.FillWeight = 13F;
            this.colEqDailyRate.HeaderText = "Giá ngày";
            this.colEqDailyRate.Name = "colEqDailyRate";
            this.colEqDailyRate.ReadOnly = true;
            // 
            // colEqDeposit
            // 
            this.colEqDeposit.DataPropertyName = "DepositAmount";
            eqDepStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            eqDepStyle.Format = "N0";
            this.colEqDeposit.DefaultCellStyle = eqDepStyle;
            this.colEqDeposit.FillWeight = 13F;
            this.colEqDeposit.HeaderText = "Tiền cọc";
            this.colEqDeposit.Name = "colEqDeposit";
            this.colEqDeposit.ReadOnly = true;
            // 
            // colEqAvailable
            // 
            this.colEqAvailable.DataPropertyName = "AvailableQty";
            eqQtyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colEqAvailable.DefaultCellStyle = eqQtyStyle;
            this.colEqAvailable.FillWeight = 9F;
            this.colEqAvailable.HeaderText = "Khả dụng";
            this.colEqAvailable.Name = "colEqAvailable";
            this.colEqAvailable.ReadOnly = true;
            // 
            // colEqStatus
            // 
            this.colEqStatus.DataPropertyName = "Status";
            eqStatusStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colEqStatus.DefaultCellStyle = eqStatusStyle;
            this.colEqStatus.FillWeight = 12F;
            this.colEqStatus.HeaderText = "Trạng thái";
            this.colEqStatus.Name = "colEqStatus";
            this.colEqStatus.ReadOnly = true;
            // 
            // pnlEqSpacer
            // 
            this.pnlEqSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEqSpacer.Location = new System.Drawing.Point(0, 62);
            this.pnlEqSpacer.Name = "pnlEqSpacer";
            this.pnlEqSpacer.Size = new System.Drawing.Size(654, 12);
            this.pnlEqSpacer.TabIndex = 1;
            // 
            // pnlEqSearchBar
            // 
            this.pnlEqSearchBar.BackColor = System.Drawing.Color.White;
            this.pnlEqSearchBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEqSearchBar.Controls.Add(this.btnSearchEquipment);
            this.pnlEqSearchBar.Controls.Add(this.cboSearchCategory);
            this.pnlEqSearchBar.Controls.Add(this.lblSearchCat);
            this.pnlEqSearchBar.Controls.Add(this.txtSearchEquipment);
            this.pnlEqSearchBar.Controls.Add(this.lblSearchEq);
            this.pnlEqSearchBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEqSearchBar.Location = new System.Drawing.Point(0, 0);
            this.pnlEqSearchBar.Name = "pnlEqSearchBar";
            this.pnlEqSearchBar.Size = new System.Drawing.Size(654, 62);
            this.pnlEqSearchBar.TabIndex = 0;
            // 
            // btnSearchEquipment
            // 
            this.btnSearchEquipment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSearchEquipment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchEquipment.FlatAppearance.BorderSize = 0;
            this.btnSearchEquipment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnSearchEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchEquipment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearchEquipment.ForeColor = System.Drawing.Color.White;
            this.btnSearchEquipment.Location = new System.Drawing.Point(550, 15);
            this.btnSearchEquipment.Name = "btnSearchEquipment";
            this.btnSearchEquipment.Size = new System.Drawing.Size(88, 36);
            this.btnSearchEquipment.TabIndex = 4;
            this.btnSearchEquipment.Text = "Tìm kiếm";
            this.btnSearchEquipment.UseVisualStyleBackColor = false;
            this.btnSearchEquipment.Click += new System.EventHandler(this.btnSearchEquipment_Click);
            // 
            // cboSearchCategory
            // 
            this.cboSearchCategory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSearchCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSearchCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboSearchCategory.FormattingEnabled = true;
            this.cboSearchCategory.Location = new System.Drawing.Point(356, 22);
            this.cboSearchCategory.Name = "cboSearchCategory";
            this.cboSearchCategory.Size = new System.Drawing.Size(182, 24);
            this.cboSearchCategory.TabIndex = 3;
            this.cboSearchCategory.SelectedIndexChanged += new System.EventHandler(this.cboSearchCategory_SelectedIndexChanged);
            // 
            // lblSearchCat
            // 
            this.lblSearchCat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSearchCat.AutoSize = true;
            this.lblSearchCat.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSearchCat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSearchCat.Location = new System.Drawing.Point(356, 5);
            this.lblSearchCat.Name = "lblSearchCat";
            this.lblSearchCat.Size = new System.Drawing.Size(65, 15);
            this.lblSearchCat.TabIndex = 2;
            this.lblSearchCat.Text = "Danh mục";
            // 
            // txtSearchEquipment
            // 
            this.txtSearchEquipment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchEquipment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearchEquipment.Location = new System.Drawing.Point(14, 22);
            this.txtSearchEquipment.Name = "txtSearchEquipment";
            this.txtSearchEquipment.PlaceholderText = "Tìm theo mã hoặc tên thiết bị...";
            this.txtSearchEquipment.Size = new System.Drawing.Size(328, 24);
            this.txtSearchEquipment.TabIndex = 1;
            this.txtSearchEquipment.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchEquipment_KeyDown);
            // 
            // lblSearchEq
            // 
            this.lblSearchEq.AutoSize = true;
            this.lblSearchEq.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSearchEq.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSearchEq.Location = new System.Drawing.Point(14, 5);
            this.lblSearchEq.Name = "lblSearchEq";
            this.lblSearchEq.Size = new System.Drawing.Size(57, 15);
            this.lblSearchEq.TabIndex = 0;
            this.lblSearchEq.Text = "Từ khóa";
            // 
            // pnlEqRightSpacer
            // 
            this.pnlEqRightSpacer.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlEqRightSpacer.Location = new System.Drawing.Point(662, 8);
            this.pnlEqRightSpacer.Name = "pnlEqRightSpacer";
            this.pnlEqRightSpacer.Size = new System.Drawing.Size(12, 604);
            this.pnlEqRightSpacer.TabIndex = 1;
            // 
            // pnlEqEditor
            // 
            this.pnlEqEditor.BackColor = System.Drawing.Color.White;
            this.pnlEqEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEqEditor.Controls.Add(this.btnEqClear);
            this.pnlEqEditor.Controls.Add(this.btnEqDelete);
            this.pnlEqEditor.Controls.Add(this.btnEqUpdate);
            this.pnlEqEditor.Controls.Add(this.btnEqAdd);
            this.pnlEqEditor.Controls.Add(this.cboEqStatus);
            this.pnlEqEditor.Controls.Add(this.lblEqStatus);
            this.pnlEqEditor.Controls.Add(this.nudEqAvailableQty);
            this.pnlEqEditor.Controls.Add(this.lblEqAvailableQty);
            this.pnlEqEditor.Controls.Add(this.nudEqTotalQty);
            this.pnlEqEditor.Controls.Add(this.lblEqTotalQty);
            this.pnlEqEditor.Controls.Add(this.nudEqDeposit);
            this.pnlEqEditor.Controls.Add(this.lblEqDeposit);
            this.pnlEqEditor.Controls.Add(this.nudEqDailyRate);
            this.pnlEqEditor.Controls.Add(this.lblEqDailyRate);
            this.pnlEqEditor.Controls.Add(this.cboEqCategory);
            this.pnlEqEditor.Controls.Add(this.lblEqCategory);
            this.pnlEqEditor.Controls.Add(this.txtEqName);
            this.pnlEqEditor.Controls.Add(this.lblEqName);
            this.pnlEqEditor.Controls.Add(this.txtEqCode);
            this.pnlEqEditor.Controls.Add(this.lblEqCode);
            this.pnlEqEditor.Controls.Add(this.lblEqEditorTitle);
            this.pnlEqEditor.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlEqEditor.Location = new System.Drawing.Point(674, 8);
            this.pnlEqEditor.Name = "pnlEqEditor";
            this.pnlEqEditor.Padding = new System.Windows.Forms.Padding(16);
            this.pnlEqEditor.Size = new System.Drawing.Size(350, 604);
            this.pnlEqEditor.TabIndex = 2;
            // 
            // btnEqClear
            // 
            this.btnEqClear.BackColor = System.Drawing.Color.White;
            this.btnEqClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEqClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnEqClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnEqClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEqClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEqClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnEqClear.Location = new System.Drawing.Point(178, 524);
            this.btnEqClear.Name = "btnEqClear";
            this.btnEqClear.Size = new System.Drawing.Size(150, 38);
            this.btnEqClear.TabIndex = 20;
            this.btnEqClear.Text = "Làm mới form";
            this.btnEqClear.UseVisualStyleBackColor = false;
            this.btnEqClear.Click += new System.EventHandler(this.btnEqClear_Click);
            // 
            // btnEqDelete
            // 
            this.btnEqDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnEqDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEqDelete.FlatAppearance.BorderSize = 0;
            this.btnEqDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnEqDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEqDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEqDelete.ForeColor = System.Drawing.Color.White;
            this.btnEqDelete.Location = new System.Drawing.Point(18, 524);
            this.btnEqDelete.Name = "btnEqDelete";
            this.btnEqDelete.Size = new System.Drawing.Size(150, 38);
            this.btnEqDelete.TabIndex = 19;
            this.btnEqDelete.Text = "Xóa thiết bị";
            this.btnEqDelete.UseVisualStyleBackColor = false;
            this.btnEqDelete.Click += new System.EventHandler(this.btnEqDelete_Click);
            // 
            // btnEqUpdate
            // 
            this.btnEqUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnEqUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEqUpdate.FlatAppearance.BorderSize = 0;
            this.btnEqUpdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnEqUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEqUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEqUpdate.ForeColor = System.Drawing.Color.White;
            this.btnEqUpdate.Location = new System.Drawing.Point(178, 476);
            this.btnEqUpdate.Name = "btnEqUpdate";
            this.btnEqUpdate.Size = new System.Drawing.Size(150, 38);
            this.btnEqUpdate.TabIndex = 18;
            this.btnEqUpdate.Text = "Cập nhật";
            this.btnEqUpdate.UseVisualStyleBackColor = false;
            this.btnEqUpdate.Click += new System.EventHandler(this.btnEqUpdate_Click);
            // 
            // btnEqAdd
            // 
            this.btnEqAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnEqAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEqAdd.FlatAppearance.BorderSize = 0;
            this.btnEqAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.btnEqAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEqAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEqAdd.ForeColor = System.Drawing.Color.White;
            this.btnEqAdd.Location = new System.Drawing.Point(18, 476);
            this.btnEqAdd.Name = "btnEqAdd";
            this.btnEqAdd.Size = new System.Drawing.Size(150, 38);
            this.btnEqAdd.TabIndex = 17;
            this.btnEqAdd.Text = "Thêm mới";
            this.btnEqAdd.UseVisualStyleBackColor = false;
            this.btnEqAdd.Click += new System.EventHandler(this.btnEqAdd_Click);
            // 
            // cboEqStatus
            // 
            this.cboEqStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEqStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboEqStatus.FormattingEnabled = true;
            this.cboEqStatus.Items.AddRange(new object[] {
            "Sẵn sàng",
            "Bảo trì",
            "Ngưng dùng"});
            this.cboEqStatus.Location = new System.Drawing.Point(18, 424);
            this.cboEqStatus.Name = "cboEqStatus";
            this.cboEqStatus.Size = new System.Drawing.Size(310, 24);
            this.cboEqStatus.TabIndex = 16;
            // 
            // lblEqStatus
            // 
            this.lblEqStatus.AutoSize = true;
            this.lblEqStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEqStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblEqStatus.Location = new System.Drawing.Point(18, 404);
            this.lblEqStatus.Name = "lblEqStatus";
            this.lblEqStatus.Size = new System.Drawing.Size(75, 15);
            this.lblEqStatus.TabIndex = 15;
            this.lblEqStatus.Text = "Trạng thái *";
            // 
            // nudEqAvailableQty
            // 
            this.nudEqAvailableQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudEqAvailableQty.Location = new System.Drawing.Point(178, 366);
            this.nudEqAvailableQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudEqAvailableQty.Name = "nudEqAvailableQty";
            this.nudEqAvailableQty.Size = new System.Drawing.Size(150, 24);
            this.nudEqAvailableQty.TabIndex = 14;
            // 
            // lblEqAvailableQty
            // 
            this.lblEqAvailableQty.AutoSize = true;
            this.lblEqAvailableQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEqAvailableQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblEqAvailableQty.Location = new System.Drawing.Point(178, 346);
            this.lblEqAvailableQty.Name = "lblEqAvailableQty";
            this.lblEqAvailableQty.Size = new System.Drawing.Size(92, 15);
            this.lblEqAvailableQty.TabIndex = 13;
            this.lblEqAvailableQty.Text = "SL khả dụng *";
            // 
            // nudEqTotalQty
            // 
            this.nudEqTotalQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudEqTotalQty.Location = new System.Drawing.Point(18, 366);
            this.nudEqTotalQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudEqTotalQty.Name = "nudEqTotalQty";
            this.nudEqTotalQty.Size = new System.Drawing.Size(150, 24);
            this.nudEqTotalQty.TabIndex = 12;
            this.nudEqTotalQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblEqTotalQty
            // 
            this.lblEqTotalQty.AutoSize = true;
            this.lblEqTotalQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEqTotalQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblEqTotalQty.Location = new System.Drawing.Point(18, 346);
            this.lblEqTotalQty.Name = "lblEqTotalQty";
            this.lblEqTotalQty.Size = new System.Drawing.Size(105, 15);
            this.lblEqTotalQty.TabIndex = 11;
            this.lblEqTotalQty.Text = "Tổng số lượng *";
            // 
            // nudEqDeposit
            // 
            this.nudEqDeposit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudEqDeposit.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudEqDeposit.Location = new System.Drawing.Point(18, 308);
            this.nudEqDeposit.Maximum = new decimal(new int[] { 500000000, 0, 0, 0 });
            this.nudEqDeposit.Name = "nudEqDeposit";
            this.nudEqDeposit.Size = new System.Drawing.Size(310, 24);
            this.nudEqDeposit.TabIndex = 10;
            this.nudEqDeposit.ThousandsSeparator = true;
            // 
            // lblEqDeposit
            // 
            this.lblEqDeposit.AutoSize = true;
            this.lblEqDeposit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEqDeposit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblEqDeposit.Location = new System.Drawing.Point(18, 288);
            this.lblEqDeposit.Name = "lblEqDeposit";
            this.lblEqDeposit.Size = new System.Drawing.Size(105, 15);
            this.lblEqDeposit.TabIndex = 9;
            this.lblEqDeposit.Text = "Tiền cọc (VNĐ) *";
            // 
            // nudEqDailyRate
            // 
            this.nudEqDailyRate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudEqDailyRate.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.nudEqDailyRate.Location = new System.Drawing.Point(18, 250);
            this.nudEqDailyRate.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.nudEqDailyRate.Name = "nudEqDailyRate";
            this.nudEqDailyRate.Size = new System.Drawing.Size(310, 24);
            this.nudEqDailyRate.TabIndex = 8;
            this.nudEqDailyRate.ThousandsSeparator = true;
            // 
            // lblEqDailyRate
            // 
            this.lblEqDailyRate.AutoSize = true;
            this.lblEqDailyRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEqDailyRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblEqDailyRate.Location = new System.Drawing.Point(18, 230);
            this.lblEqDailyRate.Name = "lblEqDailyRate";
            this.lblEqDailyRate.Size = new System.Drawing.Size(141, 15);
            this.lblEqDailyRate.TabIndex = 7;
            this.lblEqDailyRate.Text = "Giá thuê / ngày (VNĐ) *";
            // 
            // cboEqCategory
            // 
            this.cboEqCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEqCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboEqCategory.FormattingEnabled = true;
            this.cboEqCategory.Location = new System.Drawing.Point(18, 192);
            this.cboEqCategory.Name = "cboEqCategory";
            this.cboEqCategory.Size = new System.Drawing.Size(310, 24);
            this.cboEqCategory.TabIndex = 6;
            // 
            // lblEqCategory
            // 
            this.lblEqCategory.AutoSize = true;
            this.lblEqCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEqCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblEqCategory.Location = new System.Drawing.Point(18, 172);
            this.lblEqCategory.Name = "lblEqCategory";
            this.lblEqCategory.Size = new System.Drawing.Size(75, 15);
            this.lblEqCategory.TabIndex = 5;
            this.lblEqCategory.Text = "Danh mục *";
            // 
            // txtEqName
            // 
            this.txtEqName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEqName.Location = new System.Drawing.Point(18, 134);
            this.txtEqName.Name = "txtEqName";
            this.txtEqName.Size = new System.Drawing.Size(310, 24);
            this.txtEqName.TabIndex = 4;
            // 
            // lblEqName
            // 
            this.lblEqName.AutoSize = true;
            this.lblEqName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEqName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblEqName.Location = new System.Drawing.Point(18, 114);
            this.lblEqName.Name = "lblEqName";
            this.lblEqName.Size = new System.Drawing.Size(87, 15);
            this.lblEqName.TabIndex = 3;
            this.lblEqName.Text = "Tên thiết bị *";
            // 
            // txtEqCode
            // 
            this.txtEqCode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEqCode.Location = new System.Drawing.Point(18, 76);
            this.txtEqCode.Name = "txtEqCode";
            this.txtEqCode.Size = new System.Drawing.Size(310, 24);
            this.txtEqCode.TabIndex = 2;
            // 
            // lblEqCode
            // 
            this.lblEqCode.AutoSize = true;
            this.lblEqCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEqCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblEqCode.Location = new System.Drawing.Point(18, 56);
            this.lblEqCode.Name = "lblEqCode";
            this.lblEqCode.Size = new System.Drawing.Size(83, 15);
            this.lblEqCode.TabIndex = 1;
            this.lblEqCode.Text = "Mã thiết bị *";
            // 
            // lblEqEditorTitle
            // 
            this.lblEqEditorTitle.AutoSize = true;
            this.lblEqEditorTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEqEditorTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblEqEditorTitle.Location = new System.Drawing.Point(18, 16);
            this.lblEqEditorTitle.Name = "lblEqEditorTitle";
            this.lblEqEditorTitle.Size = new System.Drawing.Size(141, 20);
            this.lblEqEditorTitle.TabIndex = 0;
            this.lblEqEditorTitle.Text = "Thông tin Thiết bị";
            // 
            // tpCategories
            // 
            this.tpCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tpCategories.Controls.Add(this.pnlCatGridCard);
            this.tpCategories.Controls.Add(this.pnlCatSpacer);
            this.tpCategories.Controls.Add(this.pnlCatEditor);
            this.tpCategories.Location = new System.Drawing.Point(4, 26);
            this.tpCategories.Name = "tpCategories";
            this.tpCategories.Padding = new System.Windows.Forms.Padding(8);
            this.tpCategories.Size = new System.Drawing.Size(1032, 620);
            this.tpCategories.TabIndex = 1;
            this.tpCategories.Text = "Quản lý Danh mục";
            // 
            // pnlCatGridCard
            // 
            this.pnlCatGridCard.BackColor = System.Drawing.Color.White;
            this.pnlCatGridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCatGridCard.Controls.Add(this.dgvCategories);
            this.pnlCatGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCatGridCard.Location = new System.Drawing.Point(8, 8);
            this.pnlCatGridCard.Name = "pnlCatGridCard";
            this.pnlCatGridCard.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCatGridCard.Size = new System.Drawing.Size(654, 604);
            this.pnlCatGridCard.TabIndex = 0;
            // 
            // dgvCategories
            // 
            this.dgvCategories.AllowUserToAddRows = false;
            this.dgvCategories.AllowUserToDeleteRows = false;
            this.dgvCategories.AllowUserToResizeRows = false;
            catAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            catAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            catAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            catAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            catAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            catAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvCategories.AlternatingRowsDefaultCellStyle = catAltStyle;
            this.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.BackgroundColor = System.Drawing.Color.White;
            this.dgvCategories.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvCategories.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCategories.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            catHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            catHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            catHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            catHeaderStyle.ForeColor = System.Drawing.Color.White;
            catHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            catHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            catHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            catHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCategories.ColumnHeadersDefaultCellStyle = catHeaderStyle;
            this.dgvCategories.ColumnHeadersHeight = 40;
            this.dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCategories.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCatId,
            this.colCatName,
            this.colCatDesc,
            this.colCatEqCount});
            catDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            catDefStyle.BackColor = System.Drawing.Color.White;
            catDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            catDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            catDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            catDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            catDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            catDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCategories.DefaultCellStyle = catDefStyle;
            this.dgvCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCategories.EnableHeadersVisualStyles = false;
            this.dgvCategories.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvCategories.Location = new System.Drawing.Point(10, 10);
            this.dgvCategories.MultiSelect = false;
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.RowHeadersVisible = false;
            this.dgvCategories.RowTemplate.Height = 36;
            this.dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.Size = new System.Drawing.Size(632, 582);
            this.dgvCategories.TabIndex = 0;
            this.dgvCategories.SelectionChanged += new System.EventHandler(this.dgvCategories_SelectionChanged);
            // 
            // colCatId
            // 
            this.colCatId.DataPropertyName = "CategoryId";
            this.colCatId.FillWeight = 10F;
            this.colCatId.HeaderText = "ID";
            this.colCatId.Name = "colCatId";
            this.colCatId.ReadOnly = true;
            // 
            // colCatName
            // 
            this.colCatName.DataPropertyName = "CategoryName";
            this.colCatName.FillWeight = 32F;
            this.colCatName.HeaderText = "Tên danh mục";
            this.colCatName.Name = "colCatName";
            this.colCatName.ReadOnly = true;
            // 
            // colCatDesc
            // 
            this.colCatDesc.DataPropertyName = "Description";
            this.colCatDesc.FillWeight = 44F;
            this.colCatDesc.HeaderText = "Mô tả";
            this.colCatDesc.Name = "colCatDesc";
            this.colCatDesc.ReadOnly = true;
            // 
            // colCatEqCount
            // 
            this.colCatEqCount.DataPropertyName = "EquipmentCount";
            catCountStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colCatEqCount.DefaultCellStyle = catCountStyle;
            this.colCatEqCount.FillWeight = 14F;
            this.colCatEqCount.HeaderText = "Số TB";
            this.colCatEqCount.Name = "colCatEqCount";
            this.colCatEqCount.ReadOnly = true;
            // 
            // pnlCatSpacer
            // 
            this.pnlCatSpacer.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlCatSpacer.Location = new System.Drawing.Point(662, 8);
            this.pnlCatSpacer.Name = "pnlCatSpacer";
            this.pnlCatSpacer.Size = new System.Drawing.Size(12, 604);
            this.pnlCatSpacer.TabIndex = 1;
            // 
            // pnlCatEditor
            // 
            this.pnlCatEditor.BackColor = System.Drawing.Color.White;
            this.pnlCatEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCatEditor.Controls.Add(this.btnCatClear);
            this.pnlCatEditor.Controls.Add(this.btnCatDelete);
            this.pnlCatEditor.Controls.Add(this.btnCatUpdate);
            this.pnlCatEditor.Controls.Add(this.btnCatAdd);
            this.pnlCatEditor.Controls.Add(this.txtCatDescription);
            this.pnlCatEditor.Controls.Add(this.lblCatDescription);
            this.pnlCatEditor.Controls.Add(this.txtCatName);
            this.pnlCatEditor.Controls.Add(this.lblCatName);
            this.pnlCatEditor.Controls.Add(this.lblCatEditorTitle);
            this.pnlCatEditor.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlCatEditor.Location = new System.Drawing.Point(674, 8);
            this.pnlCatEditor.Name = "pnlCatEditor";
            this.pnlCatEditor.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCatEditor.Size = new System.Drawing.Size(350, 604);
            this.pnlCatEditor.TabIndex = 2;
            // 
            // btnCatClear
            // 
            this.btnCatClear.BackColor = System.Drawing.Color.White;
            this.btnCatClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnCatClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnCatClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCatClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnCatClear.Location = new System.Drawing.Point(178, 304);
            this.btnCatClear.Name = "btnCatClear";
            this.btnCatClear.Size = new System.Drawing.Size(150, 38);
            this.btnCatClear.TabIndex = 8;
            this.btnCatClear.Text = "Làm mới form";
            this.btnCatClear.UseVisualStyleBackColor = false;
            this.btnCatClear.Click += new System.EventHandler(this.btnCatClear_Click);
            // 
            // btnCatDelete
            // 
            this.btnCatDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnCatDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatDelete.FlatAppearance.BorderSize = 0;
            this.btnCatDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCatDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCatDelete.ForeColor = System.Drawing.Color.White;
            this.btnCatDelete.Location = new System.Drawing.Point(18, 304);
            this.btnCatDelete.Name = "btnCatDelete";
            this.btnCatDelete.Size = new System.Drawing.Size(150, 38);
            this.btnCatDelete.TabIndex = 7;
            this.btnCatDelete.Text = "Xóa danh mục";
            this.btnCatDelete.UseVisualStyleBackColor = false;
            this.btnCatDelete.Click += new System.EventHandler(this.btnCatDelete_Click);
            // 
            // btnCatUpdate
            // 
            this.btnCatUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCatUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatUpdate.FlatAppearance.BorderSize = 0;
            this.btnCatUpdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCatUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCatUpdate.ForeColor = System.Drawing.Color.White;
            this.btnCatUpdate.Location = new System.Drawing.Point(178, 256);
            this.btnCatUpdate.Name = "btnCatUpdate";
            this.btnCatUpdate.Size = new System.Drawing.Size(150, 38);
            this.btnCatUpdate.TabIndex = 6;
            this.btnCatUpdate.Text = "Cập nhật";
            this.btnCatUpdate.UseVisualStyleBackColor = false;
            this.btnCatUpdate.Click += new System.EventHandler(this.btnCatUpdate_Click);
            // 
            // btnCatAdd
            // 
            this.btnCatAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnCatAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatAdd.FlatAppearance.BorderSize = 0;
            this.btnCatAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.btnCatAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCatAdd.ForeColor = System.Drawing.Color.White;
            this.btnCatAdd.Location = new System.Drawing.Point(18, 256);
            this.btnCatAdd.Name = "btnCatAdd";
            this.btnCatAdd.Size = new System.Drawing.Size(150, 38);
            this.btnCatAdd.TabIndex = 5;
            this.btnCatAdd.Text = "Thêm mới";
            this.btnCatAdd.UseVisualStyleBackColor = false;
            this.btnCatAdd.Click += new System.EventHandler(this.btnCatAdd_Click);
            // 
            // txtCatDescription
            // 
            this.txtCatDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCatDescription.Location = new System.Drawing.Point(18, 134);
            this.txtCatDescription.Multiline = true;
            this.txtCatDescription.Name = "txtCatDescription";
            this.txtCatDescription.Size = new System.Drawing.Size(310, 96);
            this.txtCatDescription.TabIndex = 4;
            // 
            // lblCatDescription
            // 
            this.lblCatDescription.AutoSize = true;
            this.lblCatDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCatDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblCatDescription.Location = new System.Drawing.Point(18, 114);
            this.lblCatDescription.Name = "lblCatDescription";
            this.lblCatDescription.Size = new System.Drawing.Size(44, 15);
            this.lblCatDescription.TabIndex = 3;
            this.lblCatDescription.Text = "Mô tả";
            // 
            // txtCatName
            // 
            this.txtCatName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCatName.Location = new System.Drawing.Point(18, 76);
            this.txtCatName.Name = "txtCatName";
            this.txtCatName.Size = new System.Drawing.Size(310, 24);
            this.txtCatName.TabIndex = 2;
            // 
            // lblCatName
            // 
            this.lblCatName.AutoSize = true;
            this.lblCatName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCatName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblCatName.Location = new System.Drawing.Point(18, 56);
            this.lblCatName.Name = "lblCatName";
            this.lblCatName.Size = new System.Drawing.Size(99, 15);
            this.lblCatName.TabIndex = 1;
            this.lblCatName.Text = "Tên danh mục *";
            // 
            // lblCatEditorTitle
            // 
            this.lblCatEditorTitle.AutoSize = true;
            this.lblCatEditorTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCatEditorTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCatEditorTitle.Location = new System.Drawing.Point(18, 16);
            this.lblCatEditorTitle.Name = "lblCatEditorTitle";
            this.lblCatEditorTitle.Size = new System.Drawing.Size(154, 20);
            this.lblCatEditorTitle.TabIndex = 0;
            this.lblCatEditorTitle.Text = "Thông tin Danh mục";
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // frmEquipment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1040, 650);
            this.Controls.Add(this.tabEquipmentMain);
            this.Name = "frmEquipment";
            this.Text = "Quản lý Danh mục & Thiết bị";
            this.Load += new System.EventHandler(this.frmEquipment_Load);
            this.tabEquipmentMain.ResumeLayout(false);
            this.tpEquipments.ResumeLayout(false);
            this.pnlEqLeft.ResumeLayout(false);
            this.pnlEqGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipments)).EndInit();
            this.pnlEqSearchBar.ResumeLayout(false);
            this.pnlEqSearchBar.PerformLayout();
            this.pnlEqEditor.ResumeLayout(false);
            this.pnlEqEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEqAvailableQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEqTotalQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEqDeposit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEqDailyRate)).EndInit();
            this.tpCategories.ResumeLayout(false);
            this.pnlCatGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.pnlCatEditor.ResumeLayout(false);
            this.pnlCatEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabEquipmentMain;
        private System.Windows.Forms.TabPage tpEquipments;
        private System.Windows.Forms.Panel pnlEqLeft;
        private System.Windows.Forms.Panel pnlEqSearchBar;
        private System.Windows.Forms.Label lblSearchEq;
        private System.Windows.Forms.TextBox txtSearchEquipment;
        private System.Windows.Forms.Label lblSearchCat;
        private System.Windows.Forms.ComboBox cboSearchCategory;
        private System.Windows.Forms.Button btnSearchEquipment;
        private System.Windows.Forms.Panel pnlEqSpacer;
        private System.Windows.Forms.Panel pnlEqGridCard;
        private System.Windows.Forms.DataGridView dgvEquipments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqDailyRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqDeposit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqAvailable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqStatus;
        private System.Windows.Forms.Panel pnlEqRightSpacer;
        private System.Windows.Forms.Panel pnlEqEditor;
        private System.Windows.Forms.Label lblEqEditorTitle;
        private System.Windows.Forms.Label lblEqCode;
        private System.Windows.Forms.TextBox txtEqCode;
        private System.Windows.Forms.Label lblEqName;
        private System.Windows.Forms.TextBox txtEqName;
        private System.Windows.Forms.Label lblEqCategory;
        private System.Windows.Forms.ComboBox cboEqCategory;
        private System.Windows.Forms.Label lblEqDailyRate;
        private System.Windows.Forms.NumericUpDown nudEqDailyRate;
        private System.Windows.Forms.Label lblEqDeposit;
        private System.Windows.Forms.NumericUpDown nudEqDeposit;
        private System.Windows.Forms.Label lblEqTotalQty;
        private System.Windows.Forms.NumericUpDown nudEqTotalQty;
        private System.Windows.Forms.Label lblEqAvailableQty;
        private System.Windows.Forms.NumericUpDown nudEqAvailableQty;
        private System.Windows.Forms.Label lblEqStatus;
        private System.Windows.Forms.ComboBox cboEqStatus;
        private System.Windows.Forms.Button btnEqAdd;
        private System.Windows.Forms.Button btnEqUpdate;
        private System.Windows.Forms.Button btnEqDelete;
        private System.Windows.Forms.Button btnEqClear;
        private System.Windows.Forms.TabPage tpCategories;
        private System.Windows.Forms.Panel pnlCatGridCard;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCatId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCatName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCatDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCatEqCount;
        private System.Windows.Forms.Panel pnlCatSpacer;
        private System.Windows.Forms.Panel pnlCatEditor;
        private System.Windows.Forms.Label lblCatEditorTitle;
        private System.Windows.Forms.Label lblCatName;
        private System.Windows.Forms.TextBox txtCatName;
        private System.Windows.Forms.Label lblCatDescription;
        private System.Windows.Forms.TextBox txtCatDescription;
        private System.Windows.Forms.Button btnCatAdd;
        private System.Windows.Forms.Button btnCatUpdate;
        private System.Windows.Forms.Button btnCatDelete;
        private System.Windows.Forms.Button btnCatClear;
        private System.Windows.Forms.ErrorProvider errProvider;
    }
}
