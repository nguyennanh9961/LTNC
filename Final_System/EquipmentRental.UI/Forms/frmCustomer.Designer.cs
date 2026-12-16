namespace EquipmentRental.UI.Forms
{
    partial class frmCustomer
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
            System.Windows.Forms.DataGridViewCellStyle cusHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cusAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cusDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cusCenter1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cusCenter2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle histHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle histAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle histDefStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle histDate1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle histDate2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle histMoney1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle histMoney2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle histStatusStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlCusMain = new System.Windows.Forms.Panel();
            this.pnlCusGridCard = new System.Windows.Forms.Panel();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.colCusName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCusPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCusIdCard = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCusAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCusTotalOrders = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCusActiveOrders = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCusGridTitle = new System.Windows.Forms.Label();
            this.pnlCusSpacerV = new System.Windows.Forms.Panel();
            this.pnlCusSearch = new System.Windows.Forms.Panel();
            this.btnClearSearchCustomer = new System.Windows.Forms.Button();
            this.btnSearchCustomer = new System.Windows.Forms.Button();
            this.txtSearchCustomer = new System.Windows.Forms.TextBox();
            this.lblSearchCustomer = new System.Windows.Forms.Label();
            this.pnlCusRightSpacer = new System.Windows.Forms.Panel();
            this.pnlCusEditor = new System.Windows.Forms.Panel();
            this.btnCusClear = new System.Windows.Forms.Button();
            this.btnCusDelete = new System.Windows.Forms.Button();
            this.btnCusUpdate = new System.Windows.Forms.Button();
            this.btnCusAdd = new System.Windows.Forms.Button();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtIdentityCard = new System.Windows.Forms.TextBox();
            this.lblIdentityCard = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblCusEditorTitle = new System.Windows.Forms.Label();
            this.pnlBottomSpacer = new System.Windows.Forms.Panel();
            this.pnlHistoryCard = new System.Windows.Forms.Panel();
            this.dgvRentalHistory = new System.Windows.Forms.DataGridView();
            this.colHistOrderCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistRentDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistExpectedReturn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistEquipmentSummary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistTotalDeposit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistTotalAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistoryStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHistoryHeader = new System.Windows.Forms.Label();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlCusMain.SuspendLayout();
            this.pnlCusGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.pnlCusSearch.SuspendLayout();
            this.pnlCusEditor.SuspendLayout();
            this.pnlHistoryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentalHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCusMain
            // 
            this.pnlCusMain.Controls.Add(this.pnlCusGridCard);
            this.pnlCusMain.Controls.Add(this.pnlCusSpacerV);
            this.pnlCusMain.Controls.Add(this.pnlCusSearch);
            this.pnlCusMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCusMain.Location = new System.Drawing.Point(0, 0);
            this.pnlCusMain.Name = "pnlCusMain";
            this.pnlCusMain.Size = new System.Drawing.Size(678, 412);
            this.pnlCusMain.TabIndex = 0;
            // 
            // pnlCusGridCard
            // 
            this.pnlCusGridCard.BackColor = System.Drawing.Color.White;
            this.pnlCusGridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCusGridCard.Controls.Add(this.dgvCustomers);
            this.pnlCusGridCard.Controls.Add(this.lblCusGridTitle);
            this.pnlCusGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCusGridCard.Location = new System.Drawing.Point(0, 74);
            this.pnlCusGridCard.Name = "pnlCusGridCard";
            this.pnlCusGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCusGridCard.Size = new System.Drawing.Size(678, 338);
            this.pnlCusGridCard.TabIndex = 2;
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.AllowUserToResizeRows = false;
            cusAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            cusAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cusAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            cusAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            cusAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            cusAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvCustomers.AlternatingRowsDefaultCellStyle = cusAltStyle;
            this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvCustomers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCustomers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            cusHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cusHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            cusHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            cusHeaderStyle.ForeColor = System.Drawing.Color.White;
            cusHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            cusHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            cusHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            cusHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCustomers.ColumnHeadersDefaultCellStyle = cusHeaderStyle;
            this.dgvCustomers.ColumnHeadersHeight = 40;
            this.dgvCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCusName,
            this.colCusPhone,
            this.colCusIdCard,
            this.colCusAddress,
            this.colCusTotalOrders,
            this.colCusActiveOrders});
            cusDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cusDefStyle.BackColor = System.Drawing.Color.White;
            cusDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cusDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            cusDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            cusDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            cusDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            cusDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCustomers.DefaultCellStyle = cusDefStyle;
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCustomers.EnableHeadersVisualStyles = false;
            this.dgvCustomers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvCustomers.Location = new System.Drawing.Point(12, 38);
            this.dgvCustomers.MultiSelect = false;
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.RowHeadersVisible = false;
            this.dgvCustomers.RowTemplate.Height = 36;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(652, 286);
            this.dgvCustomers.TabIndex = 1;
            this.dgvCustomers.SelectionChanged += new System.EventHandler(this.dgvCustomers_SelectionChanged);
            // 
            // colCusName
            // 
            this.colCusName.DataPropertyName = "FullName";
            this.colCusName.FillWeight = 24F;
            this.colCusName.HeaderText = "Họ và tên";
            this.colCusName.Name = "colCusName";
            this.colCusName.ReadOnly = true;
            // 
            // colCusPhone
            // 
            this.colCusPhone.DataPropertyName = "Phone";
            this.colCusPhone.FillWeight = 16F;
            this.colCusPhone.HeaderText = "Số điện thoại";
            this.colCusPhone.Name = "colCusPhone";
            this.colCusPhone.ReadOnly = true;
            // 
            // colCusIdCard
            // 
            this.colCusIdCard.DataPropertyName = "IdentityCard";
            this.colCusIdCard.FillWeight = 18F;
            this.colCusIdCard.HeaderText = "CCCD/CMND";
            this.colCusIdCard.Name = "colCusIdCard";
            this.colCusIdCard.ReadOnly = true;
            // 
            // colCusAddress
            // 
            this.colCusAddress.DataPropertyName = "Address";
            this.colCusAddress.FillWeight = 26F;
            this.colCusAddress.HeaderText = "Địa chỉ";
            this.colCusAddress.Name = "colCusAddress";
            this.colCusAddress.ReadOnly = true;
            // 
            // colCusTotalOrders
            // 
            this.colCusTotalOrders.DataPropertyName = "TotalOrders";
            cusCenter1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colCusTotalOrders.DefaultCellStyle = cusCenter1;
            this.colCusTotalOrders.FillWeight = 8F;
            this.colCusTotalOrders.HeaderText = "Tổng đơn";
            this.colCusTotalOrders.Name = "colCusTotalOrders";
            this.colCusTotalOrders.ReadOnly = true;
            // 
            // colCusActiveOrders
            // 
            this.colCusActiveOrders.DataPropertyName = "ActiveOrders";
            cusCenter2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colCusActiveOrders.DefaultCellStyle = cusCenter2;
            this.colCusActiveOrders.FillWeight = 8F;
            this.colCusActiveOrders.HeaderText = "Đang thuê";
            this.colCusActiveOrders.Name = "colCusActiveOrders";
            this.colCusActiveOrders.ReadOnly = true;
            // 
            // lblCusGridTitle
            // 
            this.lblCusGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCusGridTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCusGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCusGridTitle.Location = new System.Drawing.Point(12, 12);
            this.lblCusGridTitle.Name = "lblCusGridTitle";
            this.lblCusGridTitle.Size = new System.Drawing.Size(652, 26);
            this.lblCusGridTitle.TabIndex = 0;
            this.lblCusGridTitle.Text = "Danh sách Khách hàng";
            // 
            // pnlCusSpacerV
            // 
            this.pnlCusSpacerV.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCusSpacerV.Location = new System.Drawing.Point(0, 62);
            this.pnlCusSpacerV.Name = "pnlCusSpacerV";
            this.pnlCusSpacerV.Size = new System.Drawing.Size(678, 12);
            this.pnlCusSpacerV.TabIndex = 1;
            // 
            // pnlCusSearch
            // 
            this.pnlCusSearch.BackColor = System.Drawing.Color.White;
            this.pnlCusSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCusSearch.Controls.Add(this.btnClearSearchCustomer);
            this.pnlCusSearch.Controls.Add(this.btnSearchCustomer);
            this.pnlCusSearch.Controls.Add(this.txtSearchCustomer);
            this.pnlCusSearch.Controls.Add(this.lblSearchCustomer);
            this.pnlCusSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCusSearch.Location = new System.Drawing.Point(0, 0);
            this.pnlCusSearch.Name = "pnlCusSearch";
            this.pnlCusSearch.Size = new System.Drawing.Size(678, 62);
            this.pnlCusSearch.TabIndex = 0;
            // 
            // btnClearSearchCustomer
            // 
            this.btnClearSearchCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearSearchCustomer.BackColor = System.Drawing.Color.White;
            this.btnClearSearchCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearSearchCustomer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnClearSearchCustomer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnClearSearchCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSearchCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearSearchCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnClearSearchCustomer.Location = new System.Drawing.Point(578, 16);
            this.btnClearSearchCustomer.Name = "btnClearSearchCustomer";
            this.btnClearSearchCustomer.Size = new System.Drawing.Size(84, 36);
            this.btnClearSearchCustomer.TabIndex = 3;
            this.btnClearSearchCustomer.Text = "Đặt lại";
            this.btnClearSearchCustomer.UseVisualStyleBackColor = false;
            this.btnClearSearchCustomer.Click += new System.EventHandler(this.btnClearSearchCustomer_Click);
            // 
            // btnSearchCustomer
            // 
            this.btnSearchCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSearchCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchCustomer.FlatAppearance.BorderSize = 0;
            this.btnSearchCustomer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnSearchCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearchCustomer.ForeColor = System.Drawing.Color.White;
            this.btnSearchCustomer.Location = new System.Drawing.Point(482, 16);
            this.btnSearchCustomer.Name = "btnSearchCustomer";
            this.btnSearchCustomer.Size = new System.Drawing.Size(88, 36);
            this.btnSearchCustomer.TabIndex = 2;
            this.btnSearchCustomer.Text = "Tìm kiếm";
            this.btnSearchCustomer.UseVisualStyleBackColor = false;
            this.btnSearchCustomer.Click += new System.EventHandler(this.btnSearchCustomer_Click);
            // 
            // txtSearchCustomer
            // 
            this.txtSearchCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearchCustomer.Location = new System.Drawing.Point(14, 23);
            this.txtSearchCustomer.Name = "txtSearchCustomer";
            this.txtSearchCustomer.PlaceholderText = "Tìm theo tên, số điện thoại hoặc số CCCD...";
            this.txtSearchCustomer.Size = new System.Drawing.Size(456, 24);
            this.txtSearchCustomer.TabIndex = 1;
            this.txtSearchCustomer.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchCustomer_KeyDown);
            // 
            // lblSearchCustomer
            // 
            this.lblSearchCustomer.AutoSize = true;
            this.lblSearchCustomer.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSearchCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSearchCustomer.Location = new System.Drawing.Point(14, 5);
            this.lblSearchCustomer.Name = "lblSearchCustomer";
            this.lblSearchCustomer.Size = new System.Drawing.Size(124, 15);
            this.lblSearchCustomer.TabIndex = 0;
            this.lblSearchCustomer.Text = "Tra cứu khách hàng";
            // 
            // pnlCusRightSpacer
            // 
            this.pnlCusRightSpacer.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlCusRightSpacer.Location = new System.Drawing.Point(678, 0);
            this.pnlCusRightSpacer.Name = "pnlCusRightSpacer";
            this.pnlCusRightSpacer.Size = new System.Drawing.Size(12, 412);
            this.pnlCusRightSpacer.TabIndex = 1;
            // 
            // pnlCusEditor
            // 
            this.pnlCusEditor.BackColor = System.Drawing.Color.White;
            this.pnlCusEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCusEditor.Controls.Add(this.btnCusClear);
            this.pnlCusEditor.Controls.Add(this.btnCusDelete);
            this.pnlCusEditor.Controls.Add(this.btnCusUpdate);
            this.pnlCusEditor.Controls.Add(this.btnCusAdd);
            this.pnlCusEditor.Controls.Add(this.txtAddress);
            this.pnlCusEditor.Controls.Add(this.lblAddress);
            this.pnlCusEditor.Controls.Add(this.txtIdentityCard);
            this.pnlCusEditor.Controls.Add(this.lblIdentityCard);
            this.pnlCusEditor.Controls.Add(this.txtPhone);
            this.pnlCusEditor.Controls.Add(this.lblPhone);
            this.pnlCusEditor.Controls.Add(this.txtFullName);
            this.pnlCusEditor.Controls.Add(this.lblFullName);
            this.pnlCusEditor.Controls.Add(this.lblCusEditorTitle);
            this.pnlCusEditor.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlCusEditor.Location = new System.Drawing.Point(690, 0);
            this.pnlCusEditor.Name = "pnlCusEditor";
            this.pnlCusEditor.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCusEditor.Size = new System.Drawing.Size(350, 412);
            this.pnlCusEditor.TabIndex = 2;
            // 
            // btnCusClear
            // 
            this.btnCusClear.BackColor = System.Drawing.Color.White;
            this.btnCusClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCusClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnCusClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnCusClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCusClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCusClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnCusClear.Location = new System.Drawing.Point(178, 356);
            this.btnCusClear.Name = "btnCusClear";
            this.btnCusClear.Size = new System.Drawing.Size(150, 36);
            this.btnCusClear.TabIndex = 12;
            this.btnCusClear.Text = "Làm mới form";
            this.btnCusClear.UseVisualStyleBackColor = false;
            this.btnCusClear.Click += new System.EventHandler(this.btnCusClear_Click);
            // 
            // btnCusDelete
            // 
            this.btnCusDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnCusDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCusDelete.FlatAppearance.BorderSize = 0;
            this.btnCusDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCusDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCusDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCusDelete.ForeColor = System.Drawing.Color.White;
            this.btnCusDelete.Location = new System.Drawing.Point(18, 356);
            this.btnCusDelete.Name = "btnCusDelete";
            this.btnCusDelete.Size = new System.Drawing.Size(150, 36);
            this.btnCusDelete.TabIndex = 11;
            this.btnCusDelete.Text = "Xóa khách hàng";
            this.btnCusDelete.UseVisualStyleBackColor = false;
            this.btnCusDelete.Click += new System.EventHandler(this.btnCusDelete_Click);
            // 
            // btnCusUpdate
            // 
            this.btnCusUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCusUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCusUpdate.FlatAppearance.BorderSize = 0;
            this.btnCusUpdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCusUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCusUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCusUpdate.ForeColor = System.Drawing.Color.White;
            this.btnCusUpdate.Location = new System.Drawing.Point(178, 310);
            this.btnCusUpdate.Name = "btnCusUpdate";
            this.btnCusUpdate.Size = new System.Drawing.Size(150, 36);
            this.btnCusUpdate.TabIndex = 10;
            this.btnCusUpdate.Text = "Cập nhật";
            this.btnCusUpdate.UseVisualStyleBackColor = false;
            this.btnCusUpdate.Click += new System.EventHandler(this.btnCusUpdate_Click);
            // 
            // btnCusAdd
            // 
            this.btnCusAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnCusAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCusAdd.FlatAppearance.BorderSize = 0;
            this.btnCusAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this.btnCusAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCusAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCusAdd.ForeColor = System.Drawing.Color.White;
            this.btnCusAdd.Location = new System.Drawing.Point(18, 310);
            this.btnCusAdd.Name = "btnCusAdd";
            this.btnCusAdd.Size = new System.Drawing.Size(150, 36);
            this.btnCusAdd.TabIndex = 9;
            this.btnCusAdd.Text = "Thêm khách hàng";
            this.btnCusAdd.UseVisualStyleBackColor = false;
            this.btnCusAdd.Click += new System.EventHandler(this.btnCusAdd_Click);
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAddress.Location = new System.Drawing.Point(18, 246);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(310, 48);
            this.txtAddress.TabIndex = 8;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAddress.Location = new System.Drawing.Point(18, 226);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(49, 15);
            this.lblAddress.TabIndex = 7;
            this.lblAddress.Text = "Địa chỉ";
            // 
            // txtIdentityCard
            // 
            this.txtIdentityCard.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtIdentityCard.Location = new System.Drawing.Point(18, 190);
            this.txtIdentityCard.Name = "txtIdentityCard";
            this.txtIdentityCard.Size = new System.Drawing.Size(310, 24);
            this.txtIdentityCard.TabIndex = 6;
            // 
            // lblIdentityCard
            // 
            this.lblIdentityCard.AutoSize = true;
            this.lblIdentityCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIdentityCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblIdentityCard.Location = new System.Drawing.Point(18, 170);
            this.lblIdentityCard.Name = "lblIdentityCard";
            this.lblIdentityCard.Size = new System.Drawing.Size(98, 15);
            this.lblIdentityCard.TabIndex = 5;
            this.lblIdentityCard.Text = "Số CCCD/CMND *";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPhone.Location = new System.Drawing.Point(18, 134);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(310, 24);
            this.txtPhone.TabIndex = 4;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPhone.Location = new System.Drawing.Point(18, 114);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(92, 15);
            this.lblPhone.TabIndex = 3;
            this.lblPhone.Text = "Số điện thoại *";
            // 
            // txtFullName
            // 
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFullName.Location = new System.Drawing.Point(18, 76);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(310, 24);
            this.txtFullName.TabIndex = 2;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblFullName.Location = new System.Drawing.Point(18, 56);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(76, 15);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Họ và tên *";
            // 
            // lblCusEditorTitle
            // 
            this.lblCusEditorTitle.AutoSize = true;
            this.lblCusEditorTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCusEditorTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCusEditorTitle.Location = new System.Drawing.Point(18, 16);
            this.lblCusEditorTitle.Name = "lblCusEditorTitle";
            this.lblCusEditorTitle.Size = new System.Drawing.Size(171, 20);
            this.lblCusEditorTitle.TabIndex = 0;
            this.lblCusEditorTitle.Text = "Thông tin Khách hàng";
            // 
            // pnlBottomSpacer
            // 
            this.pnlBottomSpacer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomSpacer.Location = new System.Drawing.Point(0, 412);
            this.pnlBottomSpacer.Name = "pnlBottomSpacer";
            this.pnlBottomSpacer.Size = new System.Drawing.Size(1040, 12);
            this.pnlBottomSpacer.TabIndex = 3;
            // 
            // pnlHistoryCard
            // 
            this.pnlHistoryCard.BackColor = System.Drawing.Color.White;
            this.pnlHistoryCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHistoryCard.Controls.Add(this.dgvRentalHistory);
            this.pnlHistoryCard.Controls.Add(this.lblHistoryHeader);
            this.pnlHistoryCard.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHistoryCard.Location = new System.Drawing.Point(0, 424);
            this.pnlHistoryCard.Name = "pnlHistoryCard";
            this.pnlHistoryCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlHistoryCard.Size = new System.Drawing.Size(1040, 226);
            this.pnlHistoryCard.TabIndex = 4;
            // 
            // dgvRentalHistory
            // 
            this.dgvRentalHistory.AllowUserToAddRows = false;
            this.dgvRentalHistory.AllowUserToDeleteRows = false;
            this.dgvRentalHistory.AllowUserToResizeRows = false;
            histAltStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            histAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            histAltStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            histAltStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            histAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            histAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.dgvRentalHistory.AlternatingRowsDefaultCellStyle = histAltStyle;
            this.dgvRentalHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRentalHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvRentalHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvRentalHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRentalHistory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            histHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            histHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            histHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            histHeaderStyle.ForeColor = System.Drawing.Color.White;
            histHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            histHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            histHeaderStyle.SelectionForeColor = System.Drawing.Color.White;
            histHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRentalHistory.ColumnHeadersDefaultCellStyle = histHeaderStyle;
            this.dgvRentalHistory.ColumnHeadersHeight = 40;
            this.dgvRentalHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRentalHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHistOrderCode,
            this.colHistRentDate,
            this.colHistExpectedReturn,
            this.colHistEquipmentSummary,
            this.colHistTotalDeposit,
            this.colHistTotalAmount,
            this.colHistoryStatus});
            histDefStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            histDefStyle.BackColor = System.Drawing.Color.White;
            histDefStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            histDefStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            histDefStyle.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            histDefStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            histDefStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            histDefStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRentalHistory.DefaultCellStyle = histDefStyle;
            this.dgvRentalHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRentalHistory.EnableHeadersVisualStyles = false;
            this.dgvRentalHistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvRentalHistory.Location = new System.Drawing.Point(12, 38);
            this.dgvRentalHistory.MultiSelect = false;
            this.dgvRentalHistory.Name = "dgvRentalHistory";
            this.dgvRentalHistory.ReadOnly = true;
            this.dgvRentalHistory.RowHeadersVisible = false;
            this.dgvRentalHistory.RowTemplate.Height = 36;
            this.dgvRentalHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRentalHistory.Size = new System.Drawing.Size(1014, 174);
            this.dgvRentalHistory.TabIndex = 1;
            this.dgvRentalHistory.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRentalHistory_CellFormatting);
            // 
            // colHistOrderCode
            // 
            this.colHistOrderCode.DataPropertyName = "OrderCode";
            this.colHistOrderCode.FillWeight = 14F;
            this.colHistOrderCode.HeaderText = "Mã phiếu";
            this.colHistOrderCode.Name = "colHistOrderCode";
            this.colHistOrderCode.ReadOnly = true;
            // 
            // colHistRentDate
            // 
            this.colHistRentDate.DataPropertyName = "RentDate";
            histDate1.Format = "dd/MM/yyyy";
            this.colHistRentDate.DefaultCellStyle = histDate1;
            this.colHistRentDate.FillWeight = 11F;
            this.colHistRentDate.HeaderText = "Ngày thuê";
            this.colHistRentDate.Name = "colHistRentDate";
            this.colHistRentDate.ReadOnly = true;
            // 
            // colHistExpectedReturn
            // 
            this.colHistExpectedReturn.DataPropertyName = "ExpectedReturnDate";
            histDate2.Format = "dd/MM/yyyy";
            this.colHistExpectedReturn.DefaultCellStyle = histDate2;
            this.colHistExpectedReturn.FillWeight = 11F;
            this.colHistExpectedReturn.HeaderText = "Hẹn trả";
            this.colHistExpectedReturn.Name = "colHistExpectedReturn";
            this.colHistExpectedReturn.ReadOnly = true;
            // 
            // colHistEquipmentSummary
            // 
            this.colHistEquipmentSummary.DataPropertyName = "EquipmentSummary";
            this.colHistEquipmentSummary.FillWeight = 28F;
            this.colHistEquipmentSummary.HeaderText = "Thiết bị đã thuê";
            this.colHistEquipmentSummary.Name = "colHistEquipmentSummary";
            this.colHistEquipmentSummary.ReadOnly = true;
            // 
            // colHistTotalDeposit
            // 
            this.colHistTotalDeposit.DataPropertyName = "TotalDeposit";
            histMoney1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            histMoney1.Format = "N0";
            this.colHistTotalDeposit.DefaultCellStyle = histMoney1;
            this.colHistTotalDeposit.FillWeight = 12F;
            this.colHistTotalDeposit.HeaderText = "Tiền cọc";
            this.colHistTotalDeposit.Name = "colHistTotalDeposit";
            this.colHistTotalDeposit.ReadOnly = true;
            // 
            // colHistTotalAmount
            // 
            this.colHistTotalAmount.DataPropertyName = "TotalAmount";
            histMoney2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            histMoney2.Format = "N0";
            this.colHistTotalAmount.DefaultCellStyle = histMoney2;
            this.colHistTotalAmount.FillWeight = 13F;
            this.colHistTotalAmount.HeaderText = "Tổng thanh toán";
            this.colHistTotalAmount.Name = "colHistTotalAmount";
            this.colHistTotalAmount.ReadOnly = true;
            // 
            // colHistoryStatus
            // 
            this.colHistoryStatus.DataPropertyName = "Status";
            histStatusStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colHistoryStatus.DefaultCellStyle = histStatusStyle;
            this.colHistoryStatus.FillWeight = 11F;
            this.colHistoryStatus.HeaderText = "Trạng thái";
            this.colHistoryStatus.Name = "colHistoryStatus";
            this.colHistoryStatus.ReadOnly = true;
            // 
            // lblHistoryHeader
            // 
            this.lblHistoryHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistoryHeader.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblHistoryHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblHistoryHeader.Location = new System.Drawing.Point(12, 12);
            this.lblHistoryHeader.Name = "lblHistoryHeader";
            this.lblHistoryHeader.Size = new System.Drawing.Size(1014, 26);
            this.lblHistoryHeader.TabIndex = 0;
            this.lblHistoryHeader.Text = "Lịch sử thuê thiết bị của khách hàng (Truy vấn đa bảng)";
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // frmCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1040, 650);
            this.Controls.Add(this.pnlCusMain);
            this.Controls.Add(this.pnlCusRightSpacer);
            this.Controls.Add(this.pnlCusEditor);
            this.Controls.Add(this.pnlBottomSpacer);
            this.Controls.Add(this.pnlHistoryCard);
            this.Name = "frmCustomer";
            this.Text = "Quản lý Khách hàng & Lịch sử thuê";
            this.Load += new System.EventHandler(this.frmCustomer_Load);
            this.pnlCusMain.ResumeLayout(false);
            this.pnlCusGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.pnlCusSearch.ResumeLayout(false);
            this.pnlCusSearch.PerformLayout();
            this.pnlCusEditor.ResumeLayout(false);
            this.pnlCusEditor.PerformLayout();
            this.pnlHistoryCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentalHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlCusMain;
        private System.Windows.Forms.Panel pnlCusSearch;
        private System.Windows.Forms.Label lblSearchCustomer;
        private System.Windows.Forms.TextBox txtSearchCustomer;
        private System.Windows.Forms.Button btnSearchCustomer;
        private System.Windows.Forms.Button btnClearSearchCustomer;
        private System.Windows.Forms.Panel pnlCusSpacerV;
        private System.Windows.Forms.Panel pnlCusGridCard;
        private System.Windows.Forms.Label lblCusGridTitle;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCusName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCusPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCusIdCard;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCusAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCusTotalOrders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCusActiveOrders;
        private System.Windows.Forms.Panel pnlCusRightSpacer;
        private System.Windows.Forms.Panel pnlCusEditor;
        private System.Windows.Forms.Label lblCusEditorTitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblIdentityCard;
        private System.Windows.Forms.TextBox txtIdentityCard;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnCusAdd;
        private System.Windows.Forms.Button btnCusUpdate;
        private System.Windows.Forms.Button btnCusDelete;
        private System.Windows.Forms.Button btnCusClear;
        private System.Windows.Forms.Panel pnlBottomSpacer;
        private System.Windows.Forms.Panel pnlHistoryCard;
        private System.Windows.Forms.Label lblHistoryHeader;
        private System.Windows.Forms.DataGridView dgvRentalHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistOrderCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistRentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistExpectedReturn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistEquipmentSummary;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistTotalDeposit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistTotalAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryStatus;
        private System.Windows.Forms.ErrorProvider errProvider;
    }
}
