from pathlib import Path

root = Path(__file__).resolve().parents[2]
types = {}
props = []
links = []
def control(name, kind, **settings):
    types[name] = kind
    props.append((name, dict(Name='"'+name+'"', **settings)))
def add(parent, child, col=None, row=None):
    if col is None: links.append(f'{parent}.Controls.Add({child});')
    else: links.append(f'{parent}.Controls.Add({child}, {col}, {row});')
def rows(name, sizes):
    for mode, value in sizes:
        links.append(f'{name}.RowStyles.Add(new RowStyle(SizeType.{mode}, {value}F));')
def cols(name, sizes):
    for mode, value in sizes:
        links.append(f'{name}.ColumnStyles.Add(new ColumnStyle(SizeType.{mode}, {value}F));')
fill='DockStyle.Fill'
control('root','TableLayoutPanel',Dock=fill,Padding='new Padding(24, 12, 24, 14)',ColumnCount='2',RowCount='4',Size='new Size(1250, 700)',TabIndex='0')
cols('root',[('Percent',100),('Absolute',176)])
rows('root',[('Absolute',76),('Absolute',244),('Percent',100),('Absolute',30)])
control('title','Label',Text='"QUẢN LÝ NHÂN VIÊN THEO PHÒNG BAN"',Dock=fill,TextAlign='ContentAlignment.MiddleCenter',Font='new Font("Segoe UI", 20F, FontStyle.Bold)',ForeColor='Color.FromArgb(27, 63, 103)')
add('root','title',0,0);links.append('root.SetColumnSpan(title, 2);')
control('info','GroupBox',Text='"Thông tin nhân viên"',Dock=fill,Padding='new Padding(16, 20, 16, 12)',TabIndex='0')
add('root','info',0,1)
control('fields','TableLayoutPanel',Dock=fill,ColumnCount='4',RowCount='4')
cols('fields',[('Absolute',130),('Percent',53),('Absolute',125),('Percent',47)])
rows('fields',[('Percent',25)]*4);add('info','fields')
control('cboPhongBan','ComboBox',Dock=fill,DropDownStyle='ComboBoxStyle.DropDownList',TabIndex='0',AccessibleName='"Phòng ban"')
control('txtMaNV','TextBox',Dock=fill,MaxLength='20',TabIndex='1')
control('txtHoTen','TextBox',Dock=fill,MaxLength='100',TabIndex='2')
control('gender','FlowLayoutPanel',Dock=fill,TabIndex='3')
control('rdoNam','RadioButton',Text='"Nam"',AutoSize='true',Checked='true',TabIndex='0',TabStop='true')
control('rdoNu','RadioButton',Text='"Nữ"',AutoSize='true',TabIndex='1')
add('gender','rdoNam');add('gender','rdoNu')
control('dtpNgaySinh','DateTimePicker',Dock=fill,Format='DateTimePickerFormat.Custom',CustomFormat='"dd/MM/yyyy"',Value='new DateTime(2000, 1, 1)',TabIndex='4')
control('txtDiaChi','TextBox',Dock=fill,MaxLength='200',TabIndex='5')
control('txtLuong','TextBox',Dock=fill,MaxLength='25',TabIndex='6',PlaceholderText='"Ví dụ: 8.500.000"')
for label,text,child,col,row in [
 ('lblPhongBan','Phòng ban:','cboPhongBan',0,0),('lblMaNV','Mã nhân viên:','txtMaNV',0,1),
 ('lblHoTen','Họ và tên:','txtHoTen',0,2),('lblGioiTinh','Giới tính:','gender',0,3),
 ('lblNgaySinh','Ngày sinh:','dtpNgaySinh',2,0),('lblDiaChi','Địa chỉ:','txtDiaChi',2,1),('lblLuong','Lương (VNĐ):','txtLuong',2,2)]:
    control(label,'Label',Text='"'+text+'"',Dock=fill,TextAlign='ContentAlignment.TopLeft',Padding='new Padding(0, 6, 0, 0)',AutoSize='true')
    add('fields',label,col,row);add('fields',child,col+1,row)
    props.append((child,dict(Margin='new Padding(3, 3, 14, 3)')))
control('functions','GroupBox',Text='"Chức năng"',Dock=fill,Padding='new Padding(12, 20, 12, 12)',TabIndex='1',Margin='new Padding(14, 3, 3, 3)')
add('root','functions',1,1);links.append('root.SetRowSpan(functions, 2);')
control('buttons','TableLayoutPanel',Dock='DockStyle.Top',AutoSize='false',Size='new Size(140, 324)',ColumnCount='1',RowCount='6',GrowStyle='TableLayoutPanelGrowStyle.FixedSize')
rows('buttons',[('Absolute',54)]*6)
cols('buttons',[('Percent',100)]);add('functions','buttons')
for i,(name,text,icon) in enumerate([('btnMoi','Mới','▣'),('btnThem','Thêm','+'),('btnSua','Sửa','✎'),('btnXoa','Xóa','×'),('btnTimKiem','Tìm kiếm','⌕'),('btnThoat','Thoát','⏻')]):
    control(name,'Button',Text='"'+icon+'  '+text+'"',Size='new Size(140, 42)',Dock='DockStyle.Top',Margin='new Padding(0, 0, 0, 12)',FlatStyle='FlatStyle.Flat',BackColor='Color.White',ForeColor='Color.FromArgb(27, 63, 103)',TabIndex=str(i),TextAlign='ContentAlignment.MiddleLeft',Padding='new Padding(8, 0, 0, 0)')
    add('buttons',name,0,i)
control('list','GroupBox',Text='"Danh sách nhân viên"',Dock=fill,Padding='new Padding(10, 22, 10, 10)',TabIndex='2',Margin='new Padding(3, 14, 3, 3)')
add('root','list',0,2)
control('dgvNhanVien','DataGridView',Dock=fill,AutoGenerateColumns='false',ReadOnly='true',AllowUserToAddRows='false',AllowUserToDeleteRows='false',AllowUserToResizeRows='false',MultiSelect='false',SelectionMode='DataGridViewSelectionMode.FullRowSelect',BackgroundColor='Color.White',BorderStyle='BorderStyle.None',RowHeadersWidth='28',AutoSizeColumnsMode='DataGridViewAutoSizeColumnsMode.Fill',EnableHeadersVisualStyles='false',ColumnHeadersHeightSizeMode='DataGridViewColumnHeadersHeightSizeMode.AutoSize',AutoSizeRowsMode='DataGridViewAutoSizeRowsMode.AllCells',TabIndex='0')
add('list','dgvNhanVien')
styles={
 'headerStyle':dict(BackColor='Color.FromArgb(35, 73, 113)',ForeColor='Color.White',Font='new Font("Segoe UI", 10F, FontStyle.Bold)',Padding='new Padding(0, 8, 0, 8)'),
 'rowStyle':dict(Padding='new Padding(3, 6, 3, 6)',SelectionBackColor='Color.FromArgb(216, 231, 248)',SelectionForeColor='Color.FromArgb(20, 40, 60)'),
 'alternateStyle':dict(BackColor='Color.FromArgb(242, 246, 251)')}
gridcols=[]
for name,prop,title,weight,minimum,format_ in [('colMaNV','MaNV','Mã NV',65,65,''),('colHoTen','HoTen','Họ và tên',150,130,''),('colGioiTinh','GioiTinhText','Giới tính',90,85,''),('colNgaySinh','NgaySinh','Ngày sinh',95,90,'dd/MM/yyyy'),('colDiaChi','DiaChi','Địa chỉ',210,140,''),('colLuong','Luong','Lương',100,95,'#,##0.##'),('colPhongBan','TenPB','Phòng ban',145,130,'')]:
    types[name]='DataGridViewTextBoxColumn'; gridcols.append(name)
    props.append((name,dict(Name='"'+name+'"',DataPropertyName='"'+prop+'"',HeaderText='"'+title+'"',FillWeight=str(weight)+'F',MinimumWidth=str(minimum),ReadOnly='true',SortMode='DataGridViewColumnSortMode.NotSortable')))
    style=name+'Style';styles[style]={'Format':'"'+format_+'"'}
    if prop=='DiaChi': styles[style]['WrapMode']='DataGridViewTriState.True'
    if prop=='Luong': styles[style]['Alignment']='DataGridViewContentAlignment.MiddleRight'
    props.append((name,dict(DefaultCellStyle=style)))
props.append(('dgvNhanVien',dict(ColumnHeadersDefaultCellStyle='headerStyle',DefaultCellStyle='rowStyle',AlternatingRowsDefaultCellStyle='alternateStyle')))
links.append('dgvNhanVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { '+', '.join(gridcols)+' });')
control('lblStatus','Label',Text='"Đang nạp dữ liệu…"',Dock=fill,TextAlign='ContentAlignment.BottomLeft',ForeColor='Color.FromArgb(90, 105, 120)',Font='new Font("Segoe UI", 9F)')
add('root','lblStatus',0,3);links.append('root.SetColumnSpan(lblStatus, 2);')
form=dict(AutoScaleDimensions='new SizeF(96F, 96F)',AutoScaleMode='AutoScaleMode.Dpi',ClientSize='new Size(1250, 700)',MinimumSize='new Size(1150, 680)',Font='new Font("Segoe UI", 10F)',BackColor='Color.FromArgb(245, 247, 251)',Name='"MainForm"',Text='"Quản lý nhân viên – 24110202 – Nguyễn Đức Anh"',StartPosition='FormStartPosition.CenterScreen')
out=['#nullable enable','using System;','using System.Drawing;','using System.Windows.Forms;','','namespace GUI;','','partial class MainForm','{','    private System.ComponentModel.IContainer? components;']
out.extend('    private '+typ+' '+name+' = null!;' for name,typ in types.items())
out+=['','    protected override void Dispose(bool disposing)','    {','        if (disposing && components != null)','        {','            components.Dispose();','        }','        base.Dispose(disposing);','    }','','    private void InitializeComponent()','    {','        components = new System.ComponentModel.Container();']
for name in styles: out.append('        DataGridViewCellStyle '+name+' = new DataGridViewCellStyle();')
for name,typ in types.items(): out.append('        '+name+' = new '+typ+'();')
out.append('        ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();')
containers=[n for n,t in types.items() if t in ('TableLayoutPanel','GroupBox','FlowLayoutPanel')]
for n in containers:out.append('        '+n+'.SuspendLayout();')
out.append('        SuspendLayout();')
for name,settings in list(styles.items())+props:
    out+=['        // '+name]
    out.extend('        '+name+'.'+k+' = '+v+';' for k,v in settings.items())
out+=['        '+s for s in links]
out.extend('        '+k+' = '+v+';' for k,v in form.items())
out.append('        Controls.Add(root);')
out.append('        ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();')
for n in reversed(containers):out+=['        '+n+'.ResumeLayout(false);','        '+n+'.PerformLayout();']
out+=['        ResumeLayout(false);','    }','}']
# Match the explicit member references emitted by the WinForms serializer.
import re
text='\n'.join(out)+'\n'
begin=text.index('    private void InitializeComponent()')
head,body=text[:begin],text[begin:]
for name in sorted(types,key=len,reverse=True):
    body=re.sub(r'(?<![\w.\"])\b'+name+r'\b(?![\w\"])','this.'+name,body)
body=body.replace('        components =','        this.components =')
for name in form:
    body=body.replace('        '+name+' =','        this.'+name+' =')
body=body.replace('        Controls.Add(', '        this.Controls.Add(')
body=body.replace('        SuspendLayout();','        this.SuspendLayout();').replace('        ResumeLayout(false);','        this.ResumeLayout(false);')
(root/'GUI/MainForm.Designer.cs').write_text(head+body,encoding='utf-8-sig')
print('Generated',len(out),'lines of designer-compatible initialization.')
