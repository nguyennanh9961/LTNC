namespace EquipmentRental.UI.Forms
{
    partial class frmReport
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
            System.Windows.Forms.DataGridViewCellStyle ovHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ovAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ovDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ovDateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ovDaysStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ovDepStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle topHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle topAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle topDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle topCenter1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle topCenter2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle topRevStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle payHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle payAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle payDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle payDateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle payTypeStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle payAmtStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlReportFilter = new System.Windows.Forms.Panel();
            this.btnAllTime = new System.Windows.Forms.Button();
            this.btnThisMonth = new System.Windows.Forms.Button();
            this.btnFilterReport = new System.Windows.Forms.Button();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.pnlSpacer1 = new System.Windows.Forms.Panel();
            this.tlpReportKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlRepKpi4 = new System.Windows.Forms.Panel();
            this.lblRepDepositValue = new System.Windows.Forms.Label();
            this.lblRepDepositTitle = new System.Windows.Forms.Label();
            this.pnlRepKpi3 = new System.Windows.Forms.Panel();
            this.lblRepOverdueValue = new System.Windows.Forms.Label();
            this.lblRepOverdueTitle = new System.Windows.Forms.Label();
            this.pnlRepKpi2 = new System.Windows.Forms.Panel();
            this.lblRepActiveValue = new System.Windows.Forms.Label();
            this.lblRepActiveTitle = new System.Windows.Forms.Label();
            this.pnlRepKpi1 = new System.Windows.Forms.Panel();
            this.lblRepRevenueValue = new System.Windows.Forms.Label();
            this.lblRepRevenueTitle = new System.Windows.Forms.Label();
            this.pnlSpacer2 = new System.Windows.Forms.Panel();
            this.tabReportData = new System.Windows.Forms.TabControl();
            this.tpOverdue = new System.Windows.Forms.TabPage();
            this.pnlOverdueCard = new System.Windows.Forms.Panel();
            this.dgvOverdueOrders = new System.Windows.Forms.DataGridView();
            this.colOvCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOvCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOvPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOvExpected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaysOverdue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOvDeposit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOvEquipment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblOverdueBanner = new System.Windows.Forms.Label();
            this.tpTopEquipments = new System.Windows.Forms.TabPage();
            this.pnlTopEqCard = new System.Windows.Forms.Panel();
            this.dgvTopEquipments = new System.Windows.Forms.DataGridView();
            this.colTopCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopRentalCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopTotalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopEstRevenue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tpPayments = new System.Windows.Forms.TabPage();
            this.pnlPaymentsCard = new System.Windows.Forms.Panel();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.colPayOrderCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlReportFilter.SuspendLayout();
            this.tlpReportKpi.SuspendLayout();
            this.pnlRepKpi4.SuspendLayout();
            this.pnlRepKpi3.SuspendLayout();
            this.pnlRepKpi2.SuspendLayout();
            this.pnlRepKpi1.SuspendLayout();
            this.tabReportData.SuspendLayout();
            this.tpOverdue.SuspendLayout();
            this.pnlOverdueCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdueOrders)).BeginInit();
            this.tpTopEquipments.SuspendLayout();
            this.pnlTopEqCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopEquipments)).BeginInit();
            this.tpPayments.SuspendLayout();
            this.pnlPaymentsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlReportFilter
            // 
            this.pnlReportFilter.BackColor = System.Drawing.Color.White;
            this.pnlReportFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReportFilter.Controls.Add(this.btnAllTime);
            this.pnlReportFilter.Controls.Add(this.btnThisMonth);
            this.pnlReportFilter.Controls.Add(this.btnFilterReport);
            this.pnlReportFilter.Controls.Add(this.dtpToDate);
            this.pnlReportFilter.Controls.Add(this.lblToDate);
            this.pnlReportFilter.Controls.Add(this.dtpFromDate);
            this.pnlReportFilter.Controls.Add(this.lblFromDate);
            this.pnlReportFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReportFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlReportFilter.Name = "pnlReportFilter";
            this.pnlReportFilter.Size = new System.Drawing.Size(1040, 66);
            this.pnlReportFilter.TabIndex = 0;
            // 
            // btnAllTime
            // 
            this.btnAllTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAllTime.BackColor = System.Drawing.Color.White;
            this.btnAllTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAllTime.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnAllTime.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnAllTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAllTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnAllTime.Location = new System.Drawing.Point(926, 15);
            this.btnAllTime.Name = "btnAllTime";
            this.btnAllTime.Size = new System.Drawing.Size(94, 36);
            this.btnAllTime.TabIndex = 6;
            this.btnAllTime.Text = "Tất cả";
            this.btnAllTime.UseVisualStyleBackColor = false;
            this.btnAllTime.Click += new System.EventHandler(this.btnAllTime_Click);
            // 
            // btnThisMonth
            // 
            this.btnThisMonth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThisMonth.BackColor = System.Drawing.Color.White;
            this.btnThisMonth.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThisMonth.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnThisMonth.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnThisMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThisMonth.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThisMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnThisMonth.Location = new System.Drawing.Point(812, 15);
            this.btnThisMonth.Name = "btnThisMonth";
            this.btnThisMonth.Size = new System.Drawing.Size(104, 36);
            this.btnThisMonth.TabIndex = 5;
            this.btnThisMonth.Text = "Tháng này";
            this.btnThisMonth.UseVisualStyleBackColor = false;
            this.btnThisMonth.Click += new System.EventHandler(this.btnThisMonth_Click);
            // 
            // btnFilterReport
            // 
            this.btnFilterReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnFilterReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilterReport.FlatAppearance.BorderSize = 0;
            this.btnFilterReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.btnFilterReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilterReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFilterReport.ForeColor = System.Drawing.Color.White;
            this.btnFilterReport.Location = new System.Drawing.Point(366, 15);
            this.btnFilterReport.Name = "btnFilterReport";
            this.btnFilterReport.Size = new System.Drawing.Size(138, 36);
            this.btnFilterReport.TabIndex = 4;
            this.btnFilterReport.Text = "Xem thống kê";
            this.btnFilterReport.UseVisualStyleBackColor = false;
            this.btnFilterReport.Click += new System.EventHandler(this.btnFilterReport_Click);
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(194, 24);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(156, 24);
            this.dtpToDate.TabIndex = 3;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblToDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblToDate.Location = new System.Drawing.Point(194, 6);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(60, 15);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "Đến ngày";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
            this.dtpFromDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(18, 24);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(156, 24);
            this.dtpFromDate.TabIndex = 1;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFromDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblFromDate.Location = new System.Drawing.Point(18, 6);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(56, 15);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "Từ ngày";
            // 
            // pnlSpacer1
            // 
            this.pnlSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer1.Location = new System.Drawing.Point(0, 66);
            this.pnlSpacer1.Name = "pnlSpacer1";
            this.pnlSpacer1.Size = new System.Drawing.Size(1040, 12);
            this.pnlSpacer1.TabIndex = 1;
            // 
            // tlpReportKpi
            // 
            this.tlpReportKpi.ColumnCount = 4;
            this.tlpReportKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpReportKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpReportKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpReportKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpReportKpi.Controls.Add(this.pnlRepKpi4, 3, 0);
            this.tlpReportKpi.Controls.Add(this.pnlRepKpi3, 2, 0);
            this.tlpReportKpi.Controls.Add(this.pnlRepKpi2, 1, 0);
            this.tlpReportKpi.Controls.Add(this.pnlRepKpi1, 0, 0);
            this.tlpReportKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpReportKpi.Location = new System.Drawing.Point(0, 78);
            this.tlpReportKpi.Name = "tlpReportKpi";
            this.tlpReportKpi.RowCount = 1;
            this.tlpReportKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReportKpi.Size = new System.Drawing.Size(1040, 86);
            this.tlpReportKpi.TabIndex = 2;
            // 
            // pnlRepKpi4
            // 
            this.pnlRepKpi4.BackColor = System.Drawing.Color.White;
            this.pnlRepKpi4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRepKpi4.Controls.Add(this.lblRepDepositValue);
            this.pnlRepKpi4.Controls.Add(this.lblRepDepositTitle);
            this.pnlRepKpi4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRepKpi4.Location = new System.Drawing.Point(786, 0);
            this.pnlRepKpi4.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlRepKpi4.Name = "pnlRepKpi4";
            this.pnlRepKpi4.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlRepKpi4.Size = new System.Drawing.Size(254, 86);
            this.pnlRepKpi4.TabIndex = 3;
            // 
            // lblRepDepositValue
            // 
            this.lblRepDepositValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRepDepositValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblRepDepositValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblRepDepositValue.Location = new System.Drawing.Point(14, 30);
            this.lblRepDepositValue.Name = "lblRepDepositValue";
            this.lblRepDepositValue.Size = new System.Drawing.Size(224, 44);
            this.lblRepDepositValue.TabIndex = 1;
            this.lblRepDepositValue.Text = "0 đ";
            this.lblRepDepositValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRepDepositTitle
            // 
            this.lblRepDepositTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRepDepositTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRepDepositTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblRepDepositTitle.Location = new System.Drawing.Point(14, 10);
            this.lblRepDepositTitle.Name = "lblRepDepositTitle";
            this.lblRepDepositTitle.Size = new System.Drawing.Size(224, 20);
            this.lblRepDepositTitle.TabIndex = 0;
            this.lblRepDepositTitle.Text = "TỔNG CỌC ĐÃ THU";
            // 
            // pnlRepKpi3
            // 
            this.pnlRepKpi3.BackColor = System.Drawing.Color.White;
            this.pnlRepKpi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRepKpi3.Controls.Add(this.lblRepOverdueValue);
            this.pnlRepKpi3.Controls.Add(this.lblRepOverdueTitle);
            this.pnlRepKpi3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRepKpi3.Location = new System.Drawing.Point(526, 0);
            this.pnlRepKpi3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pnlRepKpi3.Name = "pnlRepKpi3";
            this.pnlRepKpi3.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlRepKpi3.Size = new System.Drawing.Size(248, 86);
            this.pnlRepKpi3.TabIndex = 2;
            // 
            // lblRepOverdueValue
            // 
            this.lblRepOverdueValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRepOverdueValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblRepOverdueValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblRepOverdueValue.Location = new System.Drawing.Point(14, 30);
            this.lblRepOverdueValue.Name = "lblRepOverdueValue";
            this.lblRepOverdueValue.Size = new System.Drawing.Size(218, 44);
            this.lblRepOverdueValue.TabIndex = 1;
            this.lblRepOverdueValue.Text = "0";
            this.lblRepOverdueValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRepOverdueTitle
            // 
            this.lblRepOverdueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRepOverdueTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRepOverdueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblRepOverdueTitle.Location = new System.Drawing.Point(14, 10);
            this.lblRepOverdueTitle.Name = "lblRepOverdueTitle";
            this.lblRepOverdueTitle.Size = new System.Drawing.Size(218, 20);
            this.lblRepOverdueTitle.TabIndex = 0;
            this.lblRepOverdueTitle.Text = "CẢNH BÁO ĐƠN QUÁ HẠN";
            // 
            // pnlRepKpi2
            // 
            this.pnlRepKpi2.BackColor = System.Drawing.Color.White;
            this.pnlRepKpi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRepKpi2.Controls.Add(this.lblRepActiveValue);
            this.pnlRepKpi2.Controls.Add(this.lblRepActiveTitle);
            this.pnlRepKpi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRepKpi2.Location = new System.Drawing.Point(266, 0);
            this.pnlRepKpi2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pnlRepKpi2.Name = "pnlRepKpi2";
            this.pnlRepKpi2.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlRepKpi2.Size = new System.Drawing.Size(248, 86);
            this.pnlRepKpi2.TabIndex = 1;
            // 
            // lblRepActiveValue
            // 
            this.lblRepActiveValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRepActiveValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblRepActiveValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblRepActiveValue.Location = new System.Drawing.Point(14, 30);
            this.lblRepActiveValue.Name = "lblRepActiveValue";
            this.lblRepActiveValue.Size = new System.Drawing.Size(218, 44);
            this.lblRepActiveValue.TabIndex = 1;
            this.lblRepActiveValue.Text = "0";
            this.lblRepActiveValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRepActiveTitle
            // 
            this.lblRepActiveTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRepActiveTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRepActiveTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblRepActiveTitle.Location = new System.Drawing.Point(14, 10);
            this.lblRepActiveTitle.Name = "lblRepActiveTitle";
            this.lblRepActiveTitle.Size = new System.Drawing.Size(218, 20);
            this.lblRepActiveTitle.TabIndex = 0;
            this.lblRepActiveTitle.Text = "ĐƠN ĐANG THUÊ (TRONG KỲ)";
            // 
            // pnlRepKpi1
            // 
            this.pnlRepKpi1.BackColor = System.Drawing.Color.White;
            this.pnlRepKpi1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRepKpi1.Controls.Add(this.lblRepRevenueValue);
            this.pnlRepKpi1.Controls.Add(this.lblRepRevenueTitle);
            this.pnlRepKpi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRepKpi1.Location = new System.Drawing.Point(0, 0);
            this.pnlRepKpi1.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlRepKpi1.Name = "pnlRepKpi1";
            this.pnlRepKpi1.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlRepKpi1.Size = new System.Drawing.Size(254, 86);
            this.pnlRepKpi1.TabIndex = 0;
            // 
            // lblRepRevenueValue
            // 
            this.lblRepRevenueValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRepRevenueValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblRepRevenueValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.lblRepRevenueValue.Location = new System.Drawing.Point(14, 30);
            this.lblRepRevenueValue.Name = "lblRepRevenueValue";
            this.lblRepRevenueValue.Size = new System.Drawing.Size(224, 44);
            this.lblRepRevenueValue.TabIndex = 1;
            this.lblRepRevenueValue.Text = "0 đ";
            this.lblRepRevenueValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRepRevenueTitle
            // 
            this.lblRepRevenueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRepRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRepRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblRepRevenueTitle.Location = new System.Drawing.Point(14, 10);
            this.lblRepRevenueTitle.Name = "lblRepRevenueTitle";
            this.lblRepRevenueTitle.Size = new System.Drawing.Size(224, 20);
            this.lblRepRevenueTitle.TabIndex = 0;
            this.lblRepRevenueTitle.Text = "TỔNG DOANH THU";
            // 
            // pnlSpacer2
            // 
            this.pnlSpacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer2.Location = new System.Drawing.Point(0, 164);
            this.pnlSpacer2.Name = "pnlSpacer2";
            this.pnlSpacer2.Size = new System.Drawing.Size(1040, 12);
            this.pnlSpacer2.TabIndex = 3;
            // 
            // tabReportData
            // 
            this.tabReportData.Controls.Add(this.tpOverdue);
            this.tabReportData.Controls.Add(this.tpTopEquipments);
            this.tabReportData.Controls.Add(this.tpPayments);
            this.tabReportData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReportData.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabReportData.Location = new System.Drawing.Point(0, 176);
            this.tabReportData.Name = "tabReportData";
            this.tabReportData.SelectedIndex = 0;
            this.tabReportData.Size = new System.Drawing.Size(1040, 474);
            this.tabReportData.TabIndex = 4;
            // 
            // tpOverdue
            // 
            this.tpOverdue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tpOverdue.Controls.Add(this.pnlOverdueCard);
            this.tpOverdue.Location = new System.Drawing.Point(4, 26);
            this.tpOverdue.Name = "tpOverdue";
            this.tpOverdue.Padding = new System.Windows.Forms.Padding(6);
            this.tpOverdue.Size = new System.Drawing.Size(1032, 444);
            this.tpOverdue.TabIndex = 0;
            this.tpOverdue.Text = "Cảnh báo Đơn quá hạn";
            // 
            // pnlOverdueCard
            // 
            this.pnlOverdueCard.BackColor = System.Drawing.Color.White;
            this.pnlOverdueCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOverdueCard.Controls.Add(this.dgvOverdueOrders);
            this.pnlOverdueCard.Controls.Add(this.lblOverdueBanner);
            this.pnlOverdueCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverdueCard.Location = new System.Drawing.Point(6, 6);
            this.pnlOverdueCard.Name = "pnlOverdueCard";
            this.pnlOverdueCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlOverdueCard.Size = new System.Drawing.Size(1020, 432);
            this.pnlOverdueCard.TabIndex = 0;
            // 
            // dgvOverdueOrders
            // 
            this.dgvOverdueOrders.AllowUserToAddRows = false;
            this.dgvOverdueOrders.AllowUserToDeleteRows = false;
            this.dgvOverdueOrders.AllowUserToResizeRows = false;
            ovAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            ovAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            ovAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            ovAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            ovAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            ovAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvOverdueOrders.AlternatingRowsDefaultCellStyle = ovAltStyle;
            this.dgvOverdueOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOverdueOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOverdueOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvOverdueOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOverdueOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            ovHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            ovHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            ovHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            ovHeaderStyle.ForeColor = System.Drawing.Color.White;
            ovHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            ovHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            ovHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            ovHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOverdueOrders.ColumnHeadersDefaultCellStyle = ovHeaderStyle;
            this.dgvOverdueOrders.ColumnHeadersHeight = 40;
            this.dgvOverdueOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOverdueOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOvCode,
            this.colOvCustomer,
            this.colOvPhone,
            this.colOvExpected,
            this.colDaysOverdue,
            this.colOvDeposit,
            this.colOvEquipment});
            ovDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            ovDefStyle.BackColor = System.Drawing.Color.White;
            ovDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            ovDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            ovDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            ovDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            ovDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            ovDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOverdueOrders.DefaultCellStyle = ovDefStyle;
            this.dgvOverdueOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOverdueOrders.EnableHeadersVisualStyles = false;
            this.dgvOverdueOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvOverdueOrders.Location = new System.Drawing.Point(12, 40);
            this.dgvOverdueOrders.MultiSelect = false;
            this.dgvOverdueOrders.Name = "dgvOverdueOrders";
            this.dgvOverdueOrders.ReadOnly = true;
            this.dgvOverdueOrders.RowHeadersVisible = false;
            this.dgvOverdueOrders.RowTemplate.Height = 36;
            this.dgvOverdueOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOverdueOrders.Size = new System.Drawing.Size(994, 378);
            this.dgvOverdueOrders.TabIndex = 1;
            this.dgvOverdueOrders.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvOverdueOrders_CellFormatting);
            // 
            // colOvCode
            // 
            this.colOvCode.DataPropertyName = "OrderCode";
            this.colOvCode.FillWeight = 14F;
            this.colOvCode.HeaderText = "Mã phiếu";
            this.colOvCode.Name = "colOvCode";
            this.colOvCode.ReadOnly = true;
            // 
            // colOvCustomer
            // 
            this.colOvCustomer.DataPropertyName = "CustomerName";
            this.colOvCustomer.FillWeight = 18F;
            this.colOvCustomer.HeaderText = "Khách hàng";
            this.colOvCustomer.Name = "colOvCustomer";
            this.colOvCustomer.ReadOnly = true;
            // 
            // colOvPhone
            // 
            this.colOvPhone.DataPropertyName = "CustomerPhone";
            this.colOvPhone.FillWeight = 12F;
            this.colOvPhone.HeaderText = "SĐT";
            this.colOvPhone.Name = "colOvPhone";
            this.colOvPhone.ReadOnly = true;
            // 
            // colOvExpected
            // 
            this.colOvExpected.DataPropertyName = "ExpectedReturnDate";
            ovDateStyle.Format = "dd/MM/yyyy";
            this.colOvExpected.DefaultCellStyle = ovDateStyle;
            this.colOvExpected.FillWeight = 11F;
            this.colOvExpected.HeaderText = "Hạn trả";
            this.colOvExpected.Name = "colOvExpected";
            this.colOvExpected.ReadOnly = true;
            // 
            // colDaysOverdue
            // 
            this.colDaysOverdue.DataPropertyName = "DaysOverdue";
            ovDaysStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colDaysOverdue.DefaultCellStyle = ovDaysStyle;
            this.colDaysOverdue.FillWeight = 11F;
            this.colDaysOverdue.HeaderText = "Số ngày trễ";
            this.colDaysOverdue.Name = "colDaysOverdue";
            this.colDaysOverdue.ReadOnly = true;
            // 
            // colOvDeposit
            // 
            this.colOvDeposit.DataPropertyName = "TotalDeposit";
            ovDepStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            ovDepStyle.Format = "N0";
            this.colOvDeposit.DefaultCellStyle = ovDepStyle;
            this.colOvDeposit.FillWeight = 13F;
            this.colOvDeposit.HeaderText = "Tiền cọc";
            this.colOvDeposit.Name = "colOvDeposit";
            this.colOvDeposit.ReadOnly = true;
            // 
            // colOvEquipment
            // 
            this.colOvEquipment.DataPropertyName = "EquipmentSummary";
            this.colOvEquipment.FillWeight = 21F;
            this.colOvEquipment.HeaderText = "Thiết bị đang giữ";
            this.colOvEquipment.Name = "colOvEquipment";
            this.colOvEquipment.ReadOnly = true;
            // 
            // lblOverdueBanner
            // 
            this.lblOverdueBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOverdueBanner.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOverdueBanner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblOverdueBanner.Location = new System.Drawing.Point(12, 12);
            this.lblOverdueBanner.Name = "lblOverdueBanner";
            this.lblOverdueBanner.Size = new System.Drawing.Size(994, 28);
            this.lblOverdueBanner.TabIndex = 0;
            this.lblOverdueBanner.Text = "Danh sách phiếu thuê đã quá ngày hẹn trả (ExpectedReturnDate < hôm nay) và chưa hoàn trả";
            // 
            // tpTopEquipments
            // 
            this.tpTopEquipments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tpTopEquipments.Controls.Add(this.pnlTopEqCard);
            this.tpTopEquipments.Location = new System.Drawing.Point(4, 26);
            this.tpTopEquipments.Name = "tpTopEquipments";
            this.tpTopEquipments.Padding = new System.Windows.Forms.Padding(6);
            this.tpTopEquipments.Size = new System.Drawing.Size(1032, 444);
            this.tpTopEquipments.TabIndex = 1;
            this.tpTopEquipments.Text = "Top Thiết bị thuê nhiều nhất";
            // 
            // pnlTopEqCard
            // 
            this.pnlTopEqCard.BackColor = System.Drawing.Color.White;
            this.pnlTopEqCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTopEqCard.Controls.Add(this.dgvTopEquipments);
            this.pnlTopEqCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTopEqCard.Location = new System.Drawing.Point(6, 6);
            this.pnlTopEqCard.Name = "pnlTopEqCard";
            this.pnlTopEqCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlTopEqCard.Size = new System.Drawing.Size(1020, 432);
            this.pnlTopEqCard.TabIndex = 0;
            // 
            // dgvTopEquipments
            // 
            this.dgvTopEquipments.AllowUserToAddRows = false;
            this.dgvTopEquipments.AllowUserToDeleteRows = false;
            this.dgvTopEquipments.AllowUserToResizeRows = false;
            topAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            topAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            topAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            topAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            topAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            topAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvTopEquipments.AlternatingRowsDefaultCellStyle = topAltStyle;
            this.dgvTopEquipments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopEquipments.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopEquipments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvTopEquipments.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTopEquipments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            topHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            topHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            topHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            topHeaderStyle.ForeColor = System.Drawing.Color.White;
            topHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            topHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            topHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            topHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTopEquipments.ColumnHeadersDefaultCellStyle = topHeaderStyle;
            this.dgvTopEquipments.ColumnHeadersHeight = 40;
            this.dgvTopEquipments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTopEquipments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTopCode,
            this.colTopName,
            this.colTopCategory,
            this.colTopRentalCount,
            this.colTopTotalQty,
            this.colTopEstRevenue});
            topDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            topDefStyle.BackColor = System.Drawing.Color.White;
            topDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            topDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            topDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            topDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            topDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            topDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTopEquipments.DefaultCellStyle = topDefStyle;
            this.dgvTopEquipments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopEquipments.EnableHeadersVisualStyles = false;
            this.dgvTopEquipments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvTopEquipments.Location = new System.Drawing.Point(12, 12);
            this.dgvTopEquipments.MultiSelect = false;
            this.dgvTopEquipments.Name = "dgvTopEquipments";
            this.dgvTopEquipments.ReadOnly = true;
            this.dgvTopEquipments.RowHeadersVisible = false;
            this.dgvTopEquipments.RowTemplate.Height = 36;
            this.dgvTopEquipments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopEquipments.Size = new System.Drawing.Size(994, 406);
            this.dgvTopEquipments.TabIndex = 0;
            // 
            // colTopCode
            // 
            this.colTopCode.DataPropertyName = "EquipmentCode";
            this.colTopCode.FillWeight = 14F;
            this.colTopCode.HeaderText = "Mã TB";
            this.colTopCode.Name = "colTopCode";
            this.colTopCode.ReadOnly = true;
            // 
            // colTopName
            // 
            this.colTopName.DataPropertyName = "EquipmentName";
            this.colTopName.FillWeight = 28F;
            this.colTopName.HeaderText = "Tên thiết bị";
            this.colTopName.Name = "colTopName";
            this.colTopName.ReadOnly = true;
            // 
            // colTopCategory
            // 
            this.colTopCategory.DataPropertyName = "CategoryName";
            this.colTopCategory.FillWeight = 18F;
            this.colTopCategory.HeaderText = "Danh mục";
            this.colTopCategory.Name = "colTopCategory";
            this.colTopCategory.ReadOnly = true;
            // 
            // colTopRentalCount
            // 
            this.colTopRentalCount.DataPropertyName = "RentalCount";
            topCenter1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colTopRentalCount.DefaultCellStyle = topCenter1;
            this.colTopRentalCount.FillWeight = 12F;
            this.colTopRentalCount.HeaderText = "Số lượt thuê";
            this.colTopRentalCount.Name = "colTopRentalCount";
            this.colTopRentalCount.ReadOnly = true;
            // 
            // colTopTotalQty
            // 
            this.colTopTotalQty.DataPropertyName = "TotalQuantityRented";
            topCenter2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colTopTotalQty.DefaultCellStyle = topCenter2;
            this.colTopTotalQty.FillWeight = 12F;
            this.colTopTotalQty.HeaderText = "Tổng SL thuê";
            this.colTopTotalQty.Name = "colTopTotalQty";
            this.colTopTotalQty.ReadOnly = true;
            // 
            // colTopEstRevenue
            // 
            this.colTopEstRevenue.DataPropertyName = "EstimatedRevenue";
            topRevStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            topRevStyle.Format = "N0";
            this.colTopEstRevenue.DefaultCellStyle = topRevStyle;
            this.colTopEstRevenue.FillWeight = 16F;
            this.colTopEstRevenue.HeaderText = "Doanh thu ước tính";
            this.colTopEstRevenue.Name = "colTopEstRevenue";
            this.colTopEstRevenue.ReadOnly = true;
            // 
            // tpPayments
            // 
            this.tpPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tpPayments.Controls.Add(this.pnlPaymentsCard);
            this.tpPayments.Location = new System.Drawing.Point(4, 26);
            this.tpPayments.Name = "tpPayments";
            this.tpPayments.Padding = new System.Windows.Forms.Padding(6);
            this.tpPayments.Size = new System.Drawing.Size(1032, 444);
            this.tpPayments.TabIndex = 2;
            this.tpPayments.Text = "Lịch sử Giao dịch Thanh toán";
            // 
            // pnlPaymentsCard
            // 
            this.pnlPaymentsCard.BackColor = System.Drawing.Color.White;
            this.pnlPaymentsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPaymentsCard.Controls.Add(this.dgvPayments);
            this.pnlPaymentsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPaymentsCard.Location = new System.Drawing.Point(6, 6);
            this.pnlPaymentsCard.Name = "pnlPaymentsCard";
            this.pnlPaymentsCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlPaymentsCard.Size = new System.Drawing.Size(1020, 432);
            this.pnlPaymentsCard.TabIndex = 0;
            // 
            // dgvPayments
            // 
            this.dgvPayments.AllowUserToAddRows = false;
            this.dgvPayments.AllowUserToDeleteRows = false;
            this.dgvPayments.AllowUserToResizeRows = false;
            payAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            payAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            payAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            payAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            payAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            payAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvPayments.AlternatingRowsDefaultCellStyle = payAltStyle;
            this.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayments.BackgroundColor = System.Drawing.Color.White;
            this.dgvPayments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvPayments.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPayments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            payHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            payHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            payHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            payHeaderStyle.ForeColor = System.Drawing.Color.White;
            payHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            payHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            payHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            payHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPayments.ColumnHeadersDefaultCellStyle = payHeaderStyle;
            this.dgvPayments.ColumnHeadersHeight = 40;
            this.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPayments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPayOrderCode,
            this.colPayCustomer,
            this.colPayDate,
            this.colPayType,
            this.colPayMethod,
            this.colPayAmount,
            this.colPayNote});
            payDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            payDefStyle.BackColor = System.Drawing.Color.White;
            payDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            payDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            payDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            payDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            payDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            payDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPayments.DefaultCellStyle = payDefStyle;
            this.dgvPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPayments.EnableHeadersVisualStyles = false;
            this.dgvPayments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvPayments.Location = new System.Drawing.Point(12, 12);
            this.dgvPayments.MultiSelect = false;
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.ReadOnly = true;
            this.dgvPayments.RowHeadersVisible = false;
            this.dgvPayments.RowTemplate.Height = 36;
            this.dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayments.Size = new System.Drawing.Size(994, 406);
            this.dgvPayments.TabIndex = 0;
            this.dgvPayments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPayments_CellFormatting);
            // 
            // colPayOrderCode
            // 
            this.colPayOrderCode.DataPropertyName = "OrderCode";
            this.colPayOrderCode.FillWeight = 14F;
            this.colPayOrderCode.HeaderText = "Mã phiếu";
            this.colPayOrderCode.Name = "colPayOrderCode";
            this.colPayOrderCode.ReadOnly = true;
            // 
            // colPayCustomer
            // 
            this.colPayCustomer.DataPropertyName = "CustomerName";
            this.colPayCustomer.FillWeight = 18F;
            this.colPayCustomer.HeaderText = "Khách hàng";
            this.colPayCustomer.Name = "colPayCustomer";
            this.colPayCustomer.ReadOnly = true;
            // 
            // colPayDate
            // 
            this.colPayDate.DataPropertyName = "PaymentDate";
            payDateStyle.Format = "dd/MM/yyyy HH:mm";
            this.colPayDate.DefaultCellStyle = payDateStyle;
            this.colPayDate.FillWeight = 14F;
            this.colPayDate.HeaderText = "Thời gian";
            this.colPayDate.Name = "colPayDate";
            this.colPayDate.ReadOnly = true;
            // 
            // colPayType
            // 
            this.colPayType.DataPropertyName = "PaymentType";
            payTypeStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colPayType.DefaultCellStyle = payTypeStyle;
            this.colPayType.FillWeight = 12F;
            this.colPayType.HeaderText = "Loại giao dịch";
            this.colPayType.Name = "colPayType";
            this.colPayType.ReadOnly = true;
            // 
            // colPayMethod
            // 
            this.colPayMethod.DataPropertyName = "PaymentMethod";
            this.colPayMethod.FillWeight = 12F;
            this.colPayMethod.HeaderText = "Phương thức";
            this.colPayMethod.Name = "colPayMethod";
            this.colPayMethod.ReadOnly = true;
            // 
            // colPayAmount
            // 
            this.colPayAmount.DataPropertyName = "Amount";
            payAmtStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            payAmtStyle.Format = "N0";
            this.colPayAmount.DefaultCellStyle = payAmtStyle;
            this.colPayAmount.FillWeight = 14F;
            this.colPayAmount.HeaderText = "Số tiền";
            this.colPayAmount.Name = "colPayAmount";
            this.colPayAmount.ReadOnly = true;
            // 
            // colPayNote
            // 
            this.colPayNote.DataPropertyName = "Note";
            this.colPayNote.FillWeight = 16F;
            this.colPayNote.HeaderText = "Ghi chú";
            this.colPayNote.Name = "colPayNote";
            this.colPayNote.ReadOnly = true;
            // 
            // frmReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1040, 650);
            this.Controls.Add(this.tabReportData);
            this.Controls.Add(this.pnlSpacer2);
            this.Controls.Add(this.tlpReportKpi);
            this.Controls.Add(this.pnlSpacer1);
            this.Controls.Add(this.pnlReportFilter);
            this.Name = "frmReport";
            this.Text = "Thống kê Doanh thu & Cảnh báo đơn quá hạn";
            this.Load += new System.EventHandler(this.frmReport_Load);
            this.pnlReportFilter.ResumeLayout(false);
            this.pnlReportFilter.PerformLayout();
            this.tlpReportKpi.ResumeLayout(false);
            this.pnlRepKpi4.ResumeLayout(false);
            this.pnlRepKpi3.ResumeLayout(false);
            this.pnlRepKpi2.ResumeLayout(false);
            this.pnlRepKpi1.ResumeLayout(false);
            this.tabReportData.ResumeLayout(false);
            this.tpOverdue.ResumeLayout(false);
            this.pnlOverdueCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdueOrders)).EndInit();
            this.tpTopEquipments.ResumeLayout(false);
            this.pnlTopEqCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopEquipments)).EndInit();
            this.tpPayments.ResumeLayout(false);
            this.pnlPaymentsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlReportFilter;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Button btnFilterReport;
        private System.Windows.Forms.Button btnThisMonth;
        private System.Windows.Forms.Button btnAllTime;
        private System.Windows.Forms.Panel pnlSpacer1;
        private System.Windows.Forms.TableLayoutPanel tlpReportKpi;
        private System.Windows.Forms.Panel pnlRepKpi1;
        private System.Windows.Forms.Label lblRepRevenueTitle;
        private System.Windows.Forms.Label lblRepRevenueValue;
        private System.Windows.Forms.Panel pnlRepKpi2;
        private System.Windows.Forms.Label lblRepActiveTitle;
        private System.Windows.Forms.Label lblRepActiveValue;
        private System.Windows.Forms.Panel pnlRepKpi3;
        private System.Windows.Forms.Label lblRepOverdueTitle;
        private System.Windows.Forms.Label lblRepOverdueValue;
        private System.Windows.Forms.Panel pnlRepKpi4;
        private System.Windows.Forms.Label lblRepDepositTitle;
        private System.Windows.Forms.Label lblRepDepositValue;
        private System.Windows.Forms.Panel pnlSpacer2;
        private System.Windows.Forms.TabControl tabReportData;
        private System.Windows.Forms.TabPage tpOverdue;
        private System.Windows.Forms.Panel pnlOverdueCard;
        private System.Windows.Forms.Label lblOverdueBanner;
        private System.Windows.Forms.DataGridView dgvOverdueOrders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvExpected;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaysOverdue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvDeposit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvEquipment;
        private System.Windows.Forms.TabPage tpTopEquipments;
        private System.Windows.Forms.Panel pnlTopEqCard;
        private System.Windows.Forms.DataGridView dgvTopEquipments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopRentalCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopTotalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopEstRevenue;
        private System.Windows.Forms.TabPage tpPayments;
        private System.Windows.Forms.Panel pnlPaymentsCard;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayOrderCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayNote;
    }
}
