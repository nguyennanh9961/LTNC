namespace EquipmentRental.UI.Forms
{
    partial class frmCreateRental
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
            System.Windows.Forms.DataGridViewCellStyle availHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle availAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle availDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle availRateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle availDepStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle availQtyStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cartHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cartAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cartDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cartQtyStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cartRateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cartDepStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeaderCard = new System.Windows.Forms.Panel();
            this.lblDayCount = new System.Windows.Forms.Label();
            this.cboPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.dtpExpectedReturnDate = new System.Windows.Forms.DateTimePicker();
            this.lblExpectedReturnDate = new System.Windows.Forms.Label();
            this.dtpRentDate = new System.Windows.Forms.DateTimePicker();
            this.lblRentDate = new System.Windows.Forms.Label();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.txtOrderCode = new System.Windows.Forms.TextBox();
            this.lblOrderCode = new System.Windows.Forms.Label();
            this.pnlTopSpacer = new System.Windows.Forms.Panel();
            this.pnlCatalogCard = new System.Windows.Forms.Panel();
            this.dgvAvailable = new System.Windows.Forms.DataGridView();
            this.colAvailCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailDeposit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlAddBar = new System.Windows.Forms.Panel();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.txtItemNote = new System.Windows.Forms.TextBox();
            this.lblItemNote = new System.Windows.Forms.Label();
            this.nudRentQty = new System.Windows.Forms.NumericUpDown();
            this.lblRentQty = new System.Windows.Forms.Label();
            this.pnlCatalogFilter = new System.Windows.Forms.Panel();
            this.btnSearchAvail = new System.Windows.Forms.Button();
            this.txtSearchAvail = new System.Windows.Forms.TextBox();
            this.lblCatalogTitle = new System.Windows.Forms.Label();
            this.pnlMidSpacer = new System.Windows.Forms.Panel();
            this.pnlCartCard = new System.Windows.Forms.Panel();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.colCartCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartTotalDeposit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCartFooter = new System.Windows.Forms.Panel();
            this.btnSaveRental = new System.Windows.Forms.Button();
            this.txtPaymentNote = new System.Windows.Forms.TextBox();
            this.lblPaymentNote = new System.Windows.Forms.Label();
            this.lblSummaryEstimate = new System.Windows.Forms.Label();
            this.lblSummaryDeposit = new System.Windows.Forms.Label();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeaderCard.SuspendLayout();
            this.pnlCatalogCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailable)).BeginInit();
            this.pnlAddBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRentQty)).BeginInit();
            this.pnlCatalogFilter.SuspendLayout();
            this.pnlCartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.pnlCartFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeaderCard
            // 
            this.pnlHeaderCard.BackColor = System.Drawing.Color.White;
            this.pnlHeaderCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHeaderCard.Controls.Add(this.lblDayCount);
            this.pnlHeaderCard.Controls.Add(this.cboPaymentMethod);
            this.pnlHeaderCard.Controls.Add(this.lblPaymentMethod);
            this.pnlHeaderCard.Controls.Add(this.dtpExpectedReturnDate);
            this.pnlHeaderCard.Controls.Add(this.lblExpectedReturnDate);
            this.pnlHeaderCard.Controls.Add(this.dtpRentDate);
            this.pnlHeaderCard.Controls.Add(this.lblRentDate);
            this.pnlHeaderCard.Controls.Add(this.cboCustomer);
            this.pnlHeaderCard.Controls.Add(this.lblCustomer);
            this.pnlHeaderCard.Controls.Add(this.txtOrderCode);
            this.pnlHeaderCard.Controls.Add(this.lblOrderCode);
            this.pnlHeaderCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderCard.Location = new System.Drawing.Point(0, 0);
            this.pnlHeaderCard.Name = "pnlHeaderCard";
            this.pnlHeaderCard.Size = new System.Drawing.Size(1040, 88);
            this.pnlHeaderCard.TabIndex = 0;
            // 
            // lblDayCount
            // 
            this.lblDayCount.AutoSize = true;
            this.lblDayCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDayCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.lblDayCount.Location = new System.Drawing.Point(822, 62);
            this.lblDayCount.Name = "lblDayCount";
            this.lblDayCount.Size = new System.Drawing.Size(141, 15);
            this.lblDayCount.TabIndex = 10;
            this.lblDayCount.Text = "Số ngày dự kiến: 3 ngày";
            // 
            // cboPaymentMethod
            // 
            this.cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboPaymentMethod.FormattingEnabled = true;
            this.cboPaymentMethod.Items.AddRange(new object[] {
            "Tiền mặt",
            "Chuyển khoản"});
            this.cboPaymentMethod.Location = new System.Drawing.Point(822, 32);
            this.cboPaymentMethod.Name = "cboPaymentMethod";
            this.cboPaymentMethod.Size = new System.Drawing.Size(198, 24);
            this.cboPaymentMethod.TabIndex = 9;
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPaymentMethod.Location = new System.Drawing.Point(822, 12);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(134, 15);
            this.lblPaymentMethod.TabIndex = 8;
            this.lblPaymentMethod.Text = "Phương thức thu cọc";
            // 
            // dtpExpectedReturnDate
            // 
            this.dtpExpectedReturnDate.CustomFormat = "dd/MM/yyyy";
            this.dtpExpectedReturnDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpExpectedReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpExpectedReturnDate.Location = new System.Drawing.Point(664, 32);
            this.dtpExpectedReturnDate.Name = "dtpExpectedReturnDate";
            this.dtpExpectedReturnDate.Size = new System.Drawing.Size(142, 24);
            this.dtpExpectedReturnDate.TabIndex = 7;
            this.dtpExpectedReturnDate.ValueChanged += new System.EventHandler(this.RentalDates_ValueChanged);
            // 
            // lblExpectedReturnDate
            // 
            this.lblExpectedReturnDate.AutoSize = true;
            this.lblExpectedReturnDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblExpectedReturnDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblExpectedReturnDate.Location = new System.Drawing.Point(664, 12);
            this.lblExpectedReturnDate.Name = "lblExpectedReturnDate";
            this.lblExpectedReturnDate.Size = new System.Drawing.Size(92, 15);
            this.lblExpectedReturnDate.TabIndex = 6;
            this.lblExpectedReturnDate.Text = "Ngày hẹn trả *";
            // 
            // dtpRentDate
            // 
            this.dtpRentDate.CustomFormat = "dd/MM/yyyy";
            this.dtpRentDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpRentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRentDate.Location = new System.Drawing.Point(506, 32);
            this.dtpRentDate.Name = "dtpRentDate";
            this.dtpRentDate.Size = new System.Drawing.Size(142, 24);
            this.dtpRentDate.TabIndex = 5;
            this.dtpRentDate.ValueChanged += new System.EventHandler(this.RentalDates_ValueChanged);
            // 
            // lblRentDate
            // 
            this.lblRentDate.AutoSize = true;
            this.lblRentDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRentDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblRentDate.Location = new System.Drawing.Point(506, 12);
            this.lblRentDate.Name = "lblRentDate";
            this.lblRentDate.Size = new System.Drawing.Size(76, 15);
            this.lblRentDate.TabIndex = 4;
            this.lblRentDate.Text = "Ngày thuê *";
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(206, 32);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(284, 24);
            this.cboCustomer.TabIndex = 3;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblCustomer.Location = new System.Drawing.Point(206, 12);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(86, 15);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Khách hàng *";
            // 
            // txtOrderCode
            // 
            this.txtOrderCode.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtOrderCode.Location = new System.Drawing.Point(16, 32);
            this.txtOrderCode.Name = "txtOrderCode";
            this.txtOrderCode.Size = new System.Drawing.Size(174, 22);
            this.txtOrderCode.TabIndex = 1;
            // 
            // lblOrderCode
            // 
            this.lblOrderCode.AutoSize = true;
            this.lblOrderCode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOrderCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblOrderCode.Location = new System.Drawing.Point(16, 12);
            this.lblOrderCode.Name = "lblOrderCode";
            this.lblOrderCode.Size = new System.Drawing.Size(96, 15);
            this.lblOrderCode.TabIndex = 0;
            this.lblOrderCode.Text = "Mã phiếu thuê *";
            // 
            // pnlTopSpacer
            // 
            this.pnlTopSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopSpacer.Location = new System.Drawing.Point(0, 88);
            this.pnlTopSpacer.Name = "pnlTopSpacer";
            this.pnlTopSpacer.Size = new System.Drawing.Size(1040, 12);
            this.pnlTopSpacer.TabIndex = 1;
            // 
            // pnlCatalogCard
            // 
            this.pnlCatalogCard.BackColor = System.Drawing.Color.White;
            this.pnlCatalogCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCatalogCard.Controls.Add(this.dgvAvailable);
            this.pnlCatalogCard.Controls.Add(this.pnlAddBar);
            this.pnlCatalogCard.Controls.Add(this.pnlCatalogFilter);
            this.pnlCatalogCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCatalogCard.Location = new System.Drawing.Point(0, 100);
            this.pnlCatalogCard.Name = "pnlCatalogCard";
            this.pnlCatalogCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCatalogCard.Size = new System.Drawing.Size(578, 550);
            this.pnlCatalogCard.TabIndex = 2;
            // 
            // dgvAvailable
            // 
            this.dgvAvailable.AllowUserToAddRows = false;
            this.dgvAvailable.AllowUserToDeleteRows = false;
            this.dgvAvailable.AllowUserToResizeRows = false;
            availAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            availAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            availAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            availAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            availAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            availAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvAvailable.AlternatingRowsDefaultCellStyle = availAltStyle;
            this.dgvAvailable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAvailable.BackgroundColor = System.Drawing.Color.White;
            this.dgvAvailable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvAvailable.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAvailable.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            availHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            availHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            availHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            availHeaderStyle.ForeColor = System.Drawing.Color.White;
            availHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            availHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            availHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            availHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAvailable.ColumnHeadersDefaultCellStyle = availHeaderStyle;
            this.dgvAvailable.ColumnHeadersHeight = 40;
            this.dgvAvailable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAvailable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAvailCode,
            this.colAvailName,
            this.colAvailRate,
            this.colAvailDeposit,
            this.colAvailQty});
            availDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            availDefStyle.BackColor = System.Drawing.Color.White;
            availDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            availDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            availDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            availDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            availDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            availDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAvailable.DefaultCellStyle = availDefStyle;
            this.dgvAvailable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAvailable.EnableHeadersVisualStyles = false;
            this.dgvAvailable.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvAvailable.Location = new System.Drawing.Point(12, 80);
            this.dgvAvailable.MultiSelect = false;
            this.dgvAvailable.Name = "dgvAvailable";
            this.dgvAvailable.ReadOnly = true;
            this.dgvAvailable.RowHeadersVisible = false;
            this.dgvAvailable.RowTemplate.Height = 36;
            this.dgvAvailable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAvailable.Size = new System.Drawing.Size(552, 394);
            this.dgvAvailable.TabIndex = 1;
            this.dgvAvailable.SelectionChanged += new System.EventHandler(this.dgvAvailable_SelectionChanged);
            // 
            // colAvailCode
            // 
            this.colAvailCode.DataPropertyName = "Code";
            this.colAvailCode.FillWeight = 16F;
            this.colAvailCode.HeaderText = "Mã TB";
            this.colAvailCode.Name = "colAvailCode";
            this.colAvailCode.ReadOnly = true;
            // 
            // colAvailName
            // 
            this.colAvailName.DataPropertyName = "Name";
            this.colAvailName.FillWeight = 32F;
            this.colAvailName.HeaderText = "Tên thiết bị";
            this.colAvailName.Name = "colAvailName";
            this.colAvailName.ReadOnly = true;
            // 
            // colAvailRate
            // 
            this.colAvailRate.DataPropertyName = "DailyRate";
            availRateStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            availRateStyle.Format = "N0";
            this.colAvailRate.DefaultCellStyle = availRateStyle;
            this.colAvailRate.FillWeight = 18F;
            this.colAvailRate.HeaderText = "Giá/ngày";
            this.colAvailRate.Name = "colAvailRate";
            this.colAvailRate.ReadOnly = true;
            // 
            // colAvailDeposit
            // 
            this.colAvailDeposit.DataPropertyName = "DepositAmount";
            availDepStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            availDepStyle.Format = "N0";
            this.colAvailDeposit.DefaultCellStyle = availDepStyle;
            this.colAvailDeposit.FillWeight = 20F;
            this.colAvailDeposit.HeaderText = "Cọc/cái";
            this.colAvailDeposit.Name = "colAvailDeposit";
            this.colAvailDeposit.ReadOnly = true;
            // 
            // colAvailQty
            // 
            this.colAvailQty.DataPropertyName = "AvailableQty";
            availQtyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colAvailQty.DefaultCellStyle = availQtyStyle;
            this.colAvailQty.FillWeight = 14F;
            this.colAvailQty.HeaderText = "Sẵn có";
            this.colAvailQty.Name = "colAvailQty";
            this.colAvailQty.ReadOnly = true;
            // 
            // pnlAddBar
            // 
            this.pnlAddBar.Controls.Add(this.btnAddToCart);
            this.pnlAddBar.Controls.Add(this.txtItemNote);
            this.pnlAddBar.Controls.Add(this.lblItemNote);
            this.pnlAddBar.Controls.Add(this.nudRentQty);
            this.pnlAddBar.Controls.Add(this.lblRentQty);
            this.pnlAddBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAddBar.Location = new System.Drawing.Point(12, 474);
            this.pnlAddBar.Name = "pnlAddBar";
            this.pnlAddBar.Size = new System.Drawing.Size(552, 62);
            this.pnlAddBar.TabIndex = 2;
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnAddToCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddToCart.FlatAppearance.BorderSize = 0;
            this.btnAddToCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(392, 20);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(156, 36);
            this.btnAddToCart.TabIndex = 4;
            this.btnAddToCart.Text = "+ Thêm vào phiếu";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // txtItemNote
            // 
            this.txtItemNote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtItemNote.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtItemNote.Location = new System.Drawing.Point(108, 26);
            this.txtItemNote.Name = "txtItemNote";
            this.txtItemNote.PlaceholderText = "Ghi chú phụ kiện kèm theo...";
            this.txtItemNote.Size = new System.Drawing.Size(272, 24);
            this.txtItemNote.TabIndex = 3;
            // 
            // lblItemNote
            // 
            this.lblItemNote.AutoSize = true;
            this.lblItemNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblItemNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblItemNote.Location = new System.Drawing.Point(108, 6);
            this.lblItemNote.Name = "lblItemNote";
            this.lblItemNote.Size = new System.Drawing.Size(51, 15);
            this.lblItemNote.TabIndex = 2;
            this.lblItemNote.Text = "Ghi chú";
            // 
            // nudRentQty
            // 
            this.nudRentQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.nudRentQty.Location = new System.Drawing.Point(4, 26);
            this.nudRentQty.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudRentQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudRentQty.Name = "nudRentQty";
            this.nudRentQty.Size = new System.Drawing.Size(92, 24);
            this.nudRentQty.TabIndex = 1;
            this.nudRentQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblRentQty
            // 
            this.lblRentQty.AutoSize = true;
            this.lblRentQty.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRentQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblRentQty.Location = new System.Drawing.Point(4, 6);
            this.lblRentQty.Name = "lblRentQty";
            this.lblRentQty.Size = new System.Drawing.Size(58, 15);
            this.lblRentQty.TabIndex = 0;
            this.lblRentQty.Text = "Số lượng";
            // 
            // pnlCatalogFilter
            // 
            this.pnlCatalogFilter.Controls.Add(this.btnSearchAvail);
            this.pnlCatalogFilter.Controls.Add(this.txtSearchAvail);
            this.pnlCatalogFilter.Controls.Add(this.lblCatalogTitle);
            this.pnlCatalogFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCatalogFilter.Location = new System.Drawing.Point(12, 12);
            this.pnlCatalogFilter.Name = "pnlCatalogFilter";
            this.pnlCatalogFilter.Size = new System.Drawing.Size(552, 68);
            this.pnlCatalogFilter.TabIndex = 0;
            // 
            // btnSearchAvail
            // 
            this.btnSearchAvail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchAvail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSearchAvail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchAvail.FlatAppearance.BorderSize = 0;
            this.btnSearchAvail.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnSearchAvail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchAvail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearchAvail.ForeColor = System.Drawing.Color.White;
            this.btnSearchAvail.Location = new System.Drawing.Point(466, 25);
            this.btnSearchAvail.Name = "btnSearchAvail";
            this.btnSearchAvail.Size = new System.Drawing.Size(82, 36);
            this.btnSearchAvail.TabIndex = 2;
            this.btnSearchAvail.Text = "Tìm";
            this.btnSearchAvail.UseVisualStyleBackColor = false;
            this.btnSearchAvail.Click += new System.EventHandler(this.btnSearchAvail_Click);
            // 
            // txtSearchAvail
            // 
            this.txtSearchAvail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchAvail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearchAvail.Location = new System.Drawing.Point(2, 31);
            this.txtSearchAvail.Name = "txtSearchAvail";
            this.txtSearchAvail.PlaceholderText = "Lọc nhanh thiết bị sẵn sàng theo mã hoặc tên...";
            this.txtSearchAvail.Size = new System.Drawing.Size(454, 24);
            this.txtSearchAvail.TabIndex = 1;
            this.txtSearchAvail.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchAvail_KeyDown);
            // 
            // lblCatalogTitle
            // 
            this.lblCatalogTitle.AutoSize = true;
            this.lblCatalogTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCatalogTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCatalogTitle.Location = new System.Drawing.Point(2, 2);
            this.lblCatalogTitle.Name = "lblCatalogTitle";
            this.lblCatalogTitle.Size = new System.Drawing.Size(216, 19);
            this.lblCatalogTitle.TabIndex = 0;
            this.lblCatalogTitle.Text = "1. Chọn Thiết bị đang sẵn sàng";
            // 
            // pnlMidSpacer
            // 
            this.pnlMidSpacer.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlMidSpacer.Location = new System.Drawing.Point(578, 100);
            this.pnlMidSpacer.Name = "pnlMidSpacer";
            this.pnlMidSpacer.Size = new System.Drawing.Size(12, 550);
            this.pnlMidSpacer.TabIndex = 3;
            // 
            // pnlCartCard
            // 
            this.pnlCartCard.BackColor = System.Drawing.Color.White;
            this.pnlCartCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCartCard.Controls.Add(this.dgvCart);
            this.pnlCartCard.Controls.Add(this.pnlCartFooter);
            this.pnlCartCard.Controls.Add(this.lblCartTitle);
            this.pnlCartCard.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlCartCard.Location = new System.Drawing.Point(590, 100);
            this.pnlCartCard.Name = "pnlCartCard";
            this.pnlCartCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCartCard.Size = new System.Drawing.Size(450, 550);
            this.pnlCartCard.TabIndex = 4;
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.AllowUserToResizeRows = false;
            cartAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            cartAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cartAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            cartAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            cartAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            cartAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvCart.AlternatingRowsDefaultCellStyle = cartAltStyle;
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvCart.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCart.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            cartHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cartHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            cartHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            cartHeaderStyle.ForeColor = System.Drawing.Color.White;
            cartHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            cartHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            cartHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            cartHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCart.ColumnHeadersDefaultCellStyle = cartHeaderStyle;
            this.dgvCart.ColumnHeadersHeight = 40;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCartCode,
            this.colCartName,
            this.colCartQty,
            this.colCartRate,
            this.colCartTotalDeposit});
            cartDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cartDefStyle.BackColor = System.Drawing.Color.White;
            cartDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cartDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            cartDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            cartDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            cartDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            cartDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCart.DefaultCellStyle = cartDefStyle;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.EnableHeadersVisualStyles = false;
            this.dgvCart.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvCart.Location = new System.Drawing.Point(12, 40);
            this.dgvCart.MultiSelect = false;
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowTemplate.Height = 36;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(424, 278);
            this.dgvCart.TabIndex = 1;
            // 
            // colCartCode
            // 
            this.colCartCode.DataPropertyName = "Code";
            this.colCartCode.FillWeight = 18F;
            this.colCartCode.HeaderText = "Mã TB";
            this.colCartCode.Name = "colCartCode";
            this.colCartCode.ReadOnly = true;
            // 
            // colCartName
            // 
            this.colCartName.DataPropertyName = "Name";
            this.colCartName.FillWeight = 34F;
            this.colCartName.HeaderText = "Thiết bị";
            this.colCartName.Name = "colCartName";
            this.colCartName.ReadOnly = true;
            // 
            // colCartQty
            // 
            this.colCartQty.DataPropertyName = "Quantity";
            cartQtyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colCartQty.DefaultCellStyle = cartQtyStyle;
            this.colCartQty.FillWeight = 10F;
            this.colCartQty.HeaderText = "SL";
            this.colCartQty.Name = "colCartQty";
            this.colCartQty.ReadOnly = true;
            // 
            // colCartRate
            // 
            this.colCartRate.DataPropertyName = "DailyRate";
            cartRateStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            cartRateStyle.Format = "N0";
            this.colCartRate.DefaultCellStyle = cartRateStyle;
            this.colCartRate.FillWeight = 18F;
            this.colCartRate.HeaderText = "Đơn giá";
            this.colCartRate.Name = "colCartRate";
            this.colCartRate.ReadOnly = true;
            // 
            // colCartTotalDeposit
            // 
            this.colCartTotalDeposit.DataPropertyName = "TotalDeposit";
            cartDepStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            cartDepStyle.Format = "N0";
            this.colCartTotalDeposit.DefaultCellStyle = cartDepStyle;
            this.colCartTotalDeposit.FillWeight = 20F;
            this.colCartTotalDeposit.HeaderText = "Thành cọc";
            this.colCartTotalDeposit.Name = "colCartTotalDeposit";
            this.colCartTotalDeposit.ReadOnly = true;
            // 
            // pnlCartFooter
            // 
            this.pnlCartFooter.Controls.Add(this.btnSaveRental);
            this.pnlCartFooter.Controls.Add(this.txtPaymentNote);
            this.pnlCartFooter.Controls.Add(this.lblPaymentNote);
            this.pnlCartFooter.Controls.Add(this.lblSummaryEstimate);
            this.pnlCartFooter.Controls.Add(this.lblSummaryDeposit);
            this.pnlCartFooter.Controls.Add(this.btnClearCart);
            this.pnlCartFooter.Controls.Add(this.btnRemoveItem);
            this.pnlCartFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCartFooter.Location = new System.Drawing.Point(12, 318);
            this.pnlCartFooter.Name = "pnlCartFooter";
            this.pnlCartFooter.Size = new System.Drawing.Size(424, 218);
            this.pnlCartFooter.TabIndex = 2;
            // 
            // btnSaveRental
            // 
            this.btnSaveRental.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnSaveRental.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveRental.FlatAppearance.BorderSize = 0;
            this.btnSaveRental.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.btnSaveRental.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveRental.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveRental.ForeColor = System.Drawing.Color.White;
            this.btnSaveRental.Location = new System.Drawing.Point(4, 170);
            this.btnSaveRental.Name = "btnSaveRental";
            this.btnSaveRental.Size = new System.Drawing.Size(416, 42);
            this.btnSaveRental.TabIndex = 6;
            this.btnSaveRental.Text = "Lập phiếu thuê && Ghi nhận tiền cọc";
            this.btnSaveRental.UseVisualStyleBackColor = false;
            this.btnSaveRental.Click += new System.EventHandler(this.btnSaveRental_Click);
            // 
            // txtPaymentNote
            // 
            this.txtPaymentNote.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPaymentNote.Location = new System.Drawing.Point(4, 134);
            this.txtPaymentNote.Name = "txtPaymentNote";
            this.txtPaymentNote.PlaceholderText = "Ví dụ: Thu cọc chuyển khoản Vietcombank...";
            this.txtPaymentNote.Size = new System.Drawing.Size(416, 24);
            this.txtPaymentNote.TabIndex = 5;
            // 
            // lblPaymentNote
            // 
            this.lblPaymentNote.AutoSize = true;
            this.lblPaymentNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPaymentNote.Location = new System.Drawing.Point(4, 114);
            this.lblPaymentNote.Name = "lblPaymentNote";
            this.lblPaymentNote.Size = new System.Drawing.Size(113, 15);
            this.lblPaymentNote.TabIndex = 4;
            this.lblPaymentNote.Text = "Ghi chú thanh toán";
            // 
            // lblSummaryEstimate
            // 
            this.lblSummaryEstimate.AutoSize = true;
            this.lblSummaryEstimate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSummaryEstimate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSummaryEstimate.Location = new System.Drawing.Point(4, 84);
            this.lblSummaryEstimate.Name = "lblSummaryEstimate";
            this.lblSummaryEstimate.Size = new System.Drawing.Size(216, 17);
            this.lblSummaryEstimate.TabIndex = 3;
            this.lblSummaryEstimate.Text = "Tiền thuê dự kiến (3 ngày): 0 đ";
            // 
            // lblSummaryDeposit
            // 
            this.lblSummaryDeposit.AutoSize = true;
            this.lblSummaryDeposit.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblSummaryDeposit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.lblSummaryDeposit.Location = new System.Drawing.Point(4, 56);
            this.lblSummaryDeposit.Name = "lblSummaryDeposit";
            this.lblSummaryDeposit.Size = new System.Drawing.Size(215, 20);
            this.lblSummaryDeposit.TabIndex = 2;
            this.lblSummaryDeposit.Text = "Tổng tiền cọc thu ngay: 0 đ";
            // 
            // btnClearCart
            // 
            this.btnClearCart.BackColor = System.Drawing.Color.White;
            this.btnClearCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearCart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnClearCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnClearCart.Location = new System.Drawing.Point(140, 8);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(120, 36);
            this.btnClearCart.TabIndex = 1;
            this.btnClearCart.Text = "Xóa giỏ thiết bị";
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.Location = new System.Drawing.Point(4, 8);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(128, 36);
            this.btnRemoveItem.TabIndex = 0;
            this.btnRemoveItem.Text = "Xóa dòng chọn";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // lblCartTitle
            // 
            this.lblCartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCartTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCartTitle.Location = new System.Drawing.Point(12, 12);
            this.lblCartTitle.Name = "lblCartTitle";
            this.lblCartTitle.Size = new System.Drawing.Size(424, 28);
            this.lblCartTitle.TabIndex = 0;
            this.lblCartTitle.Text = "2. Chi tiết Thiết bị trong Phiếu thuê";
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // frmCreateRental
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1040, 650);
            this.Controls.Add(this.pnlCatalogCard);
            this.Controls.Add(this.pnlMidSpacer);
            this.Controls.Add(this.pnlCartCard);
            this.Controls.Add(this.pnlTopSpacer);
            this.Controls.Add(this.pnlHeaderCard);
            this.Name = "frmCreateRental";
            this.Text = "Lập Phiếu thuê thiết bị";
            this.Load += new System.EventHandler(this.frmCreateRental_Load);
            this.pnlHeaderCard.ResumeLayout(false);
            this.pnlHeaderCard.PerformLayout();
            this.pnlCatalogCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailable)).EndInit();
            this.pnlAddBar.ResumeLayout(false);
            this.pnlAddBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRentQty)).EndInit();
            this.pnlCatalogFilter.ResumeLayout(false);
            this.pnlCatalogFilter.PerformLayout();
            this.pnlCartCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlCartFooter.ResumeLayout(false);
            this.pnlCartFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeaderCard;
        private System.Windows.Forms.Label lblOrderCode;
        private System.Windows.Forms.TextBox txtOrderCode;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Label lblRentDate;
        private System.Windows.Forms.DateTimePicker dtpRentDate;
        private System.Windows.Forms.Label lblExpectedReturnDate;
        private System.Windows.Forms.DateTimePicker dtpExpectedReturnDate;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cboPaymentMethod;
        private System.Windows.Forms.Label lblDayCount;
        private System.Windows.Forms.Panel pnlTopSpacer;
        private System.Windows.Forms.Panel pnlCatalogCard;
        private System.Windows.Forms.Panel pnlCatalogFilter;
        private System.Windows.Forms.Label lblCatalogTitle;
        private System.Windows.Forms.TextBox txtSearchAvail;
        private System.Windows.Forms.Button btnSearchAvail;
        private System.Windows.Forms.DataGridView dgvAvailable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailDeposit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailQty;
        private System.Windows.Forms.Panel pnlAddBar;
        private System.Windows.Forms.Label lblRentQty;
        private System.Windows.Forms.NumericUpDown nudRentQty;
        private System.Windows.Forms.Label lblItemNote;
        private System.Windows.Forms.TextBox txtItemNote;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Panel pnlMidSpacer;
        private System.Windows.Forms.Panel pnlCartCard;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartTotalDeposit;
        private System.Windows.Forms.Panel pnlCartFooter;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.Label lblSummaryDeposit;
        private System.Windows.Forms.Label lblSummaryEstimate;
        private System.Windows.Forms.Label lblPaymentNote;
        private System.Windows.Forms.TextBox txtPaymentNote;
        private System.Windows.Forms.Button btnSaveRental;
        private System.Windows.Forms.ErrorProvider errProvider;
    }
}
