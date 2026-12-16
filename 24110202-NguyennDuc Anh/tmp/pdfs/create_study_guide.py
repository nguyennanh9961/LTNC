from pathlib import Path
import re, textwrap, html
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, PageBreak, Preformatted, KeepTogether
from reportlab.platypus.tableofcontents import TableOfContents
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.enums import TA_CENTER
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.pagesizes import A4

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'output/pdf'; OUT.mkdir(parents=True, exist_ok=True)
pdfmetrics.registerFont(TTFont('VN','C:/Windows/Fonts/arial.ttf'))
pdfmetrics.registerFont(TTFont('VNB','C:/Windows/Fonts/arialbd.ttf'))
pdfmetrics.registerFont(TTFont('Code','C:/Windows/Fonts/consola.ttf'))
pdfmetrics.registerFontFamily('VN',normal='VN',bold='VNB',italic='VN',boldItalic='VNB')
S=getSampleStyleSheet()
S.add(ParagraphStyle(name='BodyVN',fontName='VN',fontSize=10,leading=14,spaceAfter=6,textColor=colors.HexColor('#243447')))
S.add(ParagraphStyle(name='H1VN',fontName='VNB',fontSize=20,leading=27,spaceAfter=17,textColor=colors.HexColor('#123e60')))
S.add(ParagraphStyle(name='H2VN',fontName='VNB',fontSize=13,leading=18,spaceBefore=13,spaceAfter=9,textColor=colors.HexColor('#126b78'),keepWithNext=True))
S.add(ParagraphStyle(name='CodeVN',fontName='Code',fontSize=7,leading=9.5,backColor=colors.HexColor('#f0f4f8'),borderPadding=7,spaceBefore=6,spaceAfter=11))
S.add(ParagraphStyle(name='SmallVN',fontName='VN',fontSize=8,leading=11,spaceAfter=6,textColor=colors.HexColor('#596a79')))
story=[]; audit=[]
def p(t): story.append(Paragraph(t,S['BodyVN']))
def note(t): p('<b>Điểm dễ nhầm:</b> '+t)
def h(t): story.append(Paragraph(t,S['H2VN']))
def chapter(t):
    if story: story.append(PageBreak())
    story.append(Paragraph(t,S['H1VN']))
def code(t):
    wrapped=[]
    for line in t.splitlines():
        wrapped.extend(textwrap.wrap(line, width=94,replace_whitespace=False,drop_whitespace=False,subsequent_indent='       ') or [''])
    story.append(Preformatted('\n'.join(wrapped),S['CodeVN']))
def source(file,start=None,end=None,method=None):
    lines=(ROOT/file).read_text(encoding='utf-8-sig').splitlines()
    if method:
        start=next(i+1 for i,l in enumerate(lines) if method in l)
        # Match the method body. All core methods here use balanced blocks.
        end=start; count=0; seen=False
        for i in range(start-1,len(lines)):
            count+=lines[i].count('{')-lines[i].count('}')
            seen=seen or '{' in lines[i]
            end=i+1
            if seen and count==0: break
    start=start or 1; end=end or len(lines)
    story.append(Paragraph(html.escape(f'Mở {file} | dòng {start}-{end} (số dòng của bản chụp mã nguồn hiện tại)'),S['SmallVN']))
    code('\n'.join(f'{i+1:>3}  {lines[i]}' for i in range(start-1,end)))
    audit.append((file,start,end))
def steps(*items):
    for i,t in enumerate(items,1): p(f'<b>{i}.</b> {t}')
def oral(t): p('<b>Cách trả lời với cô:</b> “'+t+'”')

chapter('ÔN TẬP CHUYÊN SÂU\nQUẢN LÝ NHÂN VIÊN')
p('<b>Windows Forms - C# - Entity Framework Core - MySQL - Three-Layer</b>')
p('Sinh viên: <b>24110202 - Nguyễn Đức Anh</b>. Tài liệu giải thích theo mã nguồn trong thư mục bài tập, phục vụ hiểu bài, thao tác trong Visual Studio và vấn đáp từ Câu 1 đến Câu 4.')
p('Bản biên soạn: 21/11/2026. Các đoạn code được đọc trực tiếp từ file đang có; tài liệu không sửa mã nguồn và không coi mọi chú thích trong code là mô tả đúng hành vi.')
h('Cách học với tài liệu này')
steps('Đọc phần nền tảng để phân biệt giao diện, bộ nhớ và database.', 'Mở solution bên cạnh. Mỗi bài học ghi rõ file và số dòng cần chỉ.', 'Đọc code trước, tự đoán đầu vào - xử lý - đầu ra, rồi đối chiếu phân tích.', 'Lần theo luồng GUI → BLL → DAL → MySQL. Khi thấy LINQ, xác định nguồn là DbSet hay dữ liệu trong RAM.', 'Thực hành từng ca thử và dùng câu hỏi cuối tài liệu để tự vấn đáp.')
note('Đề có các từ “thể loại”, “sách”, “số lượng” không khớp mô hình nhân viên. Bản hiện tại dùng phòng ban, nhân viên và lương lớn hơn 0; không có cột số lượng. Khi nộp/vấn đáp, nêu rõ điểm lệch của đề.')
p('SQL trong tài liệu là SQL minh họa tương đương, không khẳng định giống từng ký tự với SQL provider sinh ra. Các trạng thái “đã kiểm tra” trong lịch sử bài không thay thế việc chạy lại trên môi trường hiện tại.')
chapter('Mục lục')
toc=TableOfContents(); toc.levelStyles=[ParagraphStyle(name='TOCVN',fontName='VN',fontSize=9,leading=12,leftIndent=0,firstLineIndent=0,spaceBefore=3)]
story.append(toc)

chapter('01. Nền tảng từ zero')
h('1.1. Mỗi công nghệ có một nhiệm vụ')
p('<b>C#</b> là ngôn ngữ viết chương trình. <b>.NET</b> là nền tảng và thư viện chạy chương trình. <b>WinForms</b> cung cấp Form, TextBox, Button. <b>EF Core</b> ánh xạ đối tượng với database. <b>Pomelo</b> là provider để EF dùng MySQL. <b>MySQL Server</b> thực sự quản lý dữ liệu. Visual Studio là công cụ phát triển, không phải database.')
h('1.2. Lớp, đối tượng, thuộc tính và phương thức')
code('public class NhanVien\n{\n    public string HoTen { get; set; } = "";\n}\nvar an = new NhanVien { HoTen = "Nguyễn Văn An" };')
p('Lớp là mô tả kiểu dữ liệu; an là một đối tượng cụ thể. HoTen là thuộc tính: get cho đọc, set cho gán. Một phương thức như Add() là hành động. new tạo đối tượng trong RAM, không tự INSERT vào MySQL.')
h('1.3. Đọc ký hiệu trước khi đọc nghiệp vụ')
for a,b in [('public / private / protected','Phạm vi truy cập: từ ngoài lớp / trong lớp / trong lớp và lớp con.'),('readonly','Trường chỉ được gán khi khai báo hoặc trong constructor; không làm toàn bộ đối tượng bất biến.'),('string? / null / ""','Cho phép null / chưa có giá trị / có chuỗi nhưng độ dài bằng 0.'),('?. / ?? / !','Truy cập khi khác null / giá trị thay thế nếu null / phủ định bool; riêng null! là bỏ cảnh báo nullable.'),('=> / n => n.MaNV','Cách viết thân ngắn; trong lambda, với mỗi n lấy MaNV. Phải đọc theo ngữ cảnh.'),('|| / && / == / =','HOẶC / VÀ / so sánh bằng / gán giá trị.'),('var / new() / nameof','Suy luận kiểu tại compile-time / tạo đối tượng theo kiểu đã biết / lấy tên thành viên thành chuỗi.'),('partial / virtual / override','Chia một lớp qua nhiều file / cho phép ghi đè / thực hiện ghi đè.'),('try / catch / finally / throw','Thử thực hiện / bắt lỗi / phần chạy khi rời try-catch / phát sinh ngoại lệ.'),('using Entity; / using var db','Import namespace / tự dispose đối tượng khi ra khỏi phạm vi.')]:
    p(f'<b>{html.escape(a)}:</b> {html.escape(b)}')
h('1.4. Ba vị trí dữ liệu phải phân biệt')
code('TextBox trên Form → DTO/Entity/List trong RAM → bảng trong MySQL')
p('Đọc txtMaNV.Text là đọc giao diện. Đọc employee.HoTen là đọc đối tượng RAM. db.NhanViens.Any(...) là truy vấn EF. DataSource gắn dữ liệu đã có cho bảng, không tự lưu. Add/Remove đánh dấu thay đổi; SaveChanges thực hiện ghi. ToList trên truy vấn EF thực thi đọc; ToList trên List không tạo SQL.')

chapter('02. Cây thư mục và bản đồ chức năng')
code('QuanLyNhanVien.sln\n|-- GUI/\n|   |-- GUI.csproj\n|   |-- Program.cs\n|   |-- MainForm.cs\n|   |-- MainForm.Designer.cs\n|   `-- App.config\n|-- Entity/\n|   |-- Entity.csproj\n|   `-- Models.cs\n|-- BLL/\n|   |-- BLL.csproj\n|   `-- NhanVienService.cs\n|-- DAL/\n|   |-- DAL.csproj\n|   |-- NhanVienContext.cs\n|   |-- NhanVienRepository.cs\n|   `-- Migrations/\n|       |-- ...InitialCreate.cs\n|       |-- ...InitialCreate.Designer.cs\n|       `-- NhanVienContextModelSnapshot.cs\n|-- Verification/ (Program.cs, Verification.csproj)\n|-- GUI.Verification/ (Program.cs, GUI.Verification.csproj)\n|-- scripts/ (Start-Database.ps1, Stop-Database.ps1)\n|-- .config/dotnet-tools.json\n|-- .local-mysql/ (du lieu runtime, neu da khoi tao)\n|-- dist/ (ban chay da publish)\n|-- output/pdf/ (tai lieu on tap nay)\n|-- ChayUngDung.cmd / ChayUngDung.ps1\n|-- Directory.Build.props / global.json / .gitignore\n`-- README.md / database.sql')
for a,b in [('GUI','Nhận/hiển thị. Program.cs là điểm bắt đầu. MainForm.cs xử lý sự kiện và có cả SearchForm. Designer.cs tạo điều khiển và bố cục. App.config chứa kết nối; khi build được sao chép ra cạnh ứng dụng.'),('Entity','Models.cs chứa PhongBan, NhanVien, NhanVienInput, NhanVienRow, INhanVienRepository. Entity là dữ liệu lưu; DTO là dữ liệu trao đổi; interface là hợp đồng.'),('BLL','NhanVienService.cs kiểm tra nghiệp vụ, chuẩn hóa, kiểm tra mã trùng, điều phối repository. BusinessException cũng nằm trong file này.'),('DAL','Context cấu hình EF; Repository đọc/ghi bằng EF. Migrations chứa các bước thay đổi schema, metadata của migration và snapshot mô hình mới nhất.'),('Các file .csproj','Cấu hình project: framework, package và ProjectReference. GUI tham chiếu BLL/Entity; BLL tham chiếu DAL/Entity; DAL tham chiếu Entity. using namespace không đồng nghĩa thêm ProjectReference.'),('Verification và GUI.Verification','Chương trình kiểm tra. Nhóm đầu kiểm tra BLL/schema và tùy chọn MySQL thật; nhóm GUI dùng repository trong RAM để kiểm tra Form, nút, Enter/Esc và xác nhận.'),('scripts và launcher','Start-Database khởi động instance MySQL riêng cổng 3307; Stop-Database dừng đúng instance đó. CMD gọi PS1, PS1 khởi động database rồi mở exe. Không phải migration.'),('bin, obj, dist, .local-mysql','.NET sinh bin/obj khi build; dist là bản publish; .local-mysql/data là dữ liệu MySQL riêng. Không sửa bin/obj như mã nguồn và không xóa thư mục dữ liệu nếu muốn giữ dữ liệu.'),('Các file ở gốc','Directory.Build.props chia sẻ cấu hình .NET/nullable. global.json chọn SDK. dotnet-tools.json khóa phiên bản công cụ EF. database.sql là script xuất từ migration. README hướng dẫn chạy. .gitignore bỏ qua file sinh ra khỏi Git.')]: p(f'<b>{a}:</b> {b}')
h('Thao tác trong Visual Studio')
p('Mở solution, chọn GUI làm Startup Project. Trong Solution Explorer, mở rộng MainForm.cs để tìm Designer nếu bị lồng. Ctrl+G đến số dòng; F12 đi tới định nghĩa; Go To Implementation tìm lớp thực hiện interface. F9 đặt breakpoint; F10 chạy qua; F11 đi vào; Watch xem biến; Call Stack xem đường gọi.')

chapter('03. Câu 1a - Thiết kế đủ giao diện')
source('GUI/MainForm.Designer.cs',21,73)
steps('InitializeComponent() tạo các đối tượng giao diện. components quản lý tài nguyên; SuspendLayout tạm hoãn bố trí, cuối hàm ResumeLayout tiếp tục. Không phải khóa database.', 'Text của Form là tiêu đề cửa sổ; title.Text là nhãn lớn trong Form. CenterScreen đặt vị trí ban đầu giữa màn hình; ClientSize là vùng nội dung; MinimumSize giới hạn thu nhỏ.', 'DPI là mật độ hiển thị; AutoScaleMode.Dpi co giãn theo DPI. TableLayoutPanel chia hàng/cột. Dock.Fill chiếm vùng bố trí; Padding là đệm trong, Margin là khoảng ngoài.', 'GroupBox info gom thông tin. Các cột 130/125 là vùng nhãn; phần trăm chia vùng nhập. AddField tạo Label ở cột chỉ định và control ở cột kế tiếp.', 'ComboBox.DropDownList chỉ cho chọn mục có sẵn. TextBox.MaxLength hỗ trợ giới hạn ký tự tại GUI, không thay thế BLL. Name là định danh; Text là nội dung; PlaceholderText chỉ gợi ý.', 'Radio Nam/Nữ nằm cùng panel nên loại trừ nhau. Checked là trạng thái. DateTimePicker giữ DateTime, CustomFormat chỉ quyết định hiển thị dd/MM/yyyy. Không lưu ngày thành chuỗi chỉ vì hiển thị như vậy.')
source('GUI/MainForm.Designer.cs',75,134)
steps('MakeButton(text, icon, tab) tạo sáu nút cùng kiểu. tab còn được dùng chọn tên Moi/Them/... trong mảng; chỉ số bắt đầu từ 0. foreach đưa nút vào panel, chưa gán xử lý Click.', 'AutoGenerateColumns=false để tạo đúng 7 cột. ReadOnly=true không cho sửa trực tiếp; AllowUserToAddRows/DeleteRows=false không thao tác trực tiếp trên bảng; MultiSelect=false và FullRowSelect hỗ trợ chọn một nhân viên.', 'Column(property, header, weight, min, format) gắn DataPropertyName với thuộc tính DTO, HeaderText với chữ hiển thị. GioiTinhText là Nam/Nữ tính từ bool. TenPB là tên từ bảng liên quan.', 'FillWeight là tỷ trọng chia chiều rộng khi Fill, MinimumWidth là mức tối thiểu. WrapMode cho địa chỉ xuống dòng; định dạng số/ngày không thay đổi giá trị lưu. Dispose giải phóng tài nguyên, không xóa bản ghi.')
oral('Em thiết kế trong MainForm.Designer.cs; đủ ô nhập, sáu nút và bảy cột. Các lệnh tạo control và cột chỉ thao tác RAM/giao diện, chưa truy vấn MySQL.')

chapter('04. Câu 1b - Tab, Enter, Esc và sự kiện')
source('GUI/Program.cs')
p('Main là điểm bắt đầu. STAThread phục vụ mô hình thread phù hợp cho WinForms/COM. Culture vi-VN đặt quy ước số/ngày; UICulture liên quan tài nguyên ngôn ngữ, không tự dịch mọi chữ. ApplicationConfiguration.Initialize cấu hình WinForms; Application.Run tạo vòng lặp nhận Click, phím và đóng cửa sổ.')
source('GUI/MainForm.cs',9,33)
steps('readonly service là đối tượng BLL mà Form cần. selectedId giữ mã đang sửa; binding báo đang tự cập nhật giao diện; ready báo đã khởi tạo dữ liệu thành công.', 'Constructor không tham số gọi constructor có service. this.service=service lưu tham chiếu. Constructor injection cho phép test truyền service dùng repository giả. InitializeComponent phải chạy trước khi truy cập các nút.', 'AcceptButton gắn nút Thêm làm nút mặc định Enter, khi điều khiển đang focus không xử lý riêng phím. CancelButton gắn Esc với nút Thoát. Nút bị vô hiệu hóa không thực hiện thao tác bình thường.', 'Load += đăng ký sự kiện; BeginInvoke xếp công việc lên UI thread sau đó, không chuyển truy vấn sang background. FormClosing += đăng ký xác nhận. SelectionChanged += đăng ký điền dòng.', 'Các lambda (_, _) bỏ qua sender và đối số sự kiện. Thêm gọi SaveEmployee(false); Sửa gọi true; Thoát gọi Close. NewEmployee trong constructor tạo trạng thái ban đầu trước khi dữ liệu được nạp.')
p('TabIndex nằm trong Designer, được xét trong từng container: nhóm thông tin trước, nhóm chức năng sau. Trong nhóm thông tin: phòng ban → mã → họ tên → giới tính → ngày → địa chỉ → lương. Thứ tự Tab khác focus ban đầu: đề yêu cầu focus mã nên gọi Focus riêng.')
oral('Enter đi cùng nút Thêm, qua SaveEmployee rồi BLL.Validate nên không bỏ kiểm tra. Esc đi cùng Thoát và FormClosing nên vẫn hỏi xác nhận. Tab chỉ chuyển focus, không truy vấn database.')

chapter('05. Câu 1c - Mới, Load và chọn dòng')
source('GUI/MainForm.cs',method='private void NewEmployee()')
steps('binding=true chặn xử lý chọn dòng phát sinh khi reset. selectedId=null bỏ danh tính của dòng đang sửa. Clear chỉ xóa TextBox, không DELETE database.', 'ReadOnly=false cho nhập mã mới. SelectedIndex=-1 bỏ chọn phòng ban. Nam và 01/01/2000 là giá trị mặc định vì RadioButton/DateTimePicker không được reset giống TextBox.', 'ClearSelection bỏ vùng chọn; CurrentCell=null bỏ ô hiện tại. Hai trạng thái khác nhau nên dùng cả hai. Danh sách trên bảng không bị xóa.', 'Thêm.Enabled=ready: khi load thành công thì bật; khi kết nối lỗi thì tắt để không cho lưu trên trạng thái chưa sẵn sàng. Sửa/Xóa luôn tắt ở trạng thái Mới.', 'binding=false kết thúc reset; Focus và ActiveControl đưa bàn phím vào mã. Hàm này không truy vấn MySQL; nút Mới không tự nạp lại danh sách.')
source('GUI/MainForm.cs',method='private void SelectEmployee(')
steps('Điều kiện đầu dùng OR để bỏ qua nếu đang binding, chưa chọn dòng hoặc đối tượng không phải NhanVienRow. Pattern matching tạo biến employee khi đúng kiểu.', 'SelectedRows[0].DataBoundItem là đối tượng dữ liệu đã nằm trong RAM. selectedId giữ khóa gốc, Text gán lên các ô. ReadOnly=true khóa mã nhưng vẫn cho đọc/chọn chữ.', 'Checked và !Checked hiển thị đúng Nam/Nữ. DateTimePicker.Value nhận DateTime; ToString với vi-VN hiển thị lương nhất quán, không thay đổi tiền trong database.', 'FirstOrDefault tìm PhongBan theo MaPB trong Items đã nạp. Cast chuyển cách nhìn các mục sang PhongBan. Đây là LINQ trong RAM, không SELECT.', 'Cuối hàm tắt Thêm, bật Sửa/Xóa. Không dùng CurrentRow để đoán lựa chọn khi sự kiện có thể xảy ra trước khi ô hiện tại đồng bộ.')
oral('Mới reset control và lựa chọn; chọn dòng thì dùng DataBoundItem đã có để điền, khóa mã và đổi nút. Cả hai không tự đọc lại MySQL.')

chapter('06. Câu 2a - Entity và quan hệ một-nhiều')
source('Entity/Models.cs')
steps('Hai using đầu import các attribute DataAnnotations và Schema. namespace tổ chức tên; Table chỉ tên bảng; class là mô tả entity, chưa có bản ghi mới chỉ vì khai báo class.', 'PhongBan.MaPB là PK string tối đa 10; TenPB bắt buộc tối đa 100. PK xác định duy nhất. Required cấu hình tính bắt buộc, không thay thế việc chặn chuỗi trắng tại BLL.', 'NhanVien.MaNV là PK tối đa 20; HoTen bắt buộc tối đa 100; GioiTinh bool theo quy ước true=Nam; NgaySinh DateTime; DiaChi string? tối đa 200, có thể null.', 'Luong decimal dùng cho tiền; decimal(18,2) có tối đa 16 chữ số nguyên và 2 thập phân. 8500000m là literal decimal. Dấu chấm phân nhóm khi hiển thị không được lưu như một phần chuỗi tiền.', 'MaPB của nhân viên là FK bắt buộc. ForeignKey(nameof(MaPB)) gắn navigation PhongBan với FK. Một phòng ban có thể có 0..n nhân viên; một nhân viên phải thuộc một phòng ban tồn tại.', 'ICollection phía phòng ban và PhongBan phía nhân viên là navigation hai chiều. new List khởi tạo collection rỗng không có nghĩa đã tải nhân viên. virtual không tự bật lazy loading. null! chỉ bỏ cảnh báo compile-time, không tạo phòng ban hay ngăn NullReferenceException.', 'NhanVienInput là record DTO nhập: Luong còn là string để BLL kiểm tra chuỗi sai. NhanVienRow là DTO hiển thị: có TenPB và GioiTinhText tính bằng toán tử điều kiện. Các DTO không tự thành bảng trong mô hình này.', 'INhanVienRepository là hợp đồng phương thức. Runtime dùng repository EF, test có thể dùng repository RAM. Chữ I là quy ước. Khai báo interface không thực thi truy vấn.')
code('PhongBan.MaPB (PK) <--- NhanVien.MaPB (FK)\nKT                       NV001 / KT\nKTH                      NV003 / KTH\n                         NV005 / KTH')
note('Data Annotations cấu hình mô hình/schema; EF Core không tự kiểm tra toàn bộ đầu vào như bộ validate Form. Các quy tắc không trắng, lương dương, ngày hợp lệ vẫn nằm trong BLL. Required/NOT NULL khác với cấm chuỗi rỗng.')

chapter('07. Câu 2b - Context, kết nối, Code First')
source('DAL/NhanVienContext.cs')
steps('DbContext không phải server và không phải file dữ liệu. Nó là đối tượng làm việc với EF; DbSet là nguồn truy vấn/thao tác entity, không phải List đã tải hết.', 'OnConfiguring cấu hình context. Path.Combine(AppContext.BaseDirectory,"App.config") tìm file cạnh chương trình; ConfigurationManager mở file đó; ConnectionStrings["NhanVienDb"] lấy mục theo tên. ?. cho phép mục vắng; IsNullOrWhiteSpace chặn cấu hình thiếu.', 'UseMySql chọn provider. MySqlServerVersion cho provider biết tính năng SQL mục tiêu, không cài hoặc chứng minh server đang chạy đúng phiên bản đó. Tạo Context không đồng nghĩa đã SELECT danh sách.', 'OnModelCreating khai báo 4 phòng ban và 5 nhân viên bằng HasData. Các PK ổn định để migration quản lý dữ liệu mẫu. FK phải trỏ tới phòng ban đã seed.', 'Factory triển khai IDesignTimeDbContextFactory để dotnet ef tạo Context khi thiết kế. Không phải factory được Form gọi để đọc dữ liệu runtime.')
source('GUI/App.config')
p('Server là địa chỉ, Port là cổng, Database là tên database, User ID/Password là xác thực. CharSet là bộ ký tự kết nối. Connection Timeout giới hạn chờ kết nối, không phải thời gian mọi truy vấn. GUI/App.config là nguồn; bản dist đọc dist/App.config. Sửa nguồn cần build/publish để bản chạy nhận thay đổi.')
h('Tạo migration khác áp dụng migration')
code('dotnet tool restore\n# Vi du tao migration lan dau cho du an moi:\ndotnet ef migrations add InitialCreate --project DAL --startup-project DAL\n# Ap dung cac migration con thieu:\ndotnet ef database update --project DAL --startup-project DAL')
p('Bài đã có InitialCreate: không chạy tạo lại tên đó. Khi đổi mô hình, đặt tên migration mới phù hợp. Code First: mô hình C# → migration → schema database. Database First bắt đầu bằng database có sẵn rồi sinh model, không phải cách bài đang dùng.')
p('Migrations/...InitialCreate.cs chứa Up tạo bảng/PK/FK/index và InsertData; Down hoàn tác, có thể xóa bảng. Designer.cs chứa metadata mô hình của migration; Snapshot để so sánh mô hình khi tạo migration tiếp. __EFMigrationsHistory ghi các migration đã áp dụng, không phải bảng nhân viên.')
p('DAL.Initialize gọi Database.Migrate: có thể tạo database/schema và seed ở lần đầu, những lần sau chỉ áp dụng migration thiếu. Không tự tạo migration từ thay đổi entity. HasData → InsertData trong migration → MySQL → SELECT lên Form. Xóa NV001 sau khi migration đã áp dụng không làm migration cũ tự chạy lại để chèn NV001.')
note('Migration hiện tại có Cascade từ PhongBan xuống NhanVien: xóa phòng ban có thể xóa nhân viên liên quan. Xóa một nhân viên không tự xóa phòng ban. Bài chưa có giao diện xóa phòng ban.')

chapter('08. Câu 3 - Ba tầng và xử lý lỗi')
source('BLL/NhanVienService.cs',1,41)
steps('BusinessException kế thừa Exception để mang lỗi nghiệp vụ; constructor với inner lưu nguyên nhân kỹ thuật. using DAL/EF/MySql cho phép sử dụng kiểu; bắt ngoại lệ kỹ thuật ở BLL không có nghĩa BLL đang tự SELECT.', 'Trường repository có kiểu interface. Constructor mặc định tạo NhanVienRepository; constructor nhận interface cho test thay implementation. readonly khóa việc gán lại tham chiếu sau khởi tạo.', 'Execute&lt;T&gt; là hàm tổng quát nhận Func&lt;T&gt;: một công việc trả kết quả T. action() mới gọi công việc. Execute(Action) bọc công việc không kết quả để dùng chung xử lý lỗi.', 'catch BusinessException rồi throw; giữ lỗi nghiệp vụ. catch có when lọc MySQL 1062 là trùng khóa; ở ngữ cảnh thêm nhân viên chuyển thành mã trùng. Các catch khác chuyển lỗi cập nhật, kết nối hoặc trạng thái thành thông báo.', 'Các phương thức GetDepartments/GetEmployees chỉ điều phối xuống repository. keyword?.Trim chuẩn hóa từ khóa khi không null. Execute không tự làm mọi truy vấn thành transaction hay async.')
code('GUI.SaveEmployee → BLL.Add → BLL.Validate\n                  → DAL.DepartmentExists → MySQL\n                  → DAL.EmployeeExists   → MySQL\n                  → DAL.Add/SaveChanges  → MySQL\nNgoai le neu co: MySQL → DAL → BLL → GUI.ShowError')
p('GUI không tạo Context hay gọi DbSet/SaveChanges. DAL không dùng TextBox/MessageBox và không tham chiếu GUI. Entity dùng trao đổi giữa tầng. DAL.csproj tham chiếu Entity, BLL.csproj tham chiếu DAL/Entity, GUI.csproj tham chiếu BLL/Entity. Chia thư mục chưa đủ, trách nhiệm thực tế phải đúng.')
oral('Em dùng Form để nhận/hiển thị, service để kiểm tra nghiệp vụ, repository để EF đọc/ghi. Khi lưu lỗi, ngoại lệ đi lên GUI và return, nên không báo thành công. Các tầng không tự mở hộp thoại thay GUI.')

chapter('09. Câu 4a - Nạp dữ liệu và binding')
source('GUI/MainForm.cs',method='private void FormLoaded(')
steps('service.Initialize đi BLL → DAL → Migrate. DisplayMember đặt tên thuộc tính hiển thị TenPB; ValueMember được khai báo MaPB, nhưng code hiện dùng Items/SelectedItem chứ không lấy SelectedValue.', 'Items.Clear xóa các mục giao diện cũ. GetDepartments mới là lời gọi xuống database; Cast&lt;object&gt;().ToArray chuẩn bị mảng cho AddRange. Cùng một dòng vừa có lấy dữ liệu vừa có cập nhật control.', 'LoadEmployees lấy danh sách. ready=true chỉ được gán khi các bước trước thành công. catch hiển thị lỗi, cuối cùng NewEmployee reset. Nếu khởi tạo thất bại thì không tuyên bố đã nạp đủ dữ liệu.')
source('GUI/MainForm.cs',method='private void LoadEmployees(')
steps('service.GetEmployees(keyword) đi BLL/DAL và trả List. binding=true trước gán DataSource để bỏ qua sự kiện chọn dòng phát sinh.', 'DataSource=employees chỉ hiển thị danh sách RAM đã đọc. ClearSelection/CurrentCell bỏ chọn mặc định. finally đảm bảo binding được trả false khi thoát khối try.', 'lblStatus.Text dùng số phần tử và từ khóa để báo kết quả, không phải SELECT COUNT riêng. Câu 1 yêu cầu trạng thái, Câu 4a yêu cầu nạp và hiển thị; cùng hàm có thể đáp ứng nhiều ý.')

chapter('10. Câu 4c - Validate từng điều kiện')
source('BLL/NhanVienService.cs',method='private NhanVien Validate(')
steps('Trim bỏ khoảng trắng đầu/cuối mã, tên, địa chỉ; không tự gộp khoảng trắng ở giữa. Length==0 sau Trim chặn cả chuỗi toàn khoảng trắng. Kiểm tra độ dài trước khi gửi provider.', 'MaPB phải được chọn. DepartmentExists xuống DAL kiểm tra tồn tại thật; ComboBox không thay thế kiểm tra nghiệp vụ. OR dùng short-circuit: mã quá dài thì không cần kiểm tra tồn tại.', 'NgaySinh.Date bỏ giờ, so sánh với DateTime.Today để chặn ngày tương lai. Địa chỉ có thể trống nhưng không quá 200 ký tự.', 'Lương trim rồi Regex kiểm tra hình dạng; TryParse vi-VN chuyển sang decimal qua out amount. Điều kiện OR chỉ cần một lỗi là từ chối. Lương phải dương và trong giới hạn decimal(18,2).', 'Regex: ^/$ giới hạn toàn chuỗi; \\d+ là số không phân nhóm; hoặc nhóm đầu 1..3 chữ số và các nhóm .xxx; phần ,xx tùy chọn tối đa 2 chữ số. 8.500.000 và 8500000,50 hợp lệ; 1.23.456 và 1,123 bị chặn.', 'Cuối hàm new NhanVien chứa dữ liệu đã chuẩn hóa; địa chỉ rỗng đổi null, ngày bỏ giờ, lương thành decimal. Tạo entity này chưa INSERT. Code giả định các chuỗi không nullable trong DTO được cung cấp đúng hợp đồng; nullable annotations không chặn mọi đầu vào null ở runtime.')
h('Kiểm tra mã trùng và giữ khóa chính')
source('BLL/NhanVienService.cs',65,84)
p('Add luôn Validate trước; mã entity đã Trim rồi mới EmployeeExists. Update so mã nhập đã Trim với originalId và từ chối đổi khóa; Validate lại toàn bộ dữ liệu; kiểm tra nhân viên còn tồn tại rồi cập nhật. Delete chặn mã trắng, Trim rồi gọi DAL. Nếu throw, bước phía sau không chạy.')
note('Kiểm tra mã trùng ở BLL giúp báo dễ hiểu nhưng có khoảng thời gian giữa SELECT và INSERT. Hai ứng dụng có thể cùng thấy chưa tồn tại; PK trong MySQL vẫn là bảo vệ cuối cùng và lỗi trùng khi lưu phải được xử lý.')

chapter('11. DAL - Giải phẫu mọi truy vấn đọc')
source('DAL/NhanVienRepository.cs',1,47)
steps('using var db tạo Context dùng trong phương thức, tự dispose khi ra khỏi phạm vi; không xóa dữ liệu đã lưu. Context không nên dùng chung tùy tiện giữa nhiều thread.', 'GetDepartments: PhongBans là nguồn EF; AsNoTracking không theo dõi entity đọc; OrderBy theo tên; ToList thực thi và materialize thành List RAM.', 'GetEmployees: query là truy vấn EF đang xây, chưa đọc toàn bộ bảng. Có từ khóa thì Where lọc mã HOẶC họ tên HOẶC tên phòng ban; Form Load không truyền keyword nên bỏ lọc.', 'OrderBy sắp mã; Select tạo projection NhanVienRow, lấy các trường và TenPB qua navigation. Provider dịch quan hệ thành JOIN phù hợp; không cần Include chỉ để lấy TenPB trong projection này.', 'ToList cuối mới thực thi truy vấn. DTO chỉ chứa trường cần hiển thị, không giữ entity để GUI sửa trực tiếp. Projection thuần DTO này vốn không trả entity cần tracking.', 'EmployeeExists và DepartmentExists dùng Any: truy vấn tồn tại, trả bool, không tải cả bảng. Đây là điểm truy vấn thực sự, không chỉ xây điều kiện.')
code('SELECT MaPB, TenPB FROM PhongBan ORDER BY TenPB;\n\nSELECT n.MaNV, n.HoTen, n.GioiTinh, n.NgaySinh,\n       n.DiaChi, n.Luong, n.MaPB, p.TenPB\nFROM NhanVien n JOIN PhongBan p ON n.MaPB = p.MaPB\nORDER BY n.MaNV;\n\nSELECT EXISTS(SELECT 1 FROM NhanVien WHERE MaNV = @id);')
p('Đây là SQL minh họa; keyword trong LINQ được provider xử lý theo cú pháp hỗ trợ và tham số hóa phù hợp. Không nên tự ghép chuỗi SQL từ ô nhập. Khác biệt quan trọng: db.NhanViens.Where(...).ToList lọc tại database; db.NhanViens.ToList().Where(...) lọc sau khi tải vào RAM.')

chapter('12. Câu 4b - Thêm, sửa, xóa bằng EF')
source('DAL/NhanVienRepository.cs',method='public void Add(')
p('Add đưa entity vào change tracker với trạng thái Added. SaveChanges tạo và thực thi INSERT. Không gọi SaveChanges thì thao tác thêm này chưa được lưu. Khi lưu xong, hủy Context không làm mất bản ghi.')
source('DAL/NhanVienRepository.cs',method='public void Update(')
steps('Find tìm theo PK; nếu Context đã theo dõi đối tượng đó có thể trả từ tracker, nếu không có thì đọc database. Ở đây Context vừa tạo nên thông thường phải truy vấn.', '?? throw xử lý khi không tìm thấy. current là entity được theo dõi. Các phép gán cập nhật RAM; không gán MaNV nên giữ PK.', 'SaveChanges phát hiện thay đổi và gửi UPDATE phù hợp. Không hiểu chú thích “đánh dấu thêm” sau SaveChanges trong bản nguồn là INSERT: chính trạng thái entity quyết định thêm/sửa/xóa.')
source('DAL/NhanVienRepository.cs',method='public void Delete(')
p('Find đọc entity cần xóa hoặc báo không còn tồn tại. Remove đánh dấu Deleted. SaveChanges gửi DELETE theo khóa. Nó không tự mở xác nhận; GUI đã hỏi người dùng trước khi gọi. Các điều kiện WHERE trong SQL bảo đảm thao tác nhắm đúng mã.')
code('INSERT INTO NhanVien (...) VALUES (...);\nUPDATE NhanVien SET HoTen=@HoTen, Luong=@Luong, ...\nWHERE MaNV=@MaNV;\nDELETE FROM NhanVien WHERE MaNV=@MaNV;')
p('Dữ liệu tồn tại khi đóng/mở vì MySQL lưu bền vững trong thư mục dữ liệu, không phụ thuộc vòng đời Form/List/Context. Một thao tác SaveChanges có thể gồm nhiều lệnh do provider thực hiện; đừng suy ra số SQL tuyệt đối chỉ từ số dòng C#.')

chapter('13. GUI - Đọc đầu vào, lưu và nạp lại')
source('GUI/MainForm.cs',method='private NhanVienInput ReadInput()') if False else None
# Expression-bodied ReadInput spans two lines; locate it without block extraction.
ls=(ROOT/'GUI/MainForm.cs').read_text(encoding='utf-8-sig').splitlines(); ri=next(i+1 for i,l in enumerate(ls) if 'private NhanVienInput ReadInput()' in l)
source('GUI/MainForm.cs',ri,ri+1)
p('Đọc Text/Checked/Value từ control vào DTO. SelectedItem as PhongBan trả null nếu không đúng kiểu; ?.MaPB trả null khi chưa chọn. Không SELECT, không parse lương tại đây. DTO đưa nguyên chuỗi cho BLL kiểm tra.')
source('GUI/MainForm.cs',method='private void SaveEmployee(')
steps('update=true là Sửa: cần selectedId gốc; false là Thêm. Cả hai đều ReadInput rồi gọi service, không trực tiếp Context.', 'catch báo lỗi và return ngay, giữ nội dung nhập để sửa, không xuống RefreshAfterSave. Nếu không lỗi mới nạp lại và báo kết quả.')
source('GUI/MainForm.cs',method='private void RefreshAfterSave(')
p('LoadEmployees SELECT lại để bảng phản ánh database, NewEmployee reset. Nếu lưu đã xong nhưng SELECT lại lỗi, thông báo nêu rõ đã lưu nhưng chưa nạp lại; không nên nói lưu thất bại hay thử thêm lại vô điều kiện. ShowMessage(message,false) chỉ ở đường hoàn tất bình thường.')
oral('Em chỉ báo thành công sau khi DAL lưu xong. Đầu vào sai/lưu lỗi thì GUI báo và return; lưu đúng thì đọc lại danh sách và reset. Nhấn Enter dùng cùng đường này.')

chapter('14. Câu 4d - Xóa và đóng Form an toàn')
source('GUI/MainForm.cs',method='private void DeleteEmployee()')
steps('selectedId null thì chưa có đối tượng cần xóa. Confirm trả false thì return trước khi gọi service.Delete. Dùng mã đang chọn và tên để người dùng nhận diện.', 'service.Delete đi BLL/DAL, không xóa trong GUI. Lỗi thì ShowError/return. Thành công mới RefreshAfterSave để bảng không còn dòng vừa xóa.')
ci=next(i+1 for i,l in enumerate(ls) if 'private void ShowError(' in l)
source('GUI/MainForm.cs',ci, next(i+1 for i,l in enumerate(ls) if 'internal sealed class SearchForm' in l)-3)
steps('ShowError lấy ex.Message rồi ShowMessage(error=true). ShowMessage chọn tiêu đề/biểu tượng theo bool. Confirm dùng YesNo, mặc định Button2 là No; chỉ Yes mới true.', 'GetSearchKeyword dùng modal ShowDialog. OK trả chuỗi (có thể rỗng); hủy trả null. using var giải phóng hộp thoại sau khi dùng.', 'ConfirmClose: Yes → Confirm true → e.Cancel false → cho đóng. No → false → e.Cancel true → hủy đóng. X/Esc/Thoát đều qua FormClosing; nút Thoát chỉ gọi Close nên không hỏi thêm lần hai.', 'protected virtual cho phép lớp test override thông báo/xác nhận. Không có SELECT/INSERT/DELETE trong các hộp thoại hay thao tác đóng Form.')

chapter('15. Tìm kiếm và phục hồi kết nối')
source('GUI/MainForm.cs',method='private void SearchEmployees()')
p('null nghĩa người dùng hủy, khác chuỗi rỗng là muốn hiện tất cả. Nếu ready=false, thử khởi tạo và nạp phòng ban lại. Sau đó LoadEmployees(keyword) truy vấn theo điều kiện, NewEmployee reset trạng thái. Catch báo lỗi. Việc tìm trong MySQL ở DAL khác FirstOrDefault trong Items của ComboBox.')
ss=next(i+1 for i,l in enumerate(ls) if 'internal sealed class SearchForm' in l)
source('GUI/MainForm.cs',ss,len(ls))
p('SearchForm là lớp trong cùng file, internal chỉ dùng trong assembly, sealed không cho kế thừa. Tạo ô keyword và hai nút. Keyword getter Trim nội dung. DialogResult.OK/Cancel xác định kết quả ShowDialog. CenterParent căn giữa theo Form cha; AcceptButton/CancelButton áp dụng cho hộp thoại này.')

chapter('16. Bản đồ luồng dữ liệu và thời điểm SQL')
for title,flow,explain in [
('Mở ứng dụng','Launcher → MySQL sẵn sàng → Program.Main → MainForm\n→ FormLoaded → BLL.Initialize → DAL.Migrate\n→ GetDepartments/ToList → ComboBox\n→ GetEmployees/ToList → DataSource → NewEmployee','Đọc danh sách chỉ sau khi server/kết nối/schema hợp lệ. Không khẳng định Migrate luôn tạo lại database.'),
('Thêm hợp lệ','Enter/Click → ReadInput → BLL.Validate\n→ DepartmentExists/Any → EmployeeExists/Any\n→ DAL.Add → SaveChanges/INSERT\n→ LoadEmployees/SELECT → NewEmployee → thông báo','Validate có thể chặn sớm trước các truy vấn tiếp theo. Không phải Enter lần nào cũng chạy đủ mọi bước.'),
('Sửa','Chọn dòng RAM → khóa mã → sửa ô nhập → SaveEmployee(true)\n→ BLL kiểm tra khóa gốc + Validate + tồn tại\n→ DAL.Find → gán current → SaveChanges/UPDATE → nạp lại','Khóa TextBox hỗ trợ UI; BLL mới bảo vệ nghiệp vụ khi bị gọi từ nơi khác.'),
('Xóa','Chọn dòng RAM → Confirm → nếu No: return\n→ nếu Yes: BLL.Delete → DAL.Find → Remove\n→ SaveChanges/DELETE → nạp lại','Từ chối xác nhận không được gọi xuống phương thức xóa.'),
('Tìm kiếm','Hộp thoại → từ khóa → BLL Trim → DAL.Where\n→ Select/ToList → danh sách kết quả → DataSource','Where xây biểu thức trên IQueryable, ToList thực thi. OR tìm mã/tên/phòng ban.'),
('Mới và chọn dòng','Mới → Clear/SelectedIndex/Enabled/Focus\nChọn dòng → DataBoundItem → gán Text/Checked/Value','Hai đường này không SELECT. Không xóa database khi Clear ô nhập.')]:
    h(title); code(flow); p(explain)
h('Bài tập lần theo một giá trị')
p('Nhập mã “ NV006 ” và lương “8.500.000”. Trước BLL là chuỗi còn khoảng trắng; sau Trim là NV006; sau TryParse lương là decimal 8500000. Entity được thêm vào Context; SaveChanges lưu; Context mới đọc vẫn thấy; DataSource mới hiển thị. Hãy đặt breakpoint tại từng mốc và tự chứng minh bằng Watch.')

chapter('17. Vấn đáp: câu trả lời ngắn nhưng chính xác')
qa=[('Dòng này truy vấn vào đâu?','Trước hết xác định đối tượng: control/List là RAM; DbSet là nguồn EF. Gọi service phải lần tới DAL. Nêu bảng, điều kiện, thời điểm thực thi và nơi trả kết quả.'),('Mã và tên phòng ban lấy từ đâu?','MaPB của nhân viên từ bảng NhanVien; TenPB từ PhongBan qua FK. Projection trả NhanVienRow cho GUI.'),('Vì sao Add chưa lưu?','Add đánh dấu Added trong Context; SaveChanges mới gửi INSERT. Danh sách Items.Add chỉ thêm giao diện.'),('AsNoTracking có cấm sửa database không?','Không. Nó chỉ không theo dõi kết quả truy vấn đó; không biến database thành read-only.'),('virtual có tự tải phòng ban không?','Không. Bài không bật lazy-loading proxies; projection navigation được dịch trong truy vấn.'),('Entity có tạo bảng ngay không?','Không. Entity cấu hình mô hình; migration mô tả thay đổi; áp dụng migration mới thay đổi schema.'),('Đóng Context mất dữ liệu không?','Không nếu SaveChanges đã thành công. Context là đối tượng RAM; MySQL lưu bền vững.'),('DataSource có tự đồng bộ liên tục không?','Không. Nó hiển thị dữ liệu đã đọc; bài gọi lại LoadEmployees sau khi lưu.'),('Required đã đủ chặn chuỗi trắng chưa?','Không nên dựa vào nó. BLL Trim và kiểm tra rỗng; NOT NULL khác chuỗi rỗng.'),('BLL kiểm tra trùng rồi cần PK làm gì?','Hai ứng dụng có thể cùng kiểm tra chưa tồn tại. PK bảo vệ khi INSERT; BLL giúp báo sớm và dễ hiểu.'),('Bắt concurrency exception đã chống ghi đè hết chưa?','Chưa. Bài chưa cấu hình concurrency token để phát hiện đầy đủ hai người sửa trên dữ liệu cũ.'),('BeginInvoke có chạy SQL nền không?','Không. Công việc được xếp về UI thread. Truy cập dữ liệu hiện tại đồng bộ nên có thể làm UI chờ khi database chậm.'),('Tại sao thêm trường Input/Row?','Input giữ dữ liệu thô cần validate; entity lưu nghiệp vụ; Row chứa thông tin đủ hiển thị như TenPB và GioiTinhText.'),('Lỗi access denied khác server chưa bật thế nào?','Access denied là server từ chối xác thực. Không có server/sai cổng là lỗi kết nối. Cần kiểm tra đúng nguyên nhân, không sửa UI để che lỗi.'),('Số lượng của đề ở đâu?','Mô hình nhân viên không có số lượng. Bản hiện tại xử lý lương decimal >0; nêu rõ sự lệch của đề và xác nhận yêu cầu với người chấm nếu cần.')]
for q,a in qa: h(q); p(a)

chapter('18. Thực hành, kiểm thử và cách chạy')
steps('Chạy ChayUngDung.cmd tại thư mục gốc. Launcher khởi động instance MySQL riêng cổng 3307 rồi mở dist/QuanLyNhanVien.exe. Dùng GUI/App.config nếu build từ source; dist/App.config nếu chạy bản publish.', 'Trong Visual Studio chọn GUI làm Startup Project. Khởi động database bằng scripts/Start-Database.ps1 trước F5. Sau khi sửa source, đóng bản chạy cũ rồi publish lại dist để tránh dùng exe cũ.', 'Không xóa .local-mysql/data nếu muốn giữ dữ liệu. Script Stop-Database dừng đúng instance riêng; đóng Form không dừng server. Launcher không reset mật khẩu dịch vụ MySQL hiện có.')
code('dotnet build QuanLyNhanVien.sln -c Release\ndotnet run --project Verification\ndotnet run --project Verification -- --database\ndotnet run --project GUI.Verification\ndotnet ef migrations has-pending-model-changes --project DAL --startup-project DAL\ndotnet publish GUI/GUI.csproj -c Release -o dist --self-contained false')
p('Verification mặc định dùng fake để kiểm tra nghiệp vụ và kiểm tra metadata. --database chạy CRUD thật với mã thử riêng và dọn chính bản ghi đó. GUI.Verification dùng TestForm override hộp thoại và MemoryRepository, kiểm tra trạng thái control; không chứng minh provider MySQL đúng. Vì vậy cần cả kiểm tra giả lập và tích hợp.')
h('Bảng ca thử để tự thực hành')
for x in ['Mở Form: thấy 5 nhân viên lúc dữ liệu mẫu còn nguyên, phòng ban chưa chọn, focus mã, nút đúng trạng thái.', 'Mới sau khi chọn NV002: mọi ô nhập trở về mặc định, không còn selectedId, danh sách không mất.', 'Nhập mã toàn khoảng trắng/họ tên trắng: báo và không lưu.', 'Mã có khoảng trắng đầu/cuối trùng NV001: sau Trim bị chặn.', 'Không chọn phòng ban, ngày tương lai, lương 0/âm/abc/1.23.456: báo lỗi và giữ dữ liệu nhập.', 'Thêm mã mới hợp lệ rồi mở lại: vẫn có bản ghi. Sửa họ tên/lương/phòng ban: khóa chính không đổi.', 'Xóa chọn No: dữ liệu không đổi; Yes: nạp lại không còn dòng đó.', 'Thoát/X/Esc chọn No: còn Form; Yes: đóng và chỉ hỏi một lần.', 'Tìm mã, tên, tên phòng ban; từ khóa rỗng hiện tất cả; hủy hộp thoại không thay đổi kết quả.', 'Thu nhỏ đến minimum và thay DPI: kiểm tra đủ cột/nhãn. Khi mất kết nối: không được báo lưu thành công.']: p('• '+x)
h('Những giới hạn nâng cao cần hiểu')
p('Bản hiện tại chưa phải hệ thống nhân sự sản xuất: chưa có phân quyền, phân trang dữ liệu lớn, logging đầy đủ, async database hay concurrency token. Lương dương được chặn ở BLL nhưng schema hiện chưa có CHECK tương ứng. Không tự thêm các chức năng này khi chỉ đang ôn tập; cần biết giới hạn để giải thích trung thực.')

chapter('19. Kịch bản trình bày Câu 1 đến Câu 4')
steps('<b>Câu 1:</b> mở Designer chỉ Text/CenterScreen, control, cột, TabIndex. Mở MainForm chỉ AcceptButton/CancelButton, NewEmployee và SelectEmployee. Demo Mới/chọn dòng/Enter/Esc; phân biệt UI với SQL.', '<b>Câu 2:</b> mở Models chỉ Key/Required/StringLength/decimal/FK/navigation. Mở Context, App.config, migration Up/Down và DAL.Migrate. Nói quy trình Code First và nguồn 5 nhân viên.', '<b>Câu 3:</b> lần SaveEmployee → BLL.Add/Validate → DAL.Add/SaveChanges. Chỉ catch-return ngăn báo thành công; chỉ ProjectReference chứng minh DAL không phụ thuộc GUI.', '<b>Câu 4:</b> chỉ FormLoaded/GetEmployees, chọn phòng ban theo FK, CRUD, Validate và kiểm tra trùng, giữ mã gốc, Confirm trước xóa và FormClosing trước đóng. Demo dữ liệu sai không lưu.')
h('Mẫu trả lời khi bị hỏi bất kỳ dòng nào')
p('“Dòng này nằm ở tầng ...; đối tượng trước dấu chấm là ...; dữ liệu lấy từ ...; hàm xử lý ...; gọi tiếp ...; truy vấn thực sự tại ...; kết quả trả về ...; nếu lỗi thì ...”. Nếu là Clear/Focus/Text/Items, nói rõ chỉ xử lý RAM/control thay vì đoán là truy vấn bảng.')
h('Tài liệu đối chiếu và bản chụp nguồn')
p('Nguồn chính: các file C# và cấu hình trong solution hiện tại. Các ví dụ SQL chỉ minh họa. Số dòng có thể đổi khi bạn thêm chú thích; khi đó tìm theo tên hàm thay vì học thuộc số dòng.')
for title,url in [('EF Core - thuộc tính entity','https://learn.microsoft.com/en-us/ef/core/modeling/entity-properties'),('EF Core - tracking','https://learn.microsoft.com/en-us/ef/core/querying/tracking'),('EF Core - lazy loading','https://learn.microsoft.com/en-us/ef/core/querying/related-data/lazy'),('EF Core - lưu dữ liệu','https://learn.microsoft.com/en-us/ef/core/saving/'),('EF Core - migrations','https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/')]:
    p(f'{title}: <link href="{url}" color="#126b78">{url}</link>')

class Doc(SimpleDocTemplate):
    def afterFlowable(self,f):
        if isinstance(f,Paragraph) and f.style.name=='H1VN':
            txt=f.getPlainText(); key='ch'+str(self.seq.nextf('chapter'))
            self.canv.bookmarkPage(key); self.canv.addOutlineEntry(txt,key,0,False)
            if txt!='Mục lục': self.notify('TOCEntry',(0,txt,self.page,key))
def footer(c,doc):
    c.saveState(); w,h=A4
    c.setStrokeColor(colors.HexColor('#c6d6df')); c.line(42,37,w-42,37)
    c.setFont('VN',8); c.setFillColor(colors.HexColor('#596a79'))
    c.drawString(42,25,'24110202 | Ôn tập C# - WinForms - EF Core | Câu 1-4')
    c.drawRightString(w-42,25,str(doc.page)); c.restoreState()
dest=OUT/'On_tap_Quan_ly_nhan_vien_Cau_1_den_4.pdf'
doc=Doc(str(dest),pagesize=A4,rightMargin=43,leftMargin=43,topMargin=43,bottomMargin=49,title='Ôn tập chuyên sâu quản lý nhân viên - Câu 1 đến 4',author='Tài liệu học tập cho Nguyễn Đức Anh')
doc.multiBuild(story,onFirstPage=footer,onLaterPages=footer)
print(dest)

