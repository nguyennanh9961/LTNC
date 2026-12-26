namespace EquipmentRental.UI.Forms
{
    partial class frmReturnRental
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
            System.Windows.Forms.DataGridViewCellStyle ordHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ordAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ordDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ordDate1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ordDate2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ordDepStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ordStatusStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle detHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle detAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle detDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle detQtyStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle detRateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle detDamageStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlOrdersCard = new System.Windows.Forms.Panel();
            this.dgvActiveOrders = new System.Windows.Forms.DataGridView();
            this.colOrdCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdRentDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdExpectedReturn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdDeposit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdEquipment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlOrdersFilter = new System.Windows.Forms.Panel();
            this.btnOrderSearch = new System.Windows.Forms.Button();
            this.cboOrderStatusFilter = new System.Windows.Forms.ComboBox();
            this.txtOrderSearch = new System.Windows.Forms.TextBox();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.pnlTopSpacer = new System.Windows.Forms.Panel();
            this.pnlDetailsCard = new System.Windows.Forms.Panel();
            this.dgvOrderDetails = new System.Windows.Forms.DataGridView();
            this.colDetCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDamageFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetailNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDetailsHint = new System.Windows.Forms.Label();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.pnlMidSpacer = new System.Windows.Forms.Panel();
            this.pnlSettlementCard = new System.Windows.Forms.Panel();
            this.btnConfirmReturn = new System.Windows.Forms.Button();
            this.txtReturnNote = new System.Windows.Forms.TextBox();
            this.lblReturnNote = new System.Windows.Forms.Label();
            this.cboReturnPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblReturnPaymentMethod = new System.Windows.Forms.Label();
            this.pnlNetBanner = new System.Windows.Forms.Panel();
            this.lblNetAmount = new System.Windows.Forms.Label();
            this.lblNetAction = new System.Windows.Forms.Label();
            this.lblCalcDeposit = new System.Windows.Forms.Label();
            this.lblCalcGrandTotal = new System.Windows.Forms.Label();
            this.lblCalcDamageFee = new System.Windows.Forms.Label();
            this.lblCalcOverdueFee = new System.Windows.Forms.Label();
            this.lblCalcBaseRent = new System.Windows.Forms.Label();
            this.lblCalcDays = new System.Windows.Forms.Label();
            this.dtpActualReturnDate = new System.Windows.Forms.DateTimePicker();
            this.lblActualReturnDate = new System.Windows.Forms.Label();
            this.lblSettlementTitle = new System.Windows.Forms.Label();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlOrdersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveOrders)).BeginInit();
            this.pnlOrdersFilter.SuspendLayout();
            this.pnlDetailsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).BeginInit();
            this.pnlSettlementCard.SuspendLayout();
            this.pnlNetBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlOrdersCard
            // 
            this.pnlOrdersCard.BackColor = System.Drawing.Color.White;
            this.pnlOrdersCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrdersCard.Controls.Add(this.dgvActiveOrders);
            this.pnlOrdersCard.Controls.Add(this.pnlOrdersFilter);
            this.pnlOrdersCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrdersCard.Location = new System.Drawing.Point(0, 0);
            this.pnlOrdersCard.Name = "pnlOrdersCard";
            this.pnlOrdersCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlOrdersCard.Size = new System.Drawing.Size(1040, 232);
            this.pnlOrdersCard.TabIndex = 0;
            // 
            // dgvActiveOrders
            // 
            this.dgvActiveOrders.AllowUserToAddRows = false;
            this.dgvActiveOrders.AllowUserToDeleteRows = false;
            this.dgvActiveOrders.AllowUserToResizeRows = false;
            ordAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            ordAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            ordAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            ordAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            ordAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            ordAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvActiveOrders.AlternatingRowsDefaultCellStyle = ordAltStyle;
            this.dgvActiveOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActiveOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvActiveOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvActiveOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvActiveOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            ordHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            ordHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            ordHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            ordHeaderStyle.ForeColor = System.Drawing.Color.White;
            ordHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            ordHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            ordHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            ordHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvActiveOrders.ColumnHeadersDefaultCellStyle = ordHeaderStyle;
            this.dgvActiveOrders.ColumnHeadersHeight = 40;
            this.dgvActiveOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvActiveOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrdCode,
            this.colOrdCustomer,
            this.colOrdPhone,
            this.colOrdRentDate,
            this.colOrdExpectedReturn,
            this.colOrdDeposit,
            this.colOrdEquipment,
            this.colOrderStatus});
            ordDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            ordDefStyle.BackColor = System.Drawing.Color.White;
            ordDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            ordDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            ordDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            ordDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            ordDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            ordDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvActiveOrders.DefaultCellStyle = ordDefStyle;
            this.dgvActiveOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvActiveOrders.EnableHeadersVisualStyles = false;
            this.dgvActiveOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvActiveOrders.Location = new System.Drawing.Point(12, 54);
            this.dgvActiveOrders.MultiSelect = false;
            this.dgvActiveOrders.Name = "dgvActiveOrders";
            this.dgvActiveOrders.ReadOnly = true;
            this.dgvActiveOrders.RowHeadersVisible = false;
            this.dgvActiveOrders.RowTemplate.Height = 36;
            this.dgvActiveOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActiveOrders.Size = new System.Drawing.Size(1014, 164);
            this.dgvActiveOrders.TabIndex = 1;
            this.dgvActiveOrders.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvActiveOrders_CellFormatting);
            this.dgvActiveOrders.SelectionChanged += new System.EventHandler(this.dgvActiveOrders_SelectionChanged);
            // 
            // colOrdCode
            // 
            this.colOrdCode.DataPropertyName = "OrderCode";
            this.colOrdCode.FillWeight = 14F;
            this.colOrdCode.HeaderText = "Mã phiếu";
            this.colOrdCode.Name = "colOrdCode";
            this.colOrdCode.ReadOnly = true;
            // 
            // colOrdCustomer
            // 
            this.colOrdCustomer.DataPropertyName = "CustomerName";
            this.colOrdCustomer.FillWeight = 20F;
            this.colOrdCustomer.HeaderText = "Khách hàng";
            this.colOrdCustomer.Name = "colOrdCustomer";
            this.colOrdCustomer.ReadOnly = true;
            // 
            // colOrdPhone
            // 
            this.colOrdPhone.DataPropertyName = "CustomerPhone";
            this.colOrdPhone.FillWeight = 12F;
            this.colOrdPhone.HeaderText = "SĐT";
            this.colOrdPhone.Name = "colOrdPhone";
            this.colOrdPhone.ReadOnly = true;
            // 
            // colOrdRentDate
            // 
            this.colOrdRentDate.DataPropertyName = "RentDate";
            ordDate1.Format = "dd/MM/yyyy";
            this.colOrdRentDate.DefaultCellStyle = ordDate1;
            this.colOrdRentDate.FillWeight = 11F;
            this.colOrdRentDate.HeaderText = "Ngày thuê";
            this.colOrdRentDate.Name = "colOrdRentDate";
            this.colOrdRentDate.ReadOnly = true;
            // 
            // colOrdExpectedReturn
            // 
            this.colOrdExpectedReturn.DataPropertyName = "ExpectedReturnDate";
            ordDate2.Format = "dd/MM/yyyy";
            this.colOrdExpectedReturn.DefaultCellStyle = ordDate2;
            this.colOrdExpectedReturn.FillWeight = 11F;
            this.colOrdExpectedReturn.HeaderText = "Hẹn trả";
            this.colOrdExpectedReturn.Name = "colOrdExpectedReturn";
            this.colOrdExpectedReturn.ReadOnly = true;
            // 
            // colOrdDeposit
            // 
            this.colOrdDeposit.DataPropertyName = "TotalDeposit";
            ordDepStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            ordDepStyle.Format = "N0";
            this.colOrdDeposit.DefaultCellStyle = ordDepStyle;
            this.colOrdDeposit.FillWeight = 13F;
            this.colOrdDeposit.HeaderText = "Tiền cọc";
            this.colOrdDeposit.Name = "colOrdDeposit";
            this.colOrdDeposit.ReadOnly = true;
            // 
            // colOrdEquipment
            // 
            this.colOrdEquipment.DataPropertyName = "EquipmentSummary";
            this.colOrdEquipment.FillWeight = 24F;
            this.colOrdEquipment.HeaderText = "Thiết bị";
            this.colOrdEquipment.Name = "colOrdEquipment";
            this.colOrdEquipment.ReadOnly = true;
            // 
            // colOrderStatus
            // 
            this.colOrderStatus.DataPropertyName = "Status";
            ordStatusStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colOrderStatus.DefaultCellStyle = ordStatusStyle;
            this.colOrderStatus.FillWeight = 11F;
            this.colOrderStatus.HeaderText = "Trạng thái";
            this.colOrderStatus.Name = "colOrderStatus";
            this.colOrderStatus.ReadOnly = true;
            // 
            // pnlOrdersFilter
            // 
            this.pnlOrdersFilter.Controls.Add(this.btnOrderSearch);
            this.pnlOrdersFilter.Controls.Add(this.cboOrderStatusFilter);
            this.pnlOrdersFilter.Controls.Add(this.txtOrderSearch);
            this.pnlOrdersFilter.Controls.Add(this.lblOrdersTitle);
            this.pnlOrdersFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrdersFilter.Location = new System.Drawing.Point(12, 12);
            this.pnlOrdersFilter.Name = "pnlOrdersFilter";
            this.pnlOrdersFilter.Size = new System.Drawing.Size(1014, 42);
            this.pnlOrdersFilter.TabIndex = 0;
            // 
            // btnOrderSearch
            // 
            this.btnOrderSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOrderSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnOrderSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOrderSearch.FlatAppearance.BorderSize = 0;
            this.btnOrderSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnOrderSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOrderSearch.ForeColor = System.Drawing.Color.White;
            this.btnOrderSearch.Location = new System.Drawing.Point(924, 1);
            this.btnOrderSearch.Name = "btnOrderSearch";
            this.btnOrderSearch.Size = new System.Drawing.Size(88, 36);
            this.btnOrderSearch.TabIndex = 3;
            this.btnOrderSearch.Text = "Tìm phiếu";
            this.btnOrderSearch.UseVisualStyleBackColor = false;
            this.btnOrderSearch.Click += new System.EventHandler(this.btnOrderSearch_Click);
            // 
            // cboOrderStatusFilter
            // 
            this.cboOrderStatusFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboOrderStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOrderStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboOrderStatusFilter.FormattingEnabled = true;
            this.cboOrderStatusFilter.Items.AddRange(new object[] {
            "Tất cả",
            "Đang thuê",
            "Quá hạn"});
            this.cboOrderStatusFilter.Location = new System.Drawing.Point(772, 5);
            this.cboOrderStatusFilter.Name = "cboOrderStatusFilter";
            this.cboOrderStatusFilter.Size = new System.Drawing.Size(142, 24);
            this.cboOrderStatusFilter.TabIndex = 2;
            this.cboOrderStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cboOrderStatusFilter_SelectedIndexChanged);
            // 
            // txtOrderSearch
            // 
            this.txtOrderSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOrderSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtOrderSearch.Location = new System.Drawing.Point(310, 5);
            this.txtOrderSearch.Name = "txtOrderSearch";
            this.txtOrderSearch.PlaceholderText = "Tìm mã phiếu, tên khách hàng hoặc SĐT...";
            this.txtOrderSearch.Size = new System.Drawing.Size(452, 24);
            this.txtOrderSearch.TabIndex = 1;
            this.txtOrderSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtOrderSearch_KeyDown);
            // 
            // lblOrdersTitle
            // 
            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblOrdersTitle.Location = new System.Drawing.Point(2, 7);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(280, 19);
            this.lblOrdersTitle.TabIndex = 0;
            this.lblOrdersTitle.Text = "1. Chọn Phiếu đang thuê cần hoàn trả";
            // 
            // pnlTopSpacer
            // 
            this.pnlTopSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopSpacer.Location = new System.Drawing.Point(0, 232);
            this.pnlTopSpacer.Name = "pnlTopSpacer";
            this.pnlTopSpacer.Size = new System.Drawing.Size(1040, 12);
            this.pnlTopSpacer.TabIndex = 1;
            // 
            // pnlDetailsCard
            // 
            this.pnlDetailsCard.BackColor = System.Drawing.Color.White;
            this.pnlDetailsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetailsCard.Controls.Add(this.dgvOrderDetails);
            this.pnlDetailsCard.Controls.Add(this.lblDetailsHint);
            this.pnlDetailsCard.Controls.Add(this.lblDetailsTitle);
            this.pnlDetailsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDetailsCard.Location = new System.Drawing.Point(0, 244);
            this.pnlDetailsCard.Name = "pnlDetailsCard";
            this.pnlDetailsCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlDetailsCard.Size = new System.Drawing.Size(648, 406);
            this.pnlDetailsCard.TabIndex = 2;
            // 
            // dgvOrderDetails
            // 
            this.dgvOrderDetails.AllowUserToAddRows = false;
            this.dgvOrderDetails.AllowUserToDeleteRows = false;
            this.dgvOrderDetails.AllowUserToResizeRows = false;
            detAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            detAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            detAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            detAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            detAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            detAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvOrderDetails.AlternatingRowsDefaultCellStyle = detAltStyle;
            this.dgvOrderDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvOrderDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOrderDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            detHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            detHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            detHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            detHeaderStyle.ForeColor = System.Drawing.Color.White;
            detHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            detHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            detHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            detHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrderDetails.ColumnHeadersDefaultCellStyle = detHeaderStyle;
            this.dgvOrderDetails.ColumnHeadersHeight = 40;
            this.dgvOrderDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrderDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDetCode,
            this.colDetName,
            this.colDetQty,
            this.colDetRate,
            this.colDamageFee,
            this.colDetailNote});
            detDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            detDefStyle.BackColor = System.Drawing.Color.White;
            detDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            detDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            detDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            detDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            detDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            detDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOrderDetails.DefaultCellStyle = detDefStyle;
            this.dgvOrderDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderDetails.EnableHeadersVisualStyles = false;
            this.dgvOrderDetails.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvOrderDetails.Location = new System.Drawing.Point(12, 60);
            this.dgvOrderDetails.MultiSelect = false;
            this.dgvOrderDetails.Name = "dgvOrderDetails";
            this.dgvOrderDetails.RowHeadersVisible = false;
            this.dgvOrderDetails.RowTemplate.Height = 36;
            this.dgvOrderDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderDetails.Size = new System.Drawing.Size(622, 332);
            this.dgvOrderDetails.TabIndex = 2;
            this.dgvOrderDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrderDetails_CellEndEdit);
            this.dgvOrderDetails.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvOrderDetails_DataError);
            // 
            // colDetCode
            // 
            this.colDetCode.DataPropertyName = "EquipmentCode";
            this.colDetCode.FillWeight = 14F;
            this.colDetCode.HeaderText = "Mã TB";
            this.colDetCode.Name = "colDetCode";
            this.colDetCode.ReadOnly = true;
            // 
            // colDetName
            // 
            this.colDetName.DataPropertyName = "EquipmentName";
            this.colDetName.FillWeight = 26F;
            this.colDetName.HeaderText = "Thiết bị";
            this.colDetName.Name = "colDetName";
            this.colDetName.ReadOnly = true;
            // 
            // colDetQty
            // 
            this.colDetQty.DataPropertyName = "Quantity";
            detQtyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colDetQty.DefaultCellStyle = detQtyStyle;
            this.colDetQty.FillWeight = 8F;
            this.colDetQty.HeaderText = "SL";
            this.colDetQty.Name = "colDetQty";
            this.colDetQty.ReadOnly = true;
            // 
            // colDetRate
            // 
            this.colDetRate.DataPropertyName = "UnitDailyRate";
            detRateStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            detRateStyle.Format = "N0";
            this.colDetRate.DefaultCellStyle = detRateStyle;
            this.colDetRate.FillWeight = 14F;
            this.colDetRate.HeaderText = "Giá/ngày";
            this.colDetRate.Name = "colDetRate";
            this.colDetRate.ReadOnly = true;
            // 
            // colDamageFee
            // 
            this.colDamageFee.DataPropertyName = "DamageFee";
            detDamageStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            detDamageStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(235)))));
            detDamageStyle.Format = "N0";
            this.colDamageFee.DefaultCellStyle = detDamageStyle;
            this.colDamageFee.FillWeight = 18F;
            this.colDamageFee.HeaderText = "Phí hư hỏng (sửa)";
            this.colDamageFee.Name = "colDamageFee";
            // 
            // colDetailNote
            // 
            this.colDetailNote.DataPropertyName = "Note";
            this.colDetailNote.FillWeight = 20F;
            this.colDetailNote.HeaderText = "Ghi chú (sửa)";
            this.colDetailNote.Name = "colDetailNote";
            // 
            // lblDetailsHint
            // 
            this.lblDetailsHint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailsHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDetailsHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDetailsHint.Location = new System.Drawing.Point(12, 36);
            this.lblDetailsHint.Name = "lblDetailsHint";
            this.lblDetailsHint.Size = new System.Drawing.Size(622, 24);
            this.lblDetailsHint.TabIndex = 1;
            this.lblDetailsHint.Text = "Có thể nhập trực tiếp cột 'Phí hư hỏng' và 'Ghi chú' trên lưới để tính lại tiền tất toán.";
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDetailsTitle.Location = new System.Drawing.Point(12, 12);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(622, 24);
            this.lblDetailsTitle.TabIndex = 0;
            this.lblDetailsTitle.Text = "2. Chi tiết Thiết bị trả && Phí hư hỏng";
            // 
            // pnlMidSpacer
            // 
            this.pnlMidSpacer.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlMidSpacer.Location = new System.Drawing.Point(648, 244);
            this.pnlMidSpacer.Name = "pnlMidSpacer";
            this.pnlMidSpacer.Size = new System.Drawing.Size(12, 406);
            this.pnlMidSpacer.TabIndex = 3;
            // 
            // pnlSettlementCard
            // 
            this.pnlSettlementCard.BackColor = System.Drawing.Color.White;
            this.pnlSettlementCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSettlementCard.Controls.Add(this.btnConfirmReturn);
            this.pnlSettlementCard.Controls.Add(this.txtReturnNote);
            this.pnlSettlementCard.Controls.Add(this.lblReturnNote);
            this.pnlSettlementCard.Controls.Add(this.cboReturnPaymentMethod);
            this.pnlSettlementCard.Controls.Add(this.lblReturnPaymentMethod);
            this.pnlSettlementCard.Controls.Add(this.pnlNetBanner);
            this.pnlSettlementCard.Controls.Add(this.lblCalcDeposit);
            this.pnlSettlementCard.Controls.Add(this.lblCalcGrandTotal);
            this.pnlSettlementCard.Controls.Add(this.lblCalcDamageFee);
            this.pnlSettlementCard.Controls.Add(this.lblCalcOverdueFee);
            this.pnlSettlementCard.Controls.Add(this.lblCalcBaseRent);
            this.pnlSettlementCard.Controls.Add(this.lblCalcDays);
            this.pnlSettlementCard.Controls.Add(this.dtpActualReturnDate);
            this.pnlSettlementCard.Controls.Add(this.lblActualReturnDate);
            this.pnlSettlementCard.Controls.Add(this.lblSettlementTitle);
            this.pnlSettlementCard.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSettlementCard.Location = new System.Drawing.Point(660, 244);
            this.pnlSettlementCard.Name = "pnlSettlementCard";
            this.pnlSettlementCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlSettlementCard.Size = new System.Drawing.Size(380, 406);
            this.pnlSettlementCard.TabIndex = 4;
            // 
            // btnConfirmReturn
            // 
            this.btnConfirmReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnConfirmReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmReturn.FlatAppearance.BorderSize = 0;
            this.btnConfirmReturn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.btnConfirmReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmReturn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirmReturn.ForeColor = System.Drawing.Color.White;
            this.btnConfirmReturn.Location = new System.Drawing.Point(16, 352);
            this.btnConfirmReturn.Name = "btnConfirmReturn";
            this.btnConfirmReturn.Size = new System.Drawing.Size(344, 40);
            this.btnConfirmReturn.TabIndex = 14;
            this.btnConfirmReturn.Text = "Xác nhận Trả đồ && Tất toán";
            this.btnConfirmReturn.UseVisualStyleBackColor = false;
            this.btnConfirmReturn.Click += new System.EventHandler(this.btnConfirmReturn_Click);
            // 
            // txtReturnNote
            // 
            this.txtReturnNote.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtReturnNote.Location = new System.Drawing.Point(156, 314);
            this.txtReturnNote.Name = "txtReturnNote";
            this.txtReturnNote.PlaceholderText = "Ghi chú giao dịch tất toán...";
            this.txtReturnNote.Size = new System.Drawing.Size(204, 24);
            this.txtReturnNote.TabIndex = 13;
            // 
            // lblReturnNote
            // 
            this.lblReturnNote.AutoSize = true;
            this.lblReturnNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblReturnNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblReturnNote.Location = new System.Drawing.Point(156, 294);
            this.lblReturnNote.Name = "lblReturnNote";
            this.lblReturnNote.Size = new System.Drawing.Size(51, 15);
            this.lblReturnNote.TabIndex = 12;
            this.lblReturnNote.Text = "Ghi chú";
            // 
            // cboReturnPaymentMethod
            // 
            this.cboReturnPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReturnPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboReturnPaymentMethod.FormattingEnabled = true;
            this.cboReturnPaymentMethod.Items.AddRange(new object[] {
            "Tiền mặt",
            "Chuyển khoản"});
            this.cboReturnPaymentMethod.Location = new System.Drawing.Point(16, 314);
            this.cboReturnPaymentMethod.Name = "cboReturnPaymentMethod";
            this.cboReturnPaymentMethod.Size = new System.Drawing.Size(128, 24);
            this.cboReturnPaymentMethod.TabIndex = 11;
            // 
            // lblReturnPaymentMethod
            // 
            this.lblReturnPaymentMethod.AutoSize = true;
            this.lblReturnPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblReturnPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblReturnPaymentMethod.Location = new System.Drawing.Point(16, 294);
            this.lblReturnPaymentMethod.Name = "lblReturnPaymentMethod";
            this.lblReturnPaymentMethod.Size = new System.Drawing.Size(79, 15);
            this.lblReturnPaymentMethod.TabIndex = 10;
            this.lblReturnPaymentMethod.Text = "Phương thức";
            // 
            // pnlNetBanner
            // 
            this.pnlNetBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.pnlNetBanner.Controls.Add(this.lblNetAmount);
            this.pnlNetBanner.Controls.Add(this.lblNetAction);
            this.pnlNetBanner.Location = new System.Drawing.Point(16, 224);
            this.pnlNetBanner.Name = "pnlNetBanner";
            this.pnlNetBanner.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlNetBanner.Size = new System.Drawing.Size(344, 60);
            this.pnlNetBanner.TabIndex = 9;
            // 
            // lblNetAmount
            // 
            this.lblNetAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNetAmount.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblNetAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.lblNetAmount.Location = new System.Drawing.Point(12, 26);
            this.lblNetAmount.Name = "lblNetAmount";
            this.lblNetAmount.Size = new System.Drawing.Size(320, 26);
            this.lblNetAmount.TabIndex = 1;
            this.lblNetAmount.Text = "0 đ";
            // 
            // lblNetAction
            // 
            this.lblNetAction.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNetAction.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNetAction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.lblNetAction.Location = new System.Drawing.Point(12, 8);
            this.lblNetAction.Name = "lblNetAction";
            this.lblNetAction.Size = new System.Drawing.Size(320, 18);
            this.lblNetAction.TabIndex = 0;
            this.lblNetAction.Text = "ĐỐI TRỪ TIỀN CỌC";
            // 
            // lblCalcDeposit
            // 
            this.lblCalcDeposit.AutoSize = true;
            this.lblCalcDeposit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCalcDeposit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.lblCalcDeposit.Location = new System.Drawing.Point(16, 198);
            this.lblCalcDeposit.Name = "lblCalcDeposit";
            this.lblCalcDeposit.Size = new System.Drawing.Size(165, 17);
            this.lblCalcDeposit.TabIndex = 8;
            this.lblCalcDeposit.Text = "Tiền cọc đã thu: 0 đ";
            // 
            // lblCalcGrandTotal
            // 
            this.lblCalcGrandTotal.AutoSize = true;
            this.lblCalcGrandTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCalcGrandTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCalcGrandTotal.Location = new System.Drawing.Point(16, 174);
            this.lblCalcGrandTotal.Name = "lblCalcGrandTotal";
            this.lblCalcGrandTotal.Size = new System.Drawing.Size(192, 19);
            this.lblCalcGrandTotal.TabIndex = 7;
            this.lblCalcGrandTotal.Text = "Tổng chi phí thuê: 0 đ";
            // 
            // lblCalcDamageFee
            // 
            this.lblCalcDamageFee.AutoSize = true;
            this.lblCalcDamageFee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCalcDamageFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblCalcDamageFee.Location = new System.Drawing.Point(16, 152);
            this.lblCalcDamageFee.Name = "lblCalcDamageFee";
            this.lblCalcDamageFee.Size = new System.Drawing.Size(131, 15);
            this.lblCalcDamageFee.TabIndex = 6;
            this.lblCalcDamageFee.Text = "Tổng phí hư hỏng: 0 đ";
            // 
            // lblCalcOverdueFee
            // 
            this.lblCalcOverdueFee.AutoSize = true;
            this.lblCalcOverdueFee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCalcOverdueFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblCalcOverdueFee.Location = new System.Drawing.Point(16, 132);
            this.lblCalcOverdueFee.Name = "lblCalcOverdueFee";
            this.lblCalcOverdueFee.Size = new System.Drawing.Size(187, 15);
            this.lblCalcOverdueFee.TabIndex = 5;
            this.lblCalcOverdueFee.Text = "Phụ phí quá hạn (50%/ngày): 0 đ";
            // 
            // lblCalcBaseRent
            // 
            this.lblCalcBaseRent.AutoSize = true;
            this.lblCalcBaseRent.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCalcBaseRent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCalcBaseRent.Location = new System.Drawing.Point(16, 112);
            this.lblCalcBaseRent.Name = "lblCalcBaseRent";
            this.lblCalcBaseRent.Size = new System.Drawing.Size(129, 15);
            this.lblCalcBaseRent.TabIndex = 4;
            this.lblCalcBaseRent.Text = "Tiền thuê cơ bản: 0 đ";
            // 
            // lblCalcDays
            // 
            this.lblCalcDays.AutoSize = true;
            this.lblCalcDays.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCalcDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCalcDays.Location = new System.Drawing.Point(16, 90);
            this.lblCalcDays.Name = "lblCalcDays";
            this.lblCalcDays.Size = new System.Drawing.Size(202, 15);
            this.lblCalcDays.TabIndex = 3;
            this.lblCalcDays.Text = "Số ngày thuê: 0 | Quá hạn: 0 ngày";
            // 
            // dtpActualReturnDate
            // 
            this.dtpActualReturnDate.CustomFormat = "dd/MM/yyyy";
            this.dtpActualReturnDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpActualReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpActualReturnDate.Location = new System.Drawing.Point(16, 58);
            this.dtpActualReturnDate.Name = "dtpActualReturnDate";
            this.dtpActualReturnDate.Size = new System.Drawing.Size(344, 24);
            this.dtpActualReturnDate.TabIndex = 2;
            this.dtpActualReturnDate.ValueChanged += new System.EventHandler(this.dtpActualReturnDate_ValueChanged);
            // 
            // lblActualReturnDate
            // 
            this.lblActualReturnDate.AutoSize = true;
            this.lblActualReturnDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblActualReturnDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblActualReturnDate.Location = new System.Drawing.Point(16, 38);
            this.lblActualReturnDate.Name = "lblActualReturnDate";
            this.lblActualReturnDate.Size = new System.Drawing.Size(109, 15);
            this.lblActualReturnDate.TabIndex = 1;
            this.lblActualReturnDate.Text = "Ngày trả thực tế *";
            // 
            // lblSettlementTitle
            // 
            this.lblSettlementTitle.AutoSize = true;
            this.lblSettlementTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSettlementTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSettlementTitle.Location = new System.Drawing.Point(16, 12);
            this.lblSettlementTitle.Name = "lblSettlementTitle";
            this.lblSettlementTitle.Size = new System.Drawing.Size(172, 19);
            this.lblSettlementTitle.TabIndex = 0;
            this.lblSettlementTitle.Text = "3. Tính tiền && Tất toán";
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // frmReturnRental
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1040, 650);
            this.Controls.Add(this.pnlDetailsCard);
            this.Controls.Add(this.pnlMidSpacer);
            this.Controls.Add(this.pnlSettlementCard);
            this.Controls.Add(this.pnlTopSpacer);
            this.Controls.Add(this.pnlOrdersCard);
            this.Name = "frmReturnRental";
            this.Text = "Trả thiết bị & Thanh toán / Hoàn cọc";
            this.Load += new System.EventHandler(this.frmReturnRental_Load);
            this.pnlOrdersCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveOrders)).EndInit();
            this.pnlOrdersFilter.ResumeLayout(false);
            this.pnlOrdersFilter.PerformLayout();
            this.pnlDetailsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).EndInit();
            this.pnlSettlementCard.ResumeLayout(false);
            this.pnlSettlementCard.PerformLayout();
            this.pnlNetBanner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlOrdersCard;
        private System.Windows.Forms.Panel pnlOrdersFilter;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.TextBox txtOrderSearch;
        private System.Windows.Forms.ComboBox cboOrderStatusFilter;
        private System.Windows.Forms.Button btnOrderSearch;
        private System.Windows.Forms.DataGridView dgvActiveOrders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdRentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdExpectedReturn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdDeposit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdEquipment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderStatus;
        private System.Windows.Forms.Panel pnlTopSpacer;
        private System.Windows.Forms.Panel pnlDetailsCard;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblDetailsHint;
        private System.Windows.Forms.DataGridView dgvOrderDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDamageFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetailNote;
        private System.Windows.Forms.Panel pnlMidSpacer;
        private System.Windows.Forms.Panel pnlSettlementCard;
        private System.Windows.Forms.Label lblSettlementTitle;
        private System.Windows.Forms.Label lblActualReturnDate;
        private System.Windows.Forms.DateTimePicker dtpActualReturnDate;
        private System.Windows.Forms.Label lblCalcDays;
        private System.Windows.Forms.Label lblCalcBaseRent;
        private System.Windows.Forms.Label lblCalcOverdueFee;
        private System.Windows.Forms.Label lblCalcDamageFee;
        private System.Windows.Forms.Label lblCalcGrandTotal;
        private System.Windows.Forms.Label lblCalcDeposit;
        private System.Windows.Forms.Panel pnlNetBanner;
        private System.Windows.Forms.Label lblNetAction;
        private System.Windows.Forms.Label lblNetAmount;
        private System.Windows.Forms.Label lblReturnPaymentMethod;
        private System.Windows.Forms.ComboBox cboReturnPaymentMethod;
        private System.Windows.Forms.Label lblReturnNote;
        private System.Windows.Forms.TextBox txtReturnNote;
        private System.Windows.Forms.Button btnConfirmReturn;
        private System.Windows.Forms.ErrorProvider errProvider;
    }
}
