namespace EquipmentRental.UI.Forms
{
    partial class frmMain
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
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
                DisposeCurrentChildScope();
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
            System.Windows.Forms.DataGridViewCellStyle dgvHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvAltRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colRateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colDepositStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colCenterStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colCenterStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colStatusStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlNavIndicator = new System.Windows.Forms.Panel();
            this.btnNavReport = new System.Windows.Forms.Button();
            this.btnNavReturnRental = new System.Windows.Forms.Button();
            this.btnNavCreateRental = new System.Windows.Forms.Button();
            this.btnNavCustomer = new System.Windows.Forms.Button();
            this.btnNavEquipment = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.lblSidebarFooter = new System.Windows.Forms.Label();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnQuickRefresh = new System.Windows.Forms.Button();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlHost = new System.Windows.Forms.Panel();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.pnlTableCard = new System.Windows.Forms.Panel();
            this.dgvAvailableEquipments = new System.Windows.Forms.DataGridView();
            this.colEqCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqDailyRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqDeposit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqAvailable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEqTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblGridHeader = new System.Windows.Forms.Label();
            this.pnlSpacer2 = new System.Windows.Forms.Panel();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.chkOnlyAvailable = new System.Windows.Forms.CheckBox();
            this.nudMaxRate = new System.Windows.Forms.NumericUpDown();
            this.lblMaxRate = new System.Windows.Forms.Label();
            this.nudMinRate = new System.Windows.Forms.NumericUpDown();
            this.lblMinRate = new System.Windows.Forms.Label();
            this.cboFilterCategory = new System.Windows.Forms.ComboBox();
            this.lblFilterCategory = new System.Windows.Forms.Label();
            this.txtSearchKeyword = new System.Windows.Forms.TextBox();
            this.lblSearchKeyword = new System.Windows.Forms.Label();
            this.pnlSpacer1 = new System.Windows.Forms.Panel();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKpi4 = new System.Windows.Forms.Panel();
            this.lblKpiRevenueSub = new System.Windows.Forms.Label();
            this.lblKpiRevenueValue = new System.Windows.Forms.Label();
            this.lblKpiRevenueTitle = new System.Windows.Forms.Label();
            this.pnlKpi3 = new System.Windows.Forms.Panel();
            this.lblKpiOverdueSub = new System.Windows.Forms.Label();
            this.lblKpiOverdueValue = new System.Windows.Forms.Label();
            this.lblKpiOverdueTitle = new System.Windows.Forms.Label();
            this.pnlKpi2 = new System.Windows.Forms.Panel();
            this.lblKpiActiveSub = new System.Windows.Forms.Label();
            this.lblKpiActiveValue = new System.Windows.Forms.Label();
            this.lblKpiActiveTitle = new System.Windows.Forms.Label();
            this.pnlKpi1 = new System.Windows.Forms.Panel();
            this.lblKpiAvailableSub = new System.Windows.Forms.Label();
            this.lblKpiAvailableValue = new System.Windows.Forms.Label();
            this.lblKpiAvailableTitle = new System.Windows.Forms.Label();
            this.pnlChildHost = new System.Windows.Forms.Panel();
            this.tmrSearchDebounce = new System.Windows.Forms.Timer(this.components);
            this.pnlSidebar.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlHost.SuspendLayout();
            this.pnlDashboard.SuspendLayout();
            this.pnlTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableEquipments)).BeginInit();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinRate)).BeginInit();
            this.tlpKpi.SuspendLayout();
            this.pnlKpi4.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlSidebar.Controls.Add(this.pnlNavIndicator);
            this.pnlSidebar.Controls.Add(this.btnNavReport);
            this.pnlSidebar.Controls.Add(this.btnNavReturnRental);
            this.pnlSidebar.Controls.Add(this.btnNavCreateRental);
            this.pnlSidebar.Controls.Add(this.btnNavCustomer);
            this.pnlSidebar.Controls.Add(this.btnNavEquipment);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.lblSidebarFooter);
            this.pnlSidebar.Controls.Add(this.pnlBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(240, 760);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlNavIndicator
            // 
            this.pnlNavIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.pnlNavIndicator.Location = new System.Drawing.Point(0, 74);
            this.pnlNavIndicator.Name = "pnlNavIndicator";
            this.pnlNavIndicator.Size = new System.Drawing.Size(4, 46);
            this.pnlNavIndicator.TabIndex = 7;
            // 
            // btnNavReport
            // 
            this.btnNavReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReport.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavReport.FlatAppearance.BorderSize = 0;
            this.btnNavReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavReport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReport.Location = new System.Drawing.Point(0, 304);
            this.btnNavReport.Name = "btnNavReport";
            this.btnNavReport.Padding = new System.Windows.Forms.Padding(20, 0, 12, 0);
            this.btnNavReport.Size = new System.Drawing.Size(240, 46);
            this.btnNavReport.TabIndex = 6;
            this.btnNavReport.Text = "  Thống kê && Quá hạn";
            this.btnNavReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavReport.UseVisualStyleBackColor = false;
            this.btnNavReport.Click += new System.EventHandler(this.btnNavReport_Click);
            // 
            // btnNavReturnRental
            // 
            this.btnNavReturnRental.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavReturnRental.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReturnRental.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavReturnRental.FlatAppearance.BorderSize = 0;
            this.btnNavReturnRental.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavReturnRental.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReturnRental.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavReturnRental.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavReturnRental.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReturnRental.Location = new System.Drawing.Point(0, 258);
            this.btnNavReturnRental.Name = "btnNavReturnRental";
            this.btnNavReturnRental.Padding = new System.Windows.Forms.Padding(20, 0, 12, 0);
            this.btnNavReturnRental.Size = new System.Drawing.Size(240, 46);
            this.btnNavReturnRental.TabIndex = 5;
            this.btnNavReturnRental.Text = "  Trả đồ && Thanh toán";
            this.btnNavReturnRental.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReturnRental.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavReturnRental.UseVisualStyleBackColor = false;
            this.btnNavReturnRental.Click += new System.EventHandler(this.btnNavReturnRental_Click);
            // 
            // btnNavCreateRental
            // 
            this.btnNavCreateRental.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavCreateRental.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavCreateRental.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavCreateRental.FlatAppearance.BorderSize = 0;
            this.btnNavCreateRental.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavCreateRental.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCreateRental.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavCreateRental.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavCreateRental.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCreateRental.Location = new System.Drawing.Point(0, 212);
            this.btnNavCreateRental.Name = "btnNavCreateRental";
            this.btnNavCreateRental.Padding = new System.Windows.Forms.Padding(20, 0, 12, 0);
            this.btnNavCreateRental.Size = new System.Drawing.Size(240, 46);
            this.btnNavCreateRental.TabIndex = 4;
            this.btnNavCreateRental.Text = "  Lập phiếu thuê";
            this.btnNavCreateRental.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCreateRental.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavCreateRental.UseVisualStyleBackColor = false;
            this.btnNavCreateRental.Click += new System.EventHandler(this.btnNavCreateRental_Click);
            // 
            // btnNavCustomer
            // 
            this.btnNavCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavCustomer.FlatAppearance.BorderSize = 0;
            this.btnNavCustomer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavCustomer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCustomer.Location = new System.Drawing.Point(0, 166);
            this.btnNavCustomer.Name = "btnNavCustomer";
            this.btnNavCustomer.Padding = new System.Windows.Forms.Padding(20, 0, 12, 0);
            this.btnNavCustomer.Size = new System.Drawing.Size(240, 46);
            this.btnNavCustomer.TabIndex = 3;
            this.btnNavCustomer.Text = "  Khách hàng && Lịch sử";
            this.btnNavCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCustomer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavCustomer.UseVisualStyleBackColor = false;
            this.btnNavCustomer.Click += new System.EventHandler(this.btnNavCustomer_Click);
            // 
            // btnNavEquipment
            // 
            this.btnNavEquipment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNavEquipment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavEquipment.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavEquipment.FlatAppearance.BorderSize = 0;
            this.btnNavEquipment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavEquipment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavEquipment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnNavEquipment.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEquipment.Location = new System.Drawing.Point(0, 120);
            this.btnNavEquipment.Name = "btnNavEquipment";
            this.btnNavEquipment.Padding = new System.Windows.Forms.Padding(20, 0, 12, 0);
            this.btnNavEquipment.Size = new System.Drawing.Size(240, 46);
            this.btnNavEquipment.TabIndex = 2;
            this.btnNavEquipment.Text = "  Thiết bị && Danh mục";
            this.btnNavEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEquipment.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavEquipment.UseVisualStyleBackColor = false;
            this.btnNavEquipment.Click += new System.EventHandler(this.btnNavEquipment_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.Location = new System.Drawing.Point(0, 74);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 12, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(240, 46);
            this.btnNavDashboard.TabIndex = 1;
            this.btnNavDashboard.Text = "  Tổng quan && Tra cứu";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // lblSidebarFooter
            // 
            this.lblSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSidebarFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSidebarFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSidebarFooter.Location = new System.Drawing.Point(0, 714);
            this.lblSidebarFooter.Name = "lblSidebarFooter";
            this.lblSidebarFooter.Padding = new System.Windows.Forms.Padding(16, 0, 12, 0);
            this.lblSidebarFooter.Size = new System.Drawing.Size(240, 46);
            this.lblSidebarFooter.TabIndex = 8;
            this.lblSidebarFooter.Text = "3-Layer • EF Core • DI Container";
            this.lblSidebarFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlBrand.Controls.Add(this.lblBrandSub);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Padding = new System.Windows.Forms.Padding(20, 14, 12, 10);
            this.pnlBrand.Size = new System.Drawing.Size(240, 74);
            this.pnlBrand.TabIndex = 0;
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblBrandSub.Location = new System.Drawing.Point(20, 40);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(208, 20);
            this.lblBrandSub.TabIndex = 1;
            this.lblBrandSub.Text = "Quản lý Cho thuê Thiết bị";
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBrandTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblBrandTitle.Location = new System.Drawing.Point(20, 14);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(208, 26);
            this.lblBrandTitle.TabIndex = 0;
            this.lblBrandTitle.Text = "EQUIPMENT RENTAL";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.White;
            this.pnlTopBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTopBar.Controls.Add(this.btnQuickRefresh);
            this.pnlTopBar.Controls.Add(this.lblPageSubtitle);
            this.pnlTopBar.Controls.Add(this.lblPageTitle);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(240, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Padding = new System.Windows.Forms.Padding(24, 10, 24, 10);
            this.pnlTopBar.Size = new System.Drawing.Size(1080, 66);
            this.pnlTopBar.TabIndex = 1;
            // 
            // btnQuickRefresh
            // 
            this.btnQuickRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuickRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnQuickRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickRefresh.FlatAppearance.BorderSize = 0;
            this.btnQuickRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnQuickRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickRefresh.ForeColor = System.Drawing.Color.White;
            this.btnQuickRefresh.Location = new System.Drawing.Point(940, 14);
            this.btnQuickRefresh.Name = "btnQuickRefresh";
            this.btnQuickRefresh.Size = new System.Drawing.Size(116, 36);
            this.btnQuickRefresh.TabIndex = 2;
            this.btnQuickRefresh.Text = "Làm mới";
            this.btnQuickRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuickRefresh.UseVisualStyleBackColor = false;
            this.btnQuickRefresh.Click += new System.EventHandler(this.btnQuickRefresh_Click);
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPageSubtitle.Location = new System.Drawing.Point(24, 38);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(316, 15);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "Tra cứu nhanh thiết bị khả dụng và theo dõi vận hành";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPageTitle.Location = new System.Drawing.Point(24, 10);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(356, 25);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Tổng quan && Tra cứu thiết bị khả dụng";
            // 
            // pnlHost
            // 
            this.pnlHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlHost.Controls.Add(this.pnlDashboard);
            this.pnlHost.Controls.Add(this.pnlChildHost);
            this.pnlHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHost.Location = new System.Drawing.Point(240, 66);
            this.pnlHost.Name = "pnlHost";
            this.pnlHost.Padding = new System.Windows.Forms.Padding(20);
            this.pnlHost.Size = new System.Drawing.Size(1080, 694);
            this.pnlHost.TabIndex = 2;
            // 
            // pnlDashboard
            // 
            this.pnlDashboard.Controls.Add(this.pnlTableCard);
            this.pnlDashboard.Controls.Add(this.pnlSpacer2);
            this.pnlDashboard.Controls.Add(this.pnlFilter);
            this.pnlDashboard.Controls.Add(this.pnlSpacer1);
            this.pnlDashboard.Controls.Add(this.tlpKpi);
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboard.Location = new System.Drawing.Point(20, 20);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(1040, 654);
            this.pnlDashboard.TabIndex = 0;
            // 
            // pnlTableCard
            // 
            this.pnlTableCard.BackColor = System.Drawing.Color.White;
            this.pnlTableCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTableCard.Controls.Add(this.dgvAvailableEquipments);
            this.pnlTableCard.Controls.Add(this.lblGridHeader);
            this.pnlTableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableCard.Location = new System.Drawing.Point(0, 198);
            this.pnlTableCard.Name = "pnlTableCard";
            this.pnlTableCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlTableCard.Size = new System.Drawing.Size(1040, 456);
            this.pnlTableCard.TabIndex = 4;
            // 
            // dgvAvailableEquipments
            // 
            this.dgvAvailableEquipments.AllowUserToAddRows = false;
            this.dgvAvailableEquipments.AllowUserToDeleteRows = false;
            this.dgvAvailableEquipments.AllowUserToResizeRows = false;
            dgvAltRowStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            dgvAltRowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvAltRowStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dgvAltRowStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            dgvAltRowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            dgvAltRowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvAvailableEquipments.AlternatingRowsDefaultCellStyle = dgvAltRowStyle;
            this.dgvAvailableEquipments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAvailableEquipments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAvailableEquipments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvAvailableEquipments.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAvailableEquipments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dgvHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvHeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            dgvHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dgvHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            dgvHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAvailableEquipments.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            this.dgvAvailableEquipments.ColumnHeadersHeight = 40;
            this.dgvAvailableEquipments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAvailableEquipments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEqCode,
            this.colEqName,
            this.colEqCategory,
            this.colEqDailyRate,
            this.colEqDeposit,
            this.colEqAvailable,
            this.colEqTotal,
            this.colStatus});
            dgvDefaultStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvDefaultStyle.BackColor = System.Drawing.Color.White;
            dgvDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dgvDefaultStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            dgvDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            dgvDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dgvDefaultStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAvailableEquipments.DefaultCellStyle = dgvDefaultStyle;
            this.dgvAvailableEquipments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAvailableEquipments.EnableHeadersVisualStyles = false;
            this.dgvAvailableEquipments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvAvailableEquipments.Location = new System.Drawing.Point(14, 42);
            this.dgvAvailableEquipments.MultiSelect = false;
            this.dgvAvailableEquipments.Name = "dgvAvailableEquipments";
            this.dgvAvailableEquipments.ReadOnly = true;
            this.dgvAvailableEquipments.RowHeadersVisible = false;
            this.dgvAvailableEquipments.RowTemplate.Height = 36;
            this.dgvAvailableEquipments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAvailableEquipments.Size = new System.Drawing.Size(1010, 398);
            this.dgvAvailableEquipments.TabIndex = 1;
            this.dgvAvailableEquipments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAvailableEquipments_CellFormatting);
            // 
            // colEqCode
            // 
            this.colEqCode.DataPropertyName = "Code";
            this.colEqCode.FillWeight = 12F;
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
            colRateStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colRateStyle.Format = "N0";
            this.colEqDailyRate.DefaultCellStyle = colRateStyle;
            this.colEqDailyRate.FillWeight = 14F;
            this.colEqDailyRate.HeaderText = "Giá thuê / ngày";
            this.colEqDailyRate.Name = "colEqDailyRate";
            this.colEqDailyRate.ReadOnly = true;
            // 
            // colEqDeposit
            // 
            this.colEqDeposit.DataPropertyName = "DepositAmount";
            colDepositStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colDepositStyle.Format = "N0";
            this.colEqDeposit.DefaultCellStyle = colDepositStyle;
            this.colEqDeposit.FillWeight = 14F;
            this.colEqDeposit.HeaderText = "Tiền cọc";
            this.colEqDeposit.Name = "colEqDeposit";
            this.colEqDeposit.ReadOnly = true;
            // 
            // colEqAvailable
            // 
            this.colEqAvailable.DataPropertyName = "AvailableQty";
            colCenterStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colEqAvailable.DefaultCellStyle = colCenterStyle1;
            this.colEqAvailable.FillWeight = 9F;
            this.colEqAvailable.HeaderText = "Khả dụng";
            this.colEqAvailable.Name = "colEqAvailable";
            this.colEqAvailable.ReadOnly = true;
            // 
            // colEqTotal
            // 
            this.colEqTotal.DataPropertyName = "TotalQty";
            colCenterStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colEqTotal.DefaultCellStyle = colCenterStyle2;
            this.colEqTotal.FillWeight = 8F;
            this.colEqTotal.HeaderText = "Tổng SL";
            this.colEqTotal.Name = "colEqTotal";
            this.colEqTotal.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "Status";
            colStatusStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colStatus.DefaultCellStyle = colStatusStyle;
            this.colStatus.FillWeight = 13F;
            this.colStatus.HeaderText = "Trạng thái";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // lblGridHeader
            // 
            this.lblGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridHeader.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGridHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblGridHeader.Location = new System.Drawing.Point(14, 14);
            this.lblGridHeader.Name = "lblGridHeader";
            this.lblGridHeader.Size = new System.Drawing.Size(1010, 28);
            this.lblGridHeader.TabIndex = 0;
            this.lblGridHeader.Text = "Danh sách Thiết bị khả dụng";
            // 
            // pnlSpacer2
            // 
            this.pnlSpacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer2.Location = new System.Drawing.Point(0, 184);
            this.pnlSpacer2.Name = "pnlSpacer2";
            this.pnlSpacer2.Size = new System.Drawing.Size(1040, 14);
            this.pnlSpacer2.TabIndex = 3;
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilter.Controls.Add(this.btnResetFilter);
            this.pnlFilter.Controls.Add(this.btnSearch);
            this.pnlFilter.Controls.Add(this.chkOnlyAvailable);
            this.pnlFilter.Controls.Add(this.nudMaxRate);
            this.pnlFilter.Controls.Add(this.lblMaxRate);
            this.pnlFilter.Controls.Add(this.nudMinRate);
            this.pnlFilter.Controls.Add(this.lblMinRate);
            this.pnlFilter.Controls.Add(this.cboFilterCategory);
            this.pnlFilter.Controls.Add(this.lblFilterCategory);
            this.pnlFilter.Controls.Add(this.txtSearchKeyword);
            this.pnlFilter.Controls.Add(this.lblSearchKeyword);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 108);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1040, 76);
            this.pnlFilter.TabIndex = 2;
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResetFilter.BackColor = System.Drawing.Color.White;
            this.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnResetFilter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResetFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnResetFilter.Location = new System.Drawing.Point(940, 26);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(84, 36);
            this.btnResetFilter.TabIndex = 10;
            this.btnResetFilter.Text = "Đặt lại";
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(844, 26);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(88, 36);
            this.btnSearch.TabIndex = 9;
            this.btnSearch.Text = "Tra cứu";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // chkOnlyAvailable
            // 
            this.chkOnlyAvailable.AutoSize = true;
            this.chkOnlyAvailable.Checked = true;
            this.chkOnlyAvailable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOnlyAvailable.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkOnlyAvailable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkOnlyAvailable.Location = new System.Drawing.Point(682, 36);
            this.chkOnlyAvailable.Name = "chkOnlyAvailable";
            this.chkOnlyAvailable.Size = new System.Drawing.Size(134, 19);
            this.chkOnlyAvailable.TabIndex = 8;
            this.chkOnlyAvailable.Text = "Chỉ hiện sẵn sàng";
            this.chkOnlyAvailable.UseVisualStyleBackColor = true;
            this.chkOnlyAvailable.CheckedChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // nudMaxRate
            // 
            this.nudMaxRate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudMaxRate.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.nudMaxRate.Location = new System.Drawing.Point(552, 33);
            this.nudMaxRate.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            this.nudMaxRate.Name = "nudMaxRate";
            this.nudMaxRate.Size = new System.Drawing.Size(116, 24);
            this.nudMaxRate.TabIndex = 7;
            this.nudMaxRate.ThousandsSeparator = true;
            // 
            // lblMaxRate
            // 
            this.lblMaxRate.AutoSize = true;
            this.lblMaxRate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMaxRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblMaxRate.Location = new System.Drawing.Point(552, 13);
            this.lblMaxRate.Name = "lblMaxRate";
            this.lblMaxRate.Size = new System.Drawing.Size(102, 15);
            this.lblMaxRate.TabIndex = 6;
            this.lblMaxRate.Text = "Giá đến (đ/ngày)";
            // 
            // nudMinRate
            // 
            this.nudMinRate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudMinRate.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.nudMinRate.Location = new System.Drawing.Point(422, 33);
            this.nudMinRate.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            this.nudMinRate.Name = "nudMinRate";
            this.nudMinRate.Size = new System.Drawing.Size(116, 24);
            this.nudMinRate.TabIndex = 5;
            this.nudMinRate.ThousandsSeparator = true;
            // 
            // lblMinRate
            // 
            this.lblMinRate.AutoSize = true;
            this.lblMinRate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMinRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblMinRate.Location = new System.Drawing.Point(422, 13);
            this.lblMinRate.Name = "lblMinRate";
            this.lblMinRate.Size = new System.Drawing.Size(96, 15);
            this.lblMinRate.TabIndex = 4;
            this.lblMinRate.Text = "Giá từ (đ/ngày)";
            // 
            // cboFilterCategory
            // 
            this.cboFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboFilterCategory.FormattingEnabled = true;
            this.cboFilterCategory.Location = new System.Drawing.Point(236, 33);
            this.cboFilterCategory.Name = "cboFilterCategory";
            this.cboFilterCategory.Size = new System.Drawing.Size(172, 24);
            this.cboFilterCategory.TabIndex = 3;
            this.cboFilterCategory.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // lblFilterCategory
            // 
            this.lblFilterCategory.AutoSize = true;
            this.lblFilterCategory.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFilterCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblFilterCategory.Location = new System.Drawing.Point(236, 13);
            this.lblFilterCategory.Name = "lblFilterCategory";
            this.lblFilterCategory.Size = new System.Drawing.Size(65, 15);
            this.lblFilterCategory.TabIndex = 2;
            this.lblFilterCategory.Text = "Danh mục";
            // 
            // txtSearchKeyword
            // 
            this.txtSearchKeyword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearchKeyword.Location = new System.Drawing.Point(16, 33);
            this.txtSearchKeyword.Name = "txtSearchKeyword";
            this.txtSearchKeyword.PlaceholderText = "Mã hoặc tên thiết bị...";
            this.txtSearchKeyword.Size = new System.Drawing.Size(206, 24);
            this.txtSearchKeyword.TabIndex = 1;
            this.txtSearchKeyword.TextChanged += new System.EventHandler(this.txtSearchKeyword_TextChanged);
            // 
            // lblSearchKeyword
            // 
            this.lblSearchKeyword.AutoSize = true;
            this.lblSearchKeyword.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSearchKeyword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSearchKeyword.Location = new System.Drawing.Point(16, 13);
            this.lblSearchKeyword.Name = "lblSearchKeyword";
            this.lblSearchKeyword.Size = new System.Drawing.Size(57, 15);
            this.lblSearchKeyword.TabIndex = 0;
            this.lblSearchKeyword.Text = "Từ khóa";
            // 
            // pnlSpacer1
            // 
            this.pnlSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer1.Location = new System.Drawing.Point(0, 94);
            this.pnlSpacer1.Name = "pnlSpacer1";
            this.pnlSpacer1.Size = new System.Drawing.Size(1040, 14);
            this.pnlSpacer1.TabIndex = 1;
            // 
            // tlpKpi
            // 
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.Controls.Add(this.pnlKpi4, 3, 0);
            this.tlpKpi.Controls.Add(this.pnlKpi3, 2, 0);
            this.tlpKpi.Controls.Add(this.pnlKpi2, 1, 0);
            this.tlpKpi.Controls.Add(this.pnlKpi1, 0, 0);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpi.Location = new System.Drawing.Point(0, 0);
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Size = new System.Drawing.Size(1040, 94);
            this.tlpKpi.TabIndex = 0;
            // 
            // pnlKpi4
            // 
            this.pnlKpi4.BackColor = System.Drawing.Color.White;
            this.pnlKpi4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi4.Controls.Add(this.lblKpiRevenueSub);
            this.pnlKpi4.Controls.Add(this.lblKpiRevenueValue);
            this.pnlKpi4.Controls.Add(this.lblKpiRevenueTitle);
            this.pnlKpi4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpi4.Location = new System.Drawing.Point(786, 0);
            this.pnlKpi4.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlKpi4.Name = "pnlKpi4";
            this.pnlKpi4.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlKpi4.Size = new System.Drawing.Size(254, 94);
            this.pnlKpi4.TabIndex = 3;
            // 
            // lblKpiRevenueSub
            // 
            this.lblKpiRevenueSub.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblKpiRevenueSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKpiRevenueSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKpiRevenueSub.Location = new System.Drawing.Point(14, 64);
            this.lblKpiRevenueSub.Name = "lblKpiRevenueSub";
            this.lblKpiRevenueSub.Size = new System.Drawing.Size(224, 18);
            this.lblKpiRevenueSub.TabIndex = 2;
            this.lblKpiRevenueSub.Text = "Các phiếu đã tất toán";
            // 
            // lblKpiRevenueValue
            // 
            this.lblKpiRevenueValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiRevenueValue.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblKpiRevenueValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.lblKpiRevenueValue.Location = new System.Drawing.Point(14, 30);
            this.lblKpiRevenueValue.Name = "lblKpiRevenueValue";
            this.lblKpiRevenueValue.Size = new System.Drawing.Size(224, 34);
            this.lblKpiRevenueValue.TabIndex = 1;
            this.lblKpiRevenueValue.Text = "0 đ";
            this.lblKpiRevenueValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiRevenueTitle
            // 
            this.lblKpiRevenueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKpiRevenueTitle.Location = new System.Drawing.Point(14, 10);
            this.lblKpiRevenueTitle.Name = "lblKpiRevenueTitle";
            this.lblKpiRevenueTitle.Size = new System.Drawing.Size(224, 20);
            this.lblKpiRevenueTitle.TabIndex = 0;
            this.lblKpiRevenueTitle.Text = "DOANH THU THÁNG NÀY";
            // 
            // pnlKpi3
            // 
            this.pnlKpi3.BackColor = System.Drawing.Color.White;
            this.pnlKpi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi3.Controls.Add(this.lblKpiOverdueSub);
            this.pnlKpi3.Controls.Add(this.lblKpiOverdueValue);
            this.pnlKpi3.Controls.Add(this.lblKpiOverdueTitle);
            this.pnlKpi3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpi3.Location = new System.Drawing.Point(526, 0);
            this.pnlKpi3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pnlKpi3.Name = "pnlKpi3";
            this.pnlKpi3.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlKpi3.Size = new System.Drawing.Size(248, 94);
            this.pnlKpi3.TabIndex = 2;
            // 
            // lblKpiOverdueSub
            // 
            this.lblKpiOverdueSub.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblKpiOverdueSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKpiOverdueSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblKpiOverdueSub.Location = new System.Drawing.Point(14, 64);
            this.lblKpiOverdueSub.Name = "lblKpiOverdueSub";
            this.lblKpiOverdueSub.Size = new System.Drawing.Size(218, 18);
            this.lblKpiOverdueSub.TabIndex = 2;
            this.lblKpiOverdueSub.Text = "Cần liên hệ thu hồi";
            // 
            // lblKpiOverdueValue
            // 
            this.lblKpiOverdueValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiOverdueValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiOverdueValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblKpiOverdueValue.Location = new System.Drawing.Point(14, 30);
            this.lblKpiOverdueValue.Name = "lblKpiOverdueValue";
            this.lblKpiOverdueValue.Size = new System.Drawing.Size(218, 34);
            this.lblKpiOverdueValue.TabIndex = 1;
            this.lblKpiOverdueValue.Text = "0";
            this.lblKpiOverdueValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiOverdueTitle
            // 
            this.lblKpiOverdueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiOverdueTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiOverdueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKpiOverdueTitle.Location = new System.Drawing.Point(14, 10);
            this.lblKpiOverdueTitle.Name = "lblKpiOverdueTitle";
            this.lblKpiOverdueTitle.Size = new System.Drawing.Size(218, 20);
            this.lblKpiOverdueTitle.TabIndex = 0;
            this.lblKpiOverdueTitle.Text = "ĐƠN QUÁ HẠN";
            // 
            // pnlKpi2
            // 
            this.pnlKpi2.BackColor = System.Drawing.Color.White;
            this.pnlKpi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi2.Controls.Add(this.lblKpiActiveSub);
            this.pnlKpi2.Controls.Add(this.lblKpiActiveValue);
            this.pnlKpi2.Controls.Add(this.lblKpiActiveTitle);
            this.pnlKpi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpi2.Location = new System.Drawing.Point(266, 0);
            this.pnlKpi2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pnlKpi2.Name = "pnlKpi2";
            this.pnlKpi2.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlKpi2.Size = new System.Drawing.Size(248, 94);
            this.pnlKpi2.TabIndex = 1;
            // 
            // lblKpiActiveSub
            // 
            this.lblKpiActiveSub.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblKpiActiveSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKpiActiveSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKpiActiveSub.Location = new System.Drawing.Point(14, 64);
            this.lblKpiActiveSub.Name = "lblKpiActiveSub";
            this.lblKpiActiveSub.Size = new System.Drawing.Size(218, 18);
            this.lblKpiActiveSub.TabIndex = 2;
            this.lblKpiActiveSub.Text = "Chưa hoàn trả thiết bị";
            // 
            // lblKpiActiveValue
            // 
            this.lblKpiActiveValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiActiveValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiActiveValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblKpiActiveValue.Location = new System.Drawing.Point(14, 30);
            this.lblKpiActiveValue.Name = "lblKpiActiveValue";
            this.lblKpiActiveValue.Size = new System.Drawing.Size(218, 34);
            this.lblKpiActiveValue.TabIndex = 1;
            this.lblKpiActiveValue.Text = "0";
            this.lblKpiActiveValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiActiveTitle
            // 
            this.lblKpiActiveTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiActiveTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiActiveTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKpiActiveTitle.Location = new System.Drawing.Point(14, 10);
            this.lblKpiActiveTitle.Name = "lblKpiActiveTitle";
            this.lblKpiActiveTitle.Size = new System.Drawing.Size(218, 20);
            this.lblKpiActiveTitle.TabIndex = 0;
            this.lblKpiActiveTitle.Text = "PHIẾU ĐANG THUÊ";
            // 
            // pnlKpi1
            // 
            this.pnlKpi1.BackColor = System.Drawing.Color.White;
            this.pnlKpi1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi1.Controls.Add(this.lblKpiAvailableSub);
            this.pnlKpi1.Controls.Add(this.lblKpiAvailableValue);
            this.pnlKpi1.Controls.Add(this.lblKpiAvailableTitle);
            this.pnlKpi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpi1.Location = new System.Drawing.Point(0, 0);
            this.pnlKpi1.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlKpi1.Name = "pnlKpi1";
            this.pnlKpi1.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlKpi1.Size = new System.Drawing.Size(254, 94);
            this.pnlKpi1.TabIndex = 0;
            // 
            // lblKpiAvailableSub
            // 
            this.lblKpiAvailableSub.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblKpiAvailableSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKpiAvailableSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKpiAvailableSub.Location = new System.Drawing.Point(14, 64);
            this.lblKpiAvailableSub.Name = "lblKpiAvailableSub";
            this.lblKpiAvailableSub.Size = new System.Drawing.Size(224, 18);
            this.lblKpiAvailableSub.TabIndex = 2;
            this.lblKpiAvailableSub.Text = "Tổng 0 đơn vị khả dụng";
            // 
            // lblKpiAvailableValue
            // 
            this.lblKpiAvailableValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiAvailableValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiAvailableValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblKpiAvailableValue.Location = new System.Drawing.Point(14, 30);
            this.lblKpiAvailableValue.Name = "lblKpiAvailableValue";
            this.lblKpiAvailableValue.Size = new System.Drawing.Size(224, 34);
            this.lblKpiAvailableValue.TabIndex = 1;
            this.lblKpiAvailableValue.Text = "0";
            this.lblKpiAvailableValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKpiAvailableTitle
            // 
            this.lblKpiAvailableTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpiAvailableTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiAvailableTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKpiAvailableTitle.Location = new System.Drawing.Point(14, 10);
            this.lblKpiAvailableTitle.Name = "lblKpiAvailableTitle";
            this.lblKpiAvailableTitle.Size = new System.Drawing.Size(224, 20);
            this.lblKpiAvailableTitle.TabIndex = 0;
            this.lblKpiAvailableTitle.Text = "THIẾT BỊ SẴN SÀNG";
            // 
            // pnlChildHost
            // 
            this.pnlChildHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChildHost.Location = new System.Drawing.Point(20, 20);
            this.pnlChildHost.Name = "pnlChildHost";
            this.pnlChildHost.Size = new System.Drawing.Size(1040, 654);
            this.pnlChildHost.TabIndex = 1;
            this.pnlChildHost.Visible = false;
            // 
            // tmrSearchDebounce
            // 
            this.tmrSearchDebounce.Interval = 300;
            this.tmrSearchDebounce.Tick += new System.EventHandler(this.tmrSearchDebounce_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1320, 760);
            this.Controls.Add(this.pnlHost);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1160, 680);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Cho thuê Thiết bị - EquipmentRental";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlHost.ResumeLayout(false);
            this.pnlDashboard.ResumeLayout(false);
            this.pnlTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableEquipments)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinRate)).EndInit();
            this.tlpKpi.ResumeLayout(false);
            this.pnlKpi4.ResumeLayout(false);
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Panel pnlNavIndicator;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavEquipment;
        private System.Windows.Forms.Button btnNavCustomer;
        private System.Windows.Forms.Button btnNavCreateRental;
        private System.Windows.Forms.Button btnNavReturnRental;
        private System.Windows.Forms.Button btnNavReport;
        private System.Windows.Forms.Label lblSidebarFooter;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Button btnQuickRefresh;
        private System.Windows.Forms.Panel pnlHost;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Panel pnlChildHost;
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private System.Windows.Forms.Panel pnlKpi1;
        private System.Windows.Forms.Label lblKpiAvailableTitle;
        private System.Windows.Forms.Label lblKpiAvailableValue;
        private System.Windows.Forms.Label lblKpiAvailableSub;
        private System.Windows.Forms.Panel pnlKpi2;
        private System.Windows.Forms.Label lblKpiActiveTitle;
        private System.Windows.Forms.Label lblKpiActiveValue;
        private System.Windows.Forms.Label lblKpiActiveSub;
        private System.Windows.Forms.Panel pnlKpi3;
        private System.Windows.Forms.Label lblKpiOverdueTitle;
        private System.Windows.Forms.Label lblKpiOverdueValue;
        private System.Windows.Forms.Label lblKpiOverdueSub;
        private System.Windows.Forms.Panel pnlKpi4;
        private System.Windows.Forms.Label lblKpiRevenueTitle;
        private System.Windows.Forms.Label lblKpiRevenueValue;
        private System.Windows.Forms.Label lblKpiRevenueSub;
        private System.Windows.Forms.Panel pnlSpacer1;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblSearchKeyword;
        private System.Windows.Forms.TextBox txtSearchKeyword;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.ComboBox cboFilterCategory;
        private System.Windows.Forms.Label lblMinRate;
        private System.Windows.Forms.NumericUpDown nudMinRate;
        private System.Windows.Forms.Label lblMaxRate;
        private System.Windows.Forms.NumericUpDown nudMaxRate;
        private System.Windows.Forms.CheckBox chkOnlyAvailable;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.Panel pnlSpacer2;
        private System.Windows.Forms.Panel pnlTableCard;
        private System.Windows.Forms.Label lblGridHeader;
        private System.Windows.Forms.DataGridView dgvAvailableEquipments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqDailyRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqDeposit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqAvailable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEqTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Timer tmrSearchDebounce;
    }
}
