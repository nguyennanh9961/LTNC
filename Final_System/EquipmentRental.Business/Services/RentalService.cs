// [BUSINESS] [TRANSACTION] [ASYNC] [VALIDATION] [CN4] [CN5] Nghiệp vụ lõi: Lập phiếu thuê & Trả thiết bị (Transaction 4 bảng)
using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class RentalService( // Nhận 5 DAO + 1 UnitOfWork từ DI [DI]
    IRentalOrderDAO orderDao,
    IRentalOrderDetailDAO detailDao,
    IEquipmentDAO equipmentDao,
    ICustomerDAO customerDao,
    IPaymentDAO paymentDao,
    IUnitOfWork unitOfWork) : IRentalService
{
    private const decimal OverdueSurchargeRate = 0.50m; // Phụ phí quá hạn = 50% đơn giá thuê/ngày

    // --- Tự sinh mã phiếu duy nhất theo định dạng PT-yyyyMMdd-xxx ---
    public async Task<string> GenerateNextOrderCodeAsync()
    {
        string prefix = $"PT-{DateTime.Now:yyyyMMdd}-"; // Tiền tố theo ngày hiện tại
        int count = await orderDao.CountByDatePrefixAsync(prefix); // Đếm số phiếu đã lập trong ngày
        string code;
        do { code = $"{prefix}{++count:D3}"; } while (await orderDao.ExistsByOrderCodeAsync(code)); // Tăng dần đến khi không trùng
        return code;
    }

    // --- Lấy danh sách phiếu chưa trả (Đang thuê / Quá hạn) cho CN5 ---
    public async Task<List<RentalOrderSummaryDto>> GetActiveOrdersAsync(string? keyword = null, string? status = null)
    {
        DateTime today = DateTime.Today;
        return (await orderDao.GetActiveOrdersAsync(keyword, status)).Select(o => MapToSummaryDto(o, today)).ToList();
    }

    // --- Lấy chi tiết từng dòng thiết bị trong 1 phiếu thuê ---
    public async Task<List<RentalOrderDetailViewDto>> GetOrderDetailsAsync(int rentalOrderId) =>
        (await detailDao.GetByOrderIdAsync(rentalOrderId)).Select(d => new RentalOrderDetailViewDto
        {
            DetailId = d.DetailId,
            RentalOrderId = d.RentalOrderId,
            EquipmentId = d.EquipmentId,
            EquipmentCode = d.Equipment?.Code ?? "",
            EquipmentName = d.Equipment?.Name ?? "",
            Quantity = d.Quantity,
            UnitDailyRate = d.UnitDailyRate,
            UnitDeposit = d.UnitDeposit,
            DamageFee = d.DamageFee,
            Note = d.Note
        }).ToList();

    // --- [CN5] Tính nháp tiền thuê, phụ phí trễ, phí hư hỏng và đối trừ cọc (không ghi DB) ---
    public async Task<ServiceResult<ReturnCalculationDto>> CalculateReturnPreviewAsync(
        int rentalOrderId, DateTime actualReturnDate, IEnumerable<ReturnDetailDamageDto> detailDamages)
    {
        RentalOrder? order = await orderDao.GetByIdWithDetailsAsync(rentalOrderId);
        if (order == null) return ServiceResult<ReturnCalculationDto>.Fail("Không tìm thấy phiếu thuê.");
        if (actualReturnDate.Date < order.RentDate.Date) // Ngày trả không thể trước ngày thuê
            return ServiceResult<ReturnCalculationDto>.FailField("ActualReturnDate", "Ngày trả thực tế không được nhỏ hơn ngày thuê.");

        var damageMap = detailDamages.ToDictionary(x => x.DetailId, x => Math.Max(0m, x.DamageFee)); // Chặn phí âm
        return ServiceResult<ReturnCalculationDto>.Ok(ComputeReturn(order, actualReturnDate, damageMap)); // Gọi công thức tính chung
    }

    // --- [CN4] [TRANSACTION] Lập phiếu thuê + trừ tồn kho + lưu chi tiết + ghi tiền cọc (4 bảng cùng lúc) ---
    public async Task<ServiceResult<RentalOrderSummaryDto>> CreateRentalAsync(RentalRequestDto req)
    {
        // 1. Validate dữ liệu đầu vào trước khi mở Transaction
        if (req.CustomerId <= 0 || await customerDao.GetByIdAsync(req.CustomerId) == null)
            return ServiceResult<RentalOrderSummaryDto>.FailField("CustomerId", "Vui lòng chọn khách hàng hợp lệ.");
        if (req.ExpectedReturnDate.Date < req.RentDate.Date)
            return ServiceResult<RentalOrderSummaryDto>.FailField("ExpectedReturnDate", "Ngày hẹn trả phải lớn hơn hoặc bằng ngày thuê.");
        if (req.Items is not { Count: > 0 })
            return ServiceResult<RentalOrderSummaryDto>.Fail("Phiếu thuê phải có ít nhất 1 thiết bị.");

        // Gộp các dòng trùng EquipmentId (cộng dồn số lượng, nối ghi chú)
        var merged = req.Items.GroupBy(i => i.EquipmentId).Select(g => new RentalRequestItemDto
        {
            EquipmentId = g.Key,
            Quantity = g.Sum(x => x.Quantity),
            Note = string.Join("; ", g.Select(x => x.Note).Where(n => !string.IsNullOrWhiteSpace(n)))
        }).ToList();

        if (merged.Any(i => i.Quantity <= 0))
            return ServiceResult<RentalOrderSummaryDto>.Fail("Số lượng thuê của mỗi thiết bị phải lớn hơn 0.");

        string orderCode = string.IsNullOrWhiteSpace(req.OrderCode) ? await GenerateNextOrderCodeAsync() : req.OrderCode.Trim().ToUpperInvariant();
        if (await orderDao.ExistsByOrderCodeAsync(orderCode)) // Chặn trùng mã phiếu
            return ServiceResult<RentalOrderSummaryDto>.FailField("OrderCode", "Mã phiếu thuê đã tồn tại.");

        // 2. Kiểm tra lại trạng thái & tồn kho thực tế trong DB (tránh bán âm khi dữ liệu đổi)
        var eqMap = (await equipmentDao.GetByIdsAsync(merged.Select(i => i.EquipmentId))).ToDictionary(e => e.EquipmentId);
        foreach (var item in merged)
        {
            if (!eqMap.TryGetValue(item.EquipmentId, out var eq))
                return ServiceResult<RentalOrderSummaryDto>.Fail($"Thiết bị ID={item.EquipmentId} không tồn tại.");
            if (eq.Status != "Sẵn sàng")
                return ServiceResult<RentalOrderSummaryDto>.Fail($"Thiết bị '{eq.Name}' hiện đang ở trạng thái '{eq.Status}', không thể cho thuê.");
            if (item.Quantity > eq.AvailableQty)
                return ServiceResult<RentalOrderSummaryDto>.Fail($"Thiết bị '{eq.Name}' chỉ còn {eq.AvailableQty} khả dụng (yêu cầu {item.Quantity}).");
        }

        string method = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "Tiền mặt" : req.PaymentMethod.Trim();

        // 3. Mở Transaction đảm bảo 4 bảng thành công cùng nhau hoặc hoàn tác sạch
        await unitOfWork.BeginTransactionAsync(); // [TRANSACTION] Bắt đầu giao dịch
        try
        {
            decimal totalDeposit = 0m;
            var details = new List<RentalOrderDetail>();
            foreach (var item in merged)
            {
                Equipment eq = eqMap[item.EquipmentId];
                eq.AvailableQty -= item.Quantity; // Bảng 1: Trừ tồn kho Equipments
                equipmentDao.Update(eq);
                totalDeposit += eq.DepositAmount * item.Quantity; // Cộng dồn tổng cọc
                details.Add(new RentalOrderDetail // Bảng 2: Chuẩn bị chi tiết RentalOrderDetails (chốt đơn giá hiện tại)
                {
                    EquipmentId = eq.EquipmentId,
                    Quantity = item.Quantity,
                    UnitDailyRate = eq.DailyRate,
                    UnitDeposit = eq.DepositAmount,
                    Note = string.IsNullOrWhiteSpace(item.Note) ? null : item.Note.Trim()
                });
            }

            var order = new RentalOrder // Bảng 3: Tạo RentalOrders (EF tự cascade insert Details & Payments)
            {
                CustomerId = req.CustomerId,
                OrderCode = orderCode,
                RentDate = req.RentDate,
                ExpectedReturnDate = req.ExpectedReturnDate,
                TotalDeposit = totalDeposit,
                Status = "Đang thuê",
                RentalOrderDetails = details,
                Payments = [new Payment // Bảng 4: Ghi bản ghi Payment "Đặt cọc"
                {
                    PaymentDate = DateTime.Now,
                    Amount = totalDeposit,
                    PaymentType = "Đặt cọc",
                    PaymentMethod = method,
                    Note = string.IsNullOrWhiteSpace(req.PaymentNote) ? $"Thu cọc lập phiếu {orderCode}" : req.PaymentNote.Trim()
                }]
            };

            await orderDao.AddAsync(order); // Thêm đồ thị object vào DbContext
            await unitOfWork.CommitAsync(); // [TRANSACTION] SaveChanges + Commit 4 bảng

            var summary = new RentalOrderSummaryDto { RentalOrderId = order.RentalOrderId, OrderCode = orderCode, TotalDeposit = totalDeposit, Status = "Đang thuê" };
            return ServiceResult<RentalOrderSummaryDto>.Ok(summary, $"Lập phiếu thuê {orderCode} thành công! Đã ghi nhận tiền cọc {totalDeposit:N0} đ.");
        }
        catch (Exception ex)
        {
            await unitOfWork.RollbackAsync(); // [TRANSACTION] Lỗi -> Rollback & Clear ChangeTracker
            return ServiceResult<RentalOrderSummaryDto>.Fail($"Lỗi Transaction khi lập phiếu thuê (đã Rollback): {ex.Message}");
        }
    }

    // --- [CN5] [TRANSACTION] Trả thiết bị + cập nhật hư hỏng + hoàn tồn kho + ghi thanh toán/hoàn cọc (4 bảng) ---
    public async Task<ServiceResult<RentalOrderSummaryDto>> ProcessReturnAsync(ReturnRequestDto req)
    {
        // 1. Validate trạng thái phiếu & dữ liệu đầu vào
        RentalOrder? order = await orderDao.GetByIdWithDetailsAsync(req.RentalOrderId); // Có tracking để Update
        if (order == null) return ServiceResult<RentalOrderSummaryDto>.Fail("Không tìm thấy phiếu thuê.");
        if (order.Status == "Đã trả") return ServiceResult<RentalOrderSummaryDto>.Fail("Phiếu thuê này đã được hoàn tất trả trước đó."); // Chặn trả trùng
        if (req.ActualReturnDate.Date < order.RentDate.Date)
            return ServiceResult<RentalOrderSummaryDto>.FailField("ActualReturnDate", "Ngày trả thực tế phải lớn hơn hoặc bằng ngày thuê.");
        if (req.DetailDamages.Any(d => d.DamageFee < 0))
            return ServiceResult<RentalOrderSummaryDto>.Fail("Phí hư hỏng không được nhỏ hơn 0.");

        var damageMap = req.DetailDamages.GroupBy(d => d.DetailId).ToDictionary(g => g.Key, g => g.Last()); // Map phí hư hỏng theo DetailId
        var calc = ComputeReturn(order, req.ActualReturnDate, damageMap.ToDictionary(kv => kv.Key, kv => kv.Value.DamageFee)); // Tính tổng tiền & đối trừ cọc
        string method = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "Tiền mặt" : req.PaymentMethod.Trim();

        // 2. Mở Transaction cập nhật 4 bảng đồng bộ
        await unitOfWork.BeginTransactionAsync(); // [TRANSACTION] Bắt đầu giao dịch
        try
        {
            order.ActualReturnDate = req.ActualReturnDate; // Bảng 1: Đóng phiếu RentalOrders
            order.TotalAmount = calc.GrandTotal; // Chốt tổng doanh thu đơn
            order.Status = "Đã trả";
            orderDao.Update(order);

            var eqMap = (await equipmentDao.GetByIdsAsync(order.RentalOrderDetails.Select(d => d.EquipmentId))).ToDictionary(e => e.EquipmentId);
            foreach (var d in order.RentalOrderDetails)
            {
                if (damageMap.TryGetValue(d.DetailId, out var input)) // Bảng 2: Lưu DamageFee/Note trên RentalOrderDetails
                {
                    d.DamageFee = input.DamageFee;
                    if (!string.IsNullOrWhiteSpace(input.Note)) d.Note = input.Note.Trim();
                    detailDao.Update(d);
                }
                if (eqMap.TryGetValue(d.EquipmentId, out var eq)) // Bảng 3: Cộng hoàn tồn kho Equipments (chặn vượt TotalQty)
                {
                    eq.AvailableQty = Math.Min(eq.TotalQty, eq.AvailableQty + d.Quantity);
                    equipmentDao.Update(eq);
                }
            }

            await paymentDao.AddAsync(new Payment // Bảng 4: Ghi giao dịch "Thanh toán" hoặc "Hoàn cọc"
            {
                RentalOrderId = order.RentalOrderId,
                PaymentDate = DateTime.Now,
                Amount = calc.SettlementAmount, // Giá trị tuyệt đối |GrandTotal - TotalDeposit|
                PaymentType = calc.SettlementType, // NetAmount < 0 => "Hoàn cọc", ngược lại "Thanh toán"
                PaymentMethod = method,
                Note = string.IsNullOrWhiteSpace(req.Note)
                    ? $"{calc.SettlementType} khi trả phiếu {order.OrderCode} ({calc.RentalDays} ngày thuê, quá hạn {calc.OverdueDays} ngày)"
                    : req.Note.Trim()
            });

            await unitOfWork.CommitAsync(); // [TRANSACTION] SaveChanges + Commit 4 bảng
            string actionDesc = calc.NetAmount < 0
                ? $"Hoàn cọc cho khách: {calc.SettlementAmount:N0} đ"
                : $"Khách thanh toán thêm: {calc.SettlementAmount:N0} đ";
            return ServiceResult<RentalOrderSummaryDto>.Ok(
                MapToSummaryDto(order, DateTime.Today),
                $"Trả thiết bị & tất toán phiếu {order.OrderCode} thành công! Tổng tiền: {calc.GrandTotal:N0} đ ({actionDesc}).");
        }
        catch (Exception ex)
        {
            await unitOfWork.RollbackAsync(); // [TRANSACTION] Lỗi -> Rollback & Clear ChangeTracker
            return ServiceResult<RentalOrderSummaryDto>.Fail($"Lỗi Transaction khi trả thiết bị (đã Rollback): {ex.Message}");
        }
    }

    // --- Công thức tính tiền thuê, phụ phí trễ 50%/ngày, phí hư hỏng & đối trừ cọc ---
    private static ReturnCalculationDto ComputeReturn(RentalOrder order, DateTime actualReturn, IReadOnlyDictionary<int, decimal> damageFees)
    {
        int rentalDays = Math.Max(1, (actualReturn.Date - order.RentDate.Date).Days); // Thuê trong ngày vẫn tính tối thiểu 1 ngày
        int overdueDays = Math.Max(0, (actualReturn.Date - order.ExpectedReturnDate.Date).Days); // Trả đúng/sớm hạn => 0 ngày trễ
        decimal baseFee = order.RentalOrderDetails.Sum(d => d.Quantity * d.UnitDailyRate * rentalDays); // Tiền thuê cơ bản
        decimal overdueFee = order.RentalOrderDetails.Sum(d => d.Quantity * d.UnitDailyRate * overdueDays * OverdueSurchargeRate); // Phạt trễ 50%/ngày
        decimal damageFee = order.RentalOrderDetails.Sum(d => damageFees.TryGetValue(d.DetailId, out var f) ? f : d.DamageFee); // Tổng phí hư hỏng
        decimal grandTotal = baseFee + overdueFee + damageFee; // Tổng chi phí khách phải chịu
        return new ReturnCalculationDto
        {
            RentalDays = rentalDays,
            OverdueDays = overdueDays,
            BaseRentalFee = baseFee,
            OverdueFee = overdueFee,
            TotalDamageFee = damageFee,
            GrandTotal = grandTotal,
            TotalDeposit = order.TotalDeposit,
            NetAmount = grandTotal - order.TotalDeposit // Âm = hoàn cọc, Dương = thu thêm
        };
    }

    // --- Chuyển Entity RentalOrder -> DTO tóm tắt hiển thị trên DataGridView ---
    private static RentalOrderSummaryDto MapToSummaryDto(RentalOrder o, DateTime today) => new()
    {
        RentalOrderId = o.RentalOrderId,
        OrderCode = o.OrderCode,
        CustomerId = o.CustomerId,
        CustomerName = o.Customer?.FullName ?? "",
        CustomerPhone = o.Customer?.Phone ?? "",
        RentDate = o.RentDate,
        ExpectedReturnDate = o.ExpectedReturnDate,
        ActualReturnDate = o.ActualReturnDate,
        TotalDeposit = o.TotalDeposit,
        TotalAmount = o.TotalAmount,
        Status = o.Status != "Đã trả" && o.ExpectedReturnDate.Date < today ? "Quá hạn" : o.Status, // Tự đánh dấu quá hạn nếu trễ ngày hẹn
        EquipmentLineCount = o.RentalOrderDetails.Count,
        EquipmentSummary = string.Join(", ", o.RentalOrderDetails.Select(d => $"{d.Equipment?.Name ?? "Thiết bị"} x{d.Quantity}")) // Chuỗi tóm tắt thiết bị
    };
}
