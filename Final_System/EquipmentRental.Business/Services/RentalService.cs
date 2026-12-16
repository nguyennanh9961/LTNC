using EquipmentRental.Business.DTOs;
using EquipmentRental.Business.Interfaces;
using EquipmentRental.DataAccess.Entities;
using EquipmentRental.DataAccess.Interfaces;

namespace EquipmentRental.Business.Services;

public class RentalService : IRentalService
{
    private const decimal OverdueSurchargeRate = 0.50m;

    private readonly IRentalOrderDAO _orderDao;
    private readonly IRentalOrderDetailDAO _detailDao;
    private readonly IEquipmentDAO _equipmentDao;
    private readonly ICustomerDAO _customerDao;
    private readonly IPaymentDAO _paymentDao;
    private readonly IUnitOfWork _unitOfWork;

    public RentalService(
        IRentalOrderDAO orderDao,
        IRentalOrderDetailDAO detailDao,
        IEquipmentDAO equipmentDao,
        ICustomerDAO customerDao,
        IPaymentDAO paymentDao,
        IUnitOfWork unitOfWork)
    {
        _orderDao = orderDao;
        _detailDao = detailDao;
        _equipmentDao = equipmentDao;
        _customerDao = customerDao;
        _paymentDao = paymentDao;
        _unitOfWork = unitOfWork;
    }

    public async Task<string> GenerateNextOrderCodeAsync()
    {
        string prefix = $"PT-{DateTime.Now:yyyyMMdd}-";
        int count = await _orderDao.CountByDatePrefixAsync(prefix);
        string candidate = $"{prefix}{count + 1:D3}";
        while (await _orderDao.ExistsByOrderCodeAsync(candidate))
        {
            count++;
            candidate = $"{prefix}{count + 1:D3}";
        }

        return candidate;
    }

    public async Task<List<RentalOrderSummaryDto>> GetActiveOrdersAsync(string? keyword = null, string? status = null)
    {
        List<RentalOrder> orders = await _orderDao.GetActiveOrdersAsync(keyword, status);
        DateTime today = DateTime.Today;

        return orders.Select(o => MapToSummaryDto(o, today)).ToList();
    }

    public async Task<List<RentalOrderDetailViewDto>> GetOrderDetailsAsync(int rentalOrderId)
    {
        List<RentalOrderDetail> details = await _detailDao.GetByOrderIdAsync(rentalOrderId);
        return details.Select(d => new RentalOrderDetailViewDto
        {
            DetailId = d.DetailId,
            RentalOrderId = d.RentalOrderId,
            EquipmentId = d.EquipmentId,
            EquipmentCode = d.Equipment?.Code ?? string.Empty,
            EquipmentName = d.Equipment?.Name ?? string.Empty,
            Quantity = d.Quantity,
            UnitDailyRate = d.UnitDailyRate,
            UnitDeposit = d.UnitDeposit,
            DamageFee = d.DamageFee,
            Note = d.Note
        }).ToList();
    }

    public async Task<ServiceResult<ReturnCalculationDto>> CalculateReturnPreviewAsync(
        int rentalOrderId,
        DateTime actualReturnDate,
        IEnumerable<ReturnDetailDamageDto> detailDamages)
    {
        RentalOrder? order = await _orderDao.GetByIdWithDetailsAsync(rentalOrderId);
        if (order == null)
        {
            return ServiceResult<ReturnCalculationDto>.Fail("Không tìm thấy phiếu thuê.");
        }

        if (actualReturnDate.Date < order.RentDate.Date)
        {
            return ServiceResult<ReturnCalculationDto>.FailField(
                "ActualReturnDate",
                "Ngày trả thực tế không được nhỏ hơn ngày thuê.");
        }

        Dictionary<int, decimal> damageMap = detailDamages.ToDictionary(x => x.DetailId, x => Math.Max(0m, x.DamageFee));
        ReturnCalculationDto calc = ComputeReturnCalculation(order, actualReturnDate, damageMap);
        return ServiceResult<ReturnCalculationDto>.Ok(calc);
    }

    public async Task<ServiceResult<RentalOrderSummaryDto>> CreateRentalAsync(RentalRequestDto request)
    {
        if (request.CustomerId <= 0 || await _customerDao.GetByIdAsync(request.CustomerId) == null)
        {
            return ServiceResult<RentalOrderSummaryDto>.FailField("CustomerId", "Vui lòng chọn khách hàng hợp lệ.");
        }

        if (request.ExpectedReturnDate.Date < request.RentDate.Date)
        {
            return ServiceResult<RentalOrderSummaryDto>.FailField(
                "ExpectedReturnDate",
                "Ngày hẹn trả phải lớn hơn hoặc bằng ngày thuê.");
        }

        if (request.Items == null || request.Items.Count == 0)
        {
            return ServiceResult<RentalOrderSummaryDto>.Fail("Phiếu thuê phải có ít nhất 1 thiết bị.");
        }

        // Gộp số lượng nếu cùng một thiết bị xuất hiện nhiều dòng
        List<RentalRequestItemDto> mergedItems = request.Items
            .GroupBy(i => i.EquipmentId)
            .Select(g => new RentalRequestItemDto
            {
                EquipmentId = g.Key,
                Quantity = g.Sum(x => x.Quantity),
                Note = string.Join("; ", g.Select(x => x.Note).Where(n => !string.IsNullOrWhiteSpace(n)))
            })
            .ToList();

        if (mergedItems.Any(i => i.Quantity <= 0))
        {
            return ServiceResult<RentalOrderSummaryDto>.Fail("Số lượng thuê của mỗi thiết bị phải lớn hơn 0.");
        }

        string orderCode = string.IsNullOrWhiteSpace(request.OrderCode)
            ? await GenerateNextOrderCodeAsync()
            : request.OrderCode.Trim().ToUpperInvariant();

        if (await _orderDao.ExistsByOrderCodeAsync(orderCode))
        {
            return ServiceResult<RentalOrderSummaryDto>.FailField("OrderCode", "Mã phiếu thuê đã tồn tại.");
        }

        List<Equipment> equipments = await _equipmentDao.GetByIdsAsync(mergedItems.Select(i => i.EquipmentId));
        Dictionary<int, Equipment> eqMap = equipments.ToDictionary(e => e.EquipmentId);

        foreach (RentalRequestItemDto item in mergedItems)
        {
            if (!eqMap.TryGetValue(item.EquipmentId, out Equipment? eq))
            {
                return ServiceResult<RentalOrderSummaryDto>.Fail($"Thiết bị ID={item.EquipmentId} không tồn tại.");
            }

            if (eq.Status != "Sẵn sàng")
            {
                return ServiceResult<RentalOrderSummaryDto>.Fail(
                    $"Thiết bị '{eq.Name}' hiện đang ở trạng thái '{eq.Status}', không thể cho thuê.");
            }

            if (item.Quantity > eq.AvailableQty)
            {
                return ServiceResult<RentalOrderSummaryDto>.Fail(
                    $"Thiết bị '{eq.Name}' chỉ còn {eq.AvailableQty} khả dụng (yêu cầu {item.Quantity}).");
            }
        }

        string paymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "Tiền mặt" : request.PaymentMethod.Trim();

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            decimal totalDeposit = 0m;
            var details = new List<RentalOrderDetail>();

            foreach (RentalRequestItemDto item in mergedItems)
            {
                Equipment eq = eqMap[item.EquipmentId];
                eq.AvailableQty -= item.Quantity;
                _equipmentDao.Update(eq);

                totalDeposit += eq.DepositAmount * item.Quantity;
                details.Add(new RentalOrderDetail
                {
                    EquipmentId = eq.EquipmentId,
                    Quantity = item.Quantity,
                    UnitDailyRate = eq.DailyRate,
                    UnitDeposit = eq.DepositAmount,
                    DamageFee = 0m,
                    Note = string.IsNullOrWhiteSpace(item.Note) ? null : item.Note.Trim()
                });
            }

            var order = new RentalOrder
            {
                CustomerId = request.CustomerId,
                OrderCode = orderCode,
                RentDate = request.RentDate,
                ExpectedReturnDate = request.ExpectedReturnDate,
                ActualReturnDate = null,
                TotalDeposit = totalDeposit,
                TotalAmount = 0m,
                Status = "Đang thuê",
                RentalOrderDetails = details,
                Payments = new List<Payment>
                {
                    new Payment
                    {
                        PaymentDate = DateTime.Now,
                        Amount = totalDeposit,
                        PaymentType = "Đặt cọc",
                        PaymentMethod = paymentMethod,
                        Note = string.IsNullOrWhiteSpace(request.PaymentNote)
                            ? $"Thu cọc lập phiếu {orderCode}"
                            : request.PaymentNote.Trim()
                    }
                }
            };

            await _orderDao.AddAsync(order);
            await _unitOfWork.CommitAsync();

            RentalOrder? saved = await _orderDao.GetByIdWithDetailsAsync(order.RentalOrderId);
            RentalOrderSummaryDto summary = saved != null
                ? MapToSummaryDto(saved, DateTime.Today)
                : new RentalOrderSummaryDto { RentalOrderId = order.RentalOrderId, OrderCode = orderCode, TotalDeposit = totalDeposit, Status = "Đang thuê" };

            return ServiceResult<RentalOrderSummaryDto>.Ok(
                summary,
                $"Lập phiếu thuê {orderCode} thành công! Đã ghi nhận tiền cọc {totalDeposit:N0} đ.");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            return ServiceResult<RentalOrderSummaryDto>.Fail($"Lỗi Transaction khi lập phiếu thuê (đã Rollback): {ex.Message}");
        }
    }

    public async Task<ServiceResult<RentalOrderSummaryDto>> ProcessReturnAsync(ReturnRequestDto request)
    {
        RentalOrder? order = await _orderDao.GetByIdWithDetailsAsync(request.RentalOrderId);
        if (order == null)
        {
            return ServiceResult<RentalOrderSummaryDto>.Fail("Không tìm thấy phiếu thuê.");
        }

        if (order.Status == "Đã trả")
        {
            return ServiceResult<RentalOrderSummaryDto>.Fail("Phiếu thuê này đã được hoàn tất trả trước đó.");
        }

        if (request.ActualReturnDate.Date < order.RentDate.Date)
        {
            return ServiceResult<RentalOrderSummaryDto>.FailField(
                "ActualReturnDate",
                "Ngày trả thực tế phải lớn hơn hoặc bằng ngày thuê.");
        }

        foreach (ReturnDetailDamageDto dmg in request.DetailDamages)
        {
            if (dmg.DamageFee < 0)
            {
                return ServiceResult<RentalOrderSummaryDto>.Fail("Phí hư hỏng không được nhỏ hơn 0.");
            }
        }

        Dictionary<int, ReturnDetailDamageDto> damageInputMap = request.DetailDamages
            .GroupBy(d => d.DetailId)
            .ToDictionary(g => g.Key, g => g.Last());

        Dictionary<int, decimal> damageFeeMap = damageInputMap.ToDictionary(kv => kv.Key, kv => kv.Value.DamageFee);
        ReturnCalculationDto calc = ComputeReturnCalculation(order, request.ActualReturnDate, damageFeeMap);

        string paymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "Tiền mặt" : request.PaymentMethod.Trim();

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            // 1. Cập nhật RentalOrder
            order.ActualReturnDate = request.ActualReturnDate;
            order.TotalAmount = calc.GrandTotal;
            order.Status = "Đã trả";
            _orderDao.Update(order);

            // 2. Cập nhật DamageFee trên từng RentalOrderDetail + hoàn tồn kho Equipment
            List<Equipment> equipments = await _equipmentDao.GetByIdsAsync(order.RentalOrderDetails.Select(d => d.EquipmentId));
            Dictionary<int, Equipment> eqMap = equipments.ToDictionary(e => e.EquipmentId);

            foreach (RentalOrderDetail detail in order.RentalOrderDetails)
            {
                if (damageInputMap.TryGetValue(detail.DetailId, out ReturnDetailDamageDto? input))
                {
                    detail.DamageFee = input.DamageFee;
                    if (!string.IsNullOrWhiteSpace(input.Note))
                    {
                        detail.Note = input.Note.Trim();
                    }
                    _detailDao.Update(detail);
                }

                if (eqMap.TryGetValue(detail.EquipmentId, out Equipment? eq))
                {
                    eq.AvailableQty = Math.Min(eq.TotalQty, eq.AvailableQty + detail.Quantity);
                    _equipmentDao.Update(eq);
                }
            }

            // 3. Ghi bản ghi Payment (Thanh toán thêm hoặc Hoàn cọc)
            var payment = new Payment
            {
                RentalOrderId = order.RentalOrderId,
                PaymentDate = DateTime.Now,
                Amount = calc.SettlementAmount,
                PaymentType = calc.SettlementType,
                PaymentMethod = paymentMethod,
                Note = string.IsNullOrWhiteSpace(request.Note)
                    ? $"{calc.SettlementType} khi trả phiếu {order.OrderCode} ({calc.RentalDays} ngày thuê, quá hạn {calc.OverdueDays} ngày)"
                    : request.Note.Trim()
            };
            await _paymentDao.AddAsync(payment);

            await _unitOfWork.CommitAsync();

            RentalOrderSummaryDto summary = MapToSummaryDto(order, DateTime.Today);
            string actionDesc = calc.NetAmount < 0
                ? $"Hoàn cọc cho khách: {calc.SettlementAmount:N0} đ"
                : $"Khách thanh toán thêm: {calc.SettlementAmount:N0} đ";

            return ServiceResult<RentalOrderSummaryDto>.Ok(
                summary,
                $"Trả thiết bị & tất toán phiếu {order.OrderCode} thành công! Tổng tiền: {calc.GrandTotal:N0} đ ({actionDesc}).");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            return ServiceResult<RentalOrderSummaryDto>.Fail($"Lỗi Transaction khi trả thiết bị (đã Rollback): {ex.Message}");
        }
    }

    private static ReturnCalculationDto ComputeReturnCalculation(
        RentalOrder order,
        DateTime actualReturnDate,
        IReadOnlyDictionary<int, decimal> damageFeeMap)
    {
        int rentalDays = Math.Max(1, (actualReturnDate.Date - order.RentDate.Date).Days);
        int overdueDays = Math.Max(0, (actualReturnDate.Date - order.ExpectedReturnDate.Date).Days);

        decimal baseRentalFee = order.RentalOrderDetails.Sum(d => d.Quantity * d.UnitDailyRate * rentalDays);
        decimal overdueFee = order.RentalOrderDetails.Sum(d => d.Quantity * d.UnitDailyRate * overdueDays * OverdueSurchargeRate);
        decimal totalDamageFee = order.RentalOrderDetails.Sum(d =>
            damageFeeMap.TryGetValue(d.DetailId, out decimal fee) ? fee : d.DamageFee);

        decimal grandTotal = baseRentalFee + overdueFee + totalDamageFee;
        decimal netAmount = grandTotal - order.TotalDeposit;

        return new ReturnCalculationDto
        {
            RentalDays = rentalDays,
            OverdueDays = overdueDays,
            BaseRentalFee = baseRentalFee,
            OverdueFee = overdueFee,
            TotalDamageFee = totalDamageFee,
            GrandTotal = grandTotal,
            TotalDeposit = order.TotalDeposit,
            NetAmount = netAmount
        };
    }

    private static RentalOrderSummaryDto MapToSummaryDto(RentalOrder o, DateTime today)
    {
        string displayStatus = o.Status != "Đã trả" && o.ExpectedReturnDate.Date < today
            ? "Quá hạn"
            : o.Status;

        string summary = string.Join(", ",
            o.RentalOrderDetails.Select(d => $"{d.Equipment?.Name ?? "Thiết bị"} x{d.Quantity}"));

        return new RentalOrderSummaryDto
        {
            RentalOrderId = o.RentalOrderId,
            OrderCode = o.OrderCode,
            CustomerId = o.CustomerId,
            CustomerName = o.Customer?.FullName ?? string.Empty,
            CustomerPhone = o.Customer?.Phone ?? string.Empty,
            RentDate = o.RentDate,
            ExpectedReturnDate = o.ExpectedReturnDate,
            ActualReturnDate = o.ActualReturnDate,
            TotalDeposit = o.TotalDeposit,
            TotalAmount = o.TotalAmount,
            Status = displayStatus,
            EquipmentLineCount = o.RentalOrderDetails.Count,
            EquipmentSummary = summary
        };
    }
}
