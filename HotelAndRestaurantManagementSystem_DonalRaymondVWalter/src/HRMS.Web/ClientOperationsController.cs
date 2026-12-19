using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HRMS.Infrastructure.ClientSchema;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace HRMS.Web;

public sealed class ClientOperationsPage
{
    public string Section { get; set; } = "";
    public HashSet<string> Grants { get; set; } = [];
    public ClientProperties Property { get; set; } = new();
    public List<ClientRoomTypes> RoomTypes { get; set; } = [];
    public List<ClientRooms> Rooms { get; set; } = [];
    public List<ClientGuests> Guests { get; set; } = [];
    public List<ClientReservations> Reservations { get; set; } = [];
    public List<ClientReservationRooms> ReservationRooms { get; set; } = [];
    public List<ClientBookingChannels> Channels { get; set; } = [];
    public List<ClientDiningAreas> Areas { get; set; } = [];
    public List<ClientDiningTables> Tables { get; set; } = [];
    public List<ClientMenuCategories> Categories { get; set; } = [];
    public List<ClientMenuItems> Menu { get; set; } = [];
    public List<ClientPosOrders> Orders { get; set; } = [];
    public List<ClientPosOrderItems> OrderItems { get; set; } = [];
    public List<ClientFolios> Folios { get; set; } = [];
    public List<ClientFolioLineItems> FolioLines { get; set; } = [];
    public List<ClientPayments> Payments { get; set; } = [];
    public List<ClientHousekeepingTasks> Tasks { get; set; } = [];
    public List<ClientStaffUsers> Staff { get; set; } = [];
    public List<ClientRoles> Roles { get; set; } = [];
    public List<ClientInventoryItems> Stock { get; set; } = [];
    public List<ClientStockMovements> Movements { get; set; } = [];
}

[Authorize(AuthenticationSchemes = "ClientCookie")]
[Route("client/work")]
public sealed class ClientOperationsController(ClientSchemaDb db, IPasswordHasher<ClientStaffUsers> passwords) : Controller
{
    private string PropertyId => User.FindFirstValue("property_id") ?? "";
    private string StaffId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    private static string Id() => Guid.NewGuid().ToString();
    private IActionResult Bad(string message, string section)
    {
        TempData["Error"] = message;
        return Redirect($"/client/work/{section}");
    }
    private IActionResult Done(string section)
    {
        TempData["Success"] = "Saved successfully.";
        return Redirect($"/client/work/{section}");
    }
    private async Task<bool> Active() => await db.Set<ClientStaffUsers>()
        .AnyAsync(x => x.StaffId == StaffId && x.PropertyId == PropertyId && x.Status == "ACTIVE");
    private async Task<bool> Permit(string permission)
    {
        if (!await Active()) return false;
        return await (from sr in db.Set<ClientStaffRoles>()
            join rp in db.Set<ClientRolePermissions>() on sr.RoleId equals rp.RoleId
            join p in db.Set<ClientPermissions>() on rp.PermissionId equals p.PermissionId
            where sr.StaffId == StaffId && p.Code == permission select p.PermissionId).AnyAsync();
    }

    [HttpGet("{section}")]
    public async Task<IActionResult> Index(string section)
    {
        if (section is not ("rooms" or "guests" or "reservations" or "restaurant" or "kitchen" or "folios" or "staff" or "inventory" or "property")) return NotFound();
        var required = section switch { "rooms" => "rooms", "guests" => "guests", "reservations" => "reserve",
            "restaurant" => "pos", "kitchen" => "kitchen", "folios" => "folio", "staff" => "admin", "property" => "admin", _ => "inventory" };
        if (!await Permit(required) &&
            !(section == "rooms" && await Permit("clean")) &&
            !(section == "reservations" && await Permit("desk")) &&
            !(section == "folios" && await Permit("cashier"))) return Forbid("ClientCookie");
        var model = new ClientOperationsPage { Section = section,
            Property = await db.Set<ClientProperties>().SingleAsync(x => x.PropertyId == PropertyId) };
        model.Grants = (await (from sr in db.Set<ClientStaffRoles>()
            join rp in db.Set<ClientRolePermissions>() on sr.RoleId equals rp.RoleId
            join p in db.Set<ClientPermissions>() on rp.PermissionId equals p.PermissionId
            where sr.StaffId == StaffId select p.Code).ToListAsync()).ToHashSet();
        if (section is "rooms" or "reservations")
        {
            model.RoomTypes = await db.Set<ClientRoomTypes>().Where(x => x.PropertyId == PropertyId).OrderBy(x => x.Name).ToListAsync();
            model.Rooms = await db.Set<ClientRooms>().Where(x => x.PropertyId == PropertyId).OrderBy(x => x.RoomNumber).ToListAsync();
        }
        if (section is "guests" or "reservations")
            model.Guests = await db.Set<ClientGuests>().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).Take(300).ToListAsync();
        if (section == "reservations")
        {
            model.Channels = await db.Set<ClientBookingChannels>().OrderBy(x => x.Name).ToListAsync();
            model.Reservations = await db.Set<ClientReservations>().Where(x => x.PropertyId == PropertyId).OrderByDescending(x => x.CreatedAt).Take(100).ToListAsync();
            var ids = model.Reservations.Select(x => x.ReservationId).ToList();
            model.ReservationRooms = await db.Set<ClientReservationRooms>().Where(x => ids.Contains(x.ReservationId)).ToListAsync();
        }
        if (section is "restaurant" or "kitchen")
        {
            model.Areas = await db.Set<ClientDiningAreas>().Where(x => x.PropertyId == PropertyId).OrderBy(x => x.Name).ToListAsync();
            var areaIds = model.Areas.Select(x => x.DiningAreaId).ToList();
            model.Tables = await db.Set<ClientDiningTables>().Where(x => areaIds.Contains(x.DiningAreaId)).OrderBy(x => x.TableCode).ToListAsync();
            model.Categories = await db.Set<ClientMenuCategories>().Where(x => x.PropertyId == PropertyId).OrderBy(x => x.SortOrder).ToListAsync();
            var categoryIds = model.Categories.Select(x => x.MenuCategoryId).ToList();
            model.Menu = await db.Set<ClientMenuItems>().Where(x => categoryIds.Contains(x.MenuCategoryId)).OrderBy(x => x.Name).ToListAsync();
            model.Orders = await db.Set<ClientPosOrders>().Where(x => x.PropertyId == PropertyId).OrderByDescending(x => x.OpenedAt).Take(100).ToListAsync();
            var orderIds = model.Orders.Select(x => x.PosOrderId).ToList();
            model.OrderItems = await db.Set<ClientPosOrderItems>().Where(x => orderIds.Contains(x.PosOrderId)).ToListAsync();
        }
        if (section == "folios")
        {
            model.Folios = await db.Set<ClientFolios>().Where(x => x.PropertyId == PropertyId).OrderByDescending(x => x.OpenedAt).Take(100).ToListAsync();
            var folioIds = model.Folios.Select(x => x.FolioId).ToList();
            model.FolioLines = await db.Set<ClientFolioLineItems>().Where(x => folioIds.Contains(x.FolioId)).ToListAsync();
            model.Payments = await db.Set<ClientPayments>().Where(x => folioIds.Contains(x.FolioId)).ToListAsync();
        }
        if (section == "rooms")
            model.Tasks = await db.Set<ClientHousekeepingTasks>().Where(x => x.PropertyId == PropertyId).OrderByDescending(x => x.ScheduledFor).Take(100).ToListAsync();
        if (section == "staff")
        {
            model.Staff = await db.Set<ClientStaffUsers>().Where(x => x.PropertyId == PropertyId).OrderBy(x => x.FullName).ToListAsync();
            model.Roles = await db.Set<ClientRoles>().Where(x => x.PropertyId == null || x.PropertyId == PropertyId).OrderBy(x => x.Name).ToListAsync();
        }
        if (section == "inventory")
        {
            model.Stock = await db.Set<ClientInventoryItems>().Where(x => x.PropertyId == PropertyId).OrderBy(x => x.Name).ToListAsync();
            var stockIds = model.Stock.Select(x => x.InventoryItemId).ToList();
            model.Movements = await db.Set<ClientStockMovements>().Where(x => stockIds.Contains(x.InventoryItemId)).OrderByDescending(x => x.OccurredAt).Take(100).ToListAsync();
        }
        return View(model);
    }

    [HttpPost("room-type")]
    public async Task<IActionResult> RoomType(string code, string name, int baseOccupancy, int maxOccupancy, decimal baseRate)
    {
        if (!await Permit("catalog")) return Forbid("ClientCookie");
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name) || baseOccupancy < 1 || maxOccupancy < baseOccupancy || baseRate < 0)
            return Bad("Enter a valid room type, capacity and rate.", "rooms");
        db.Set<ClientRoomTypes>().Add(new() { RoomTypeId = Id(), PropertyId = PropertyId,
            Code = code.Trim(), Name = name.Trim(), BaseOccupancy = baseOccupancy, MaxOccupancy = maxOccupancy, BaseRate = baseRate });
        await db.SaveChangesAsync(); return Done("rooms");
    }

    [HttpPost("room")]
    public async Task<IActionResult> Room(string roomTypeId, string roomNumber, int? floorNumber)
    {
        if (!await Permit("rooms")) return Forbid("ClientCookie");
        if (string.IsNullOrWhiteSpace(roomNumber) || !await db.Set<ClientRoomTypes>().AnyAsync(x => x.RoomTypeId == roomTypeId && x.PropertyId == PropertyId))
            return Bad("Choose a room type and enter a room number.", "rooms");
        if (await db.Set<ClientRooms>().AnyAsync(x => x.PropertyId == PropertyId && x.RoomNumber == roomNumber.Trim()))
            return Bad("That room number already exists.", "rooms");
        db.Set<ClientRooms>().Add(new() { RoomId = Id(), PropertyId = PropertyId, RoomTypeId = roomTypeId,
            RoomNumber = roomNumber.Trim(), FloorNumber = floorNumber, HousekeepingStatus = "CLEAN",
            OccupancyStatus = "VACANT", IsActive = true });
        await db.SaveChangesAsync(); return Done("rooms");
    }

    [HttpPost("room-status")]
    public async Task<IActionResult> RoomStatus(string roomId, string housekeepingStatus, string reason)
    {
        if (!await Permit("clean")) return Forbid("ClientCookie");
        if (housekeepingStatus is not ("CLEAN" or "DIRTY" or "INSPECTION" or "OUT_OF_SERVICE")) return Bad("Invalid room status.", "rooms");
        var room = await db.Set<ClientRooms>().SingleOrDefaultAsync(x => x.RoomId == roomId && x.PropertyId == PropertyId);
        if (room is null) return NotFound();
        room.HousekeepingStatus = housekeepingStatus;
        db.Set<ClientRoomStatusHistory>().Add(new() { RoomStatusHistoryId = Id(), RoomId = roomId,
            ChangedByStaffId = StaffId, HousekeepingStatus = housekeepingStatus, OccupancyStatus = room.OccupancyStatus,
            Reason = reason?.Trim(), ChangedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(); return Done("rooms");
    }

    [HttpPost("guest")]
    public async Task<IActionResult> Guest(string firstName, string lastName, string? email, string? phone)
    {
        if (!await Permit("guests")) return Forbid("ClientCookie");
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName)) return Bad("Enter the guest's name.", "guests");
        if (!string.IsNullOrWhiteSpace(email) && !new EmailAddressAttribute().IsValid(email)) return Bad("Enter a valid email address.", "guests");
        db.Set<ClientGuests>().Add(new() { GuestId = Id(), FirstName = firstName.Trim(), LastName = lastName.Trim(),
            Email = email?.Trim(), Phone = phone?.Trim(), CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(); return Done("guests");
    }

    [HttpPost("reservation")]
    public async Task<IActionResult> Reservation(string guestId, string roomId, DateOnly checkInDate, DateOnly checkOutDate, int adults, int children)
    {
        if (!await Permit("reserve")) return Forbid("ClientCookie");
        if (checkOutDate <= checkInDate || adults < 1 || children < 0 ||
            !await db.Set<ClientGuests>().AnyAsync(x => x.GuestId == guestId)) return Bad("Check the guest, dates and occupancy.", "reservations");
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var room = await db.Set<ClientRooms>().FromSqlInterpolated($"SELECT * FROM rooms WHERE room_id = {roomId} FOR UPDATE").SingleOrDefaultAsync();
        if (room is null || room.PropertyId != PropertyId || !room.IsActive || room.HousekeepingStatus == "OUT_OF_SERVICE")
            return Bad("Choose an available room.", "reservations");
        var type = await db.Set<ClientRoomTypes>().SingleAsync(x => x.RoomTypeId == room.RoomTypeId);
        if (adults + children > type.MaxOccupancy) return Bad("The room cannot hold that many guests.", "reservations");
        var overlap = await (from rr in db.Set<ClientReservationRooms>() join r in db.Set<ClientReservations>() on rr.ReservationId equals r.ReservationId
            where rr.RoomId == roomId && r.Status != "CANCELLED" && r.Status != "CHECKED_OUT" &&
            r.CheckInDate < checkOutDate && r.CheckOutDate > checkInDate select rr.ReservationRoomId).AnyAsync();
        if (overlap) return Bad("That room is already booked for those dates.", "reservations");
        var channel = await db.Set<ClientBookingChannels>().FirstOrDefaultAsync(x => x.Code == "DIRECT");
        if (channel is null)
        {
            channel = new() { ChannelId = Id(), Code = "DIRECT", Name = "Direct booking", ChannelType = "DIRECT", CommissionPct = 0 };
            db.Set<ClientBookingChannels>().Add(channel);
        }
        var reservation = new ClientReservations { ReservationId = Id(), PropertyId = PropertyId, ChannelId = channel.ChannelId,
            PrimaryGuestId = guestId, ConfirmationCode = $"HR{DateTime.UtcNow:yyMMdd}{Random.Shared.Next(100000, 999999)}",
            CheckInDate = checkInDate, CheckOutDate = checkOutDate, Adults = adults, Children = children,
            Status = "CONFIRMED", CreatedAt = DateTime.UtcNow };
        db.Set<ClientReservations>().Add(reservation);
        db.Set<ClientReservationRooms>().Add(new() { ReservationRoomId = Id(), ReservationId = reservation.ReservationId,
            RoomId = roomId, RoomTypeId = room.RoomTypeId, NightlyRate = type.BaseRate });
        db.Set<ClientReservationGuests>().Add(new() { ReservationId = reservation.ReservationId, GuestId = guestId, IsPrimary = true });
        db.Set<ClientFolios>().Add(new() { FolioId = Id(), PropertyId = PropertyId, FolioType = "GUEST",
            ReservationId = reservation.ReservationId, GuestId = guestId, Status = "OPEN", OpenedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(); await transaction.CommitAsync(); return Done("reservations");
    }

    [HttpPost("reservation-status")]
    public async Task<IActionResult> ReservationStatus(string reservationId, string status)
    {
        if (!await Permit("desk")) return Forbid("ClientCookie");
        await using var transaction = await db.Database.BeginTransactionAsync();
        var reservation = await db.Set<ClientReservations>().SingleOrDefaultAsync(x => x.ReservationId == reservationId && x.PropertyId == PropertyId);
        if (reservation is null) return NotFound();
        var assignment = await db.Set<ClientReservationRooms>().SingleAsync(x => x.ReservationId == reservationId);
        var room = await db.Set<ClientRooms>().SingleAsync(x => x.RoomId == assignment.RoomId && x.PropertyId == PropertyId);
        if (status == "CHECKED_IN" && reservation.Status == "CONFIRMED")
        {
            if (room.HousekeepingStatus != "CLEAN" || room.OccupancyStatus != "VACANT") return Bad("The room must be clean and vacant before check-in.", "reservations");
            reservation.Status = status; assignment.ActualCheckInAt = DateTime.UtcNow; room.OccupancyStatus = "OCCUPIED";
        }
        else if (status == "CHECKED_OUT" && reservation.Status == "CHECKED_IN")
        {
            reservation.Status = status; assignment.ActualCheckOutAt = DateTime.UtcNow; room.OccupancyStatus = "VACANT"; room.HousekeepingStatus = "DIRTY";
            var folio = await db.Set<ClientFolios>().SingleAsync(x => x.ReservationId == reservation.ReservationId && x.PropertyId == PropertyId && x.FolioType == "GUEST");
            var nights = reservation.CheckOutDate.DayNumber - reservation.CheckInDate.DayNumber;
            var roomTotal = nights * assignment.NightlyRate;
            db.Set<ClientFolioLineItems>().Add(new() { LineItemId = Id(), FolioId = folio.FolioId,
                SourceDomain = "ROOM", SourceRefId = assignment.ReservationRoomId, Description = $"Room {room.RoomNumber} - {nights} night(s)",
                Quantity = nights, GrossAmount = roomTotal, NetAmount = roomTotal, PostedAt = DateTime.UtcNow });
            db.Set<ClientHousekeepingTasks>().Add(new() { TaskId = Id(), PropertyId = PropertyId, RoomId = room.RoomId,
                ReservationRoomId = assignment.ReservationRoomId, TaskType = "CHECKOUT_CLEAN", Status = "OPEN", ScheduledFor = DateOnly.FromDateTime(DateTime.Today) });
        }
        else if (status == "CANCELLED" && reservation.Status == "CONFIRMED") reservation.Status = status;
        else return Bad("This status change is not available.", "reservations");
        db.Set<ClientRoomStatusHistory>().Add(new() { RoomStatusHistoryId = Id(), RoomId = room.RoomId,
            ChangedByStaffId = StaffId, HousekeepingStatus = room.HousekeepingStatus, OccupancyStatus = room.OccupancyStatus,
            Reason = status, ChangedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(); await transaction.CommitAsync(); return Done("reservations");
    }

    [HttpPost("dining-area")]
    public async Task<IActionResult> DiningArea(string name)
    {
        if (!await Permit("catalog")) return Forbid("ClientCookie");
        if (string.IsNullOrWhiteSpace(name)) return Bad("Enter an area name.", "restaurant");
        db.Set<ClientDiningAreas>().Add(new() { DiningAreaId = Id(), PropertyId = PropertyId, Name = name.Trim(), AreaType = "RESTAURANT" });
        await db.SaveChangesAsync(); return Done("restaurant");
    }
    [HttpPost("dining-table")]
    public async Task<IActionResult> DiningTable(string diningAreaId, string tableCode, int seatCapacity)
    {
        if (!await Permit("catalog")) return Forbid("ClientCookie");
        if (string.IsNullOrWhiteSpace(tableCode) || seatCapacity < 1 || !await db.Set<ClientDiningAreas>().AnyAsync(x => x.DiningAreaId == diningAreaId && x.PropertyId == PropertyId))
            return Bad("Choose an area and enter a valid table.", "restaurant");
        db.Set<ClientDiningTables>().Add(new() { DiningTableId = Id(), DiningAreaId = diningAreaId, TableCode = tableCode.Trim(), SeatCapacity = seatCapacity, Status = "AVAILABLE" });
        await db.SaveChangesAsync(); return Done("restaurant");
    }
    [HttpPost("menu-category")]
    public async Task<IActionResult> MenuCategory(string name)
    {
        if (!await Permit("catalog")) return Forbid("ClientCookie");
        if (string.IsNullOrWhiteSpace(name)) return Bad("Enter a category name.", "restaurant");
        db.Set<ClientMenuCategories>().Add(new() { MenuCategoryId = Id(), PropertyId = PropertyId, Name = name.Trim(), SortOrder = 0 });
        await db.SaveChangesAsync(); return Done("restaurant");
    }
    [HttpPost("menu-item")]
    public async Task<IActionResult> MenuItem(string menuCategoryId, string sku, string name, decimal price)
    {
        if (!await Permit("catalog")) return Forbid("ClientCookie");
        if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(name) || price < 0 ||
            !await db.Set<ClientMenuCategories>().AnyAsync(x => x.MenuCategoryId == menuCategoryId && x.PropertyId == PropertyId))
            return Bad("Choose a category and enter a valid item.", "restaurant");
        db.Set<ClientMenuItems>().Add(new() { MenuItemId = Id(), MenuCategoryId = menuCategoryId,
            Sku = sku.Trim(), Name = name.Trim(), Price = price, IsActive = true });
        await db.SaveChangesAsync(); return Done("restaurant");
    }
    [HttpPost("pos-order")]
    public async Task<IActionResult> PosOrder(string? diningTableId)
    {
        if (!await Permit("pos")) return Forbid("ClientCookie");
        ClientDiningTables? table = null;
        if (!string.IsNullOrEmpty(diningTableId))
        {
            table = await (from t in db.Set<ClientDiningTables>() join a in db.Set<ClientDiningAreas>() on t.DiningAreaId equals a.DiningAreaId
                where t.DiningTableId == diningTableId && a.PropertyId == PropertyId select t).SingleOrDefaultAsync();
            if (table is null || table.Status != "AVAILABLE") return Bad("Choose an available table.", "restaurant");
        }
        var order = new ClientPosOrders { PosOrderId = Id(), PropertyId = PropertyId, OrderType = table is null ? "TAKEAWAY" : "DINE_IN",
            Status = "OPEN", ServerStaffId = StaffId, OpenedAt = DateTime.UtcNow };
        db.Set<ClientPosOrders>().Add(order);
        if (table is not null)
        {
            table.Status = "OCCUPIED";
            db.Set<ClientPosOrderTableAssignments>().Add(new() { PosOrderId = order.PosOrderId, DiningTableId = table.DiningTableId, AssignedAt = DateTime.UtcNow });
        }
        await db.SaveChangesAsync(); return Done("restaurant");
    }
    [HttpPost("pos-item")]
    public async Task<IActionResult> PosItem(string posOrderId, string menuItemId, int quantity)
    {
        if (!await Permit("pos")) return Forbid("ClientCookie");
        var order = await db.Set<ClientPosOrders>().SingleOrDefaultAsync(x => x.PosOrderId == posOrderId && x.PropertyId == PropertyId && x.Status == "OPEN");
        var item = await (from m in db.Set<ClientMenuItems>() join c in db.Set<ClientMenuCategories>() on m.MenuCategoryId equals c.MenuCategoryId
            where m.MenuItemId == menuItemId && c.PropertyId == PropertyId && m.IsActive select m).SingleOrDefaultAsync();
        if (order is null || item is null || quantity < 1) return Bad("Choose an open order and an active menu item.", "restaurant");
        db.Set<ClientPosOrderItems>().Add(new() { PosOrderItemId = Id(), PosOrderId = order.PosOrderId,
            MenuItemId = item.MenuItemId, Quantity = quantity, UnitPrice = item.Price });
        await db.SaveChangesAsync(); return Done("restaurant");
    }
    [HttpPost("pos-close")]
    public async Task<IActionResult> PosClose(string posOrderId)
    {
        if (!await Permit("cashier")) return Forbid("ClientCookie");
        await using var transaction = await db.Database.BeginTransactionAsync();
        var order = await db.Set<ClientPosOrders>().SingleOrDefaultAsync(x => x.PosOrderId == posOrderId && x.PropertyId == PropertyId && x.Status == "OPEN");
        if (order is null) return NotFound();
        var items = await db.Set<ClientPosOrderItems>().Where(x => x.PosOrderId == posOrderId).ToListAsync();
        if (items.Count == 0) return Bad("Add at least one item before closing an order.", "restaurant");
        var folio = new ClientFolios { FolioId = Id(), PropertyId = PropertyId, FolioType = "POS",
            GuestId = order.GuestId, Status = "OPEN", OpenedAt = DateTime.UtcNow };
        db.Set<ClientFolios>().Add(folio);
        foreach (var item in items)
        {
            var menu = await db.Set<ClientMenuItems>().SingleAsync(x => x.MenuItemId == item.MenuItemId);
            db.Set<ClientFolioLineItems>().Add(new() { LineItemId = Id(), FolioId = folio.FolioId,
                SourceDomain = "POS", SourceRefId = item.PosOrderItemId, Description = menu.Name,
                Quantity = item.Quantity, GrossAmount = item.Quantity * item.UnitPrice,
                NetAmount = item.Quantity * item.UnitPrice, PostedAt = DateTime.UtcNow });
        }
        order.Status = "CLOSED"; order.ClosedAt = DateTime.UtcNow;
        var assignments = await db.Set<ClientPosOrderTableAssignments>().Where(x => x.PosOrderId == posOrderId).ToListAsync();
        foreach (var assignment in assignments)
        {
            var table = await db.Set<ClientDiningTables>().SingleAsync(x => x.DiningTableId == assignment.DiningTableId);
            table.Status = "AVAILABLE";
        }
        await db.SaveChangesAsync(); await transaction.CommitAsync(); return Done("restaurant");
    }
    [HttpPost("payment")]
    public async Task<IActionResult> Payment(string folioId, string paymentMethod, decimal amount)
    {
        if (!await Permit("cashier")) return Forbid("ClientCookie");
        if (paymentMethod is not ("CASH" or "CARD" or "BANK") || amount <= 0) return Bad("Enter a valid payment.", "folios");
        await using var transaction = await db.Database.BeginTransactionAsync();
        var folio = await db.Set<ClientFolios>().SingleOrDefaultAsync(x => x.FolioId == folioId && x.PropertyId == PropertyId && x.Status == "OPEN");
        if (folio is null) return NotFound();
        var total = await db.Set<ClientFolioLineItems>().Where(x => x.FolioId == folioId).SumAsync(x => x.NetAmount);
        var paid = await db.Set<ClientPayments>().Where(x => x.FolioId == folioId && x.Status == "PAID").SumAsync(x => x.Amount);
        if (total <= 0 || amount > total - paid) return Bad("Payment exceeds the folio balance.", "folios");
        db.Set<ClientPayments>().Add(new() { PaymentId = Id(), FolioId = folioId, ProcessedByStaffId = StaffId,
            PaymentMethod = paymentMethod, Status = "PAID", Amount = amount, ProcessedAt = DateTime.UtcNow });
        if (amount == total - paid) { folio.Status = "CLOSED"; folio.ClosedAt = DateTime.UtcNow; }
        await db.SaveChangesAsync(); await transaction.CommitAsync(); return Done("folios");
    }

    [HttpPost("task-complete")]
    public async Task<IActionResult> TaskComplete(string taskId)
    {
        if (!await Permit("clean")) return Forbid("ClientCookie");
        var task = await db.Set<ClientHousekeepingTasks>().SingleOrDefaultAsync(x => x.TaskId == taskId && x.PropertyId == PropertyId && x.Status == "OPEN");
        if (task is null) return NotFound();
        var room = await db.Set<ClientRooms>().SingleAsync(x => x.RoomId == task.RoomId && x.PropertyId == PropertyId);
        if (room.OccupancyStatus != "VACANT") return Bad("The room must be vacant to complete cleaning.", "rooms");
        task.Status = "COMPLETE"; task.CompletedAt = DateTime.UtcNow; room.HousekeepingStatus = "CLEAN";
        db.Set<ClientRoomStatusHistory>().Add(new() { RoomStatusHistoryId = Id(), RoomId = room.RoomId,
            ChangedByStaffId = StaffId, HousekeepingStatus = "CLEAN", OccupancyStatus = room.OccupancyStatus,
            Reason = "Housekeeping completed", ChangedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(); return Done("rooms");
    }

    [HttpPost("stock-item")]
    public async Task<IActionResult> StockItem(string sku, string name, string uom, decimal reorderLevel)
    {
        if (!await Permit("inventory")) return Forbid("ClientCookie");
        if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(uom) || reorderLevel < 0)
            return Bad("Enter an item, unit and reorder level.", "inventory");
        if (await db.Set<ClientInventoryItems>().AnyAsync(x => x.PropertyId == PropertyId && x.Sku == sku.Trim()))
            return Bad("That SKU already exists.", "inventory");
        db.Set<ClientInventoryItems>().Add(new() { InventoryItemId = Id(), PropertyId = PropertyId,
            Sku = sku.Trim(), Name = name.Trim(), Uom = uom.Trim(), ReorderLevel = reorderLevel, CurrentQty = 0 });
        await db.SaveChangesAsync(); return Done("inventory");
    }

    [HttpPost("stock-movement")]
    public async Task<IActionResult> StockMovement(string inventoryItemId, string movementType, decimal quantity, string reason)
    {
        if (!await Permit("inventory")) return Forbid("ClientCookie");
        if (movementType is not ("RECEIPT" or "WASTE" or "ADJUSTMENT") || quantity == 0 ||
            (movementType == "RECEIPT" && quantity < 0) || (movementType == "WASTE" && quantity > 0))
            return Bad("Enter a valid stock movement.", "inventory");
        await using var transaction = await db.Database.BeginTransactionAsync();
        var item = await db.Set<ClientInventoryItems>()
            .FromSqlInterpolated($"SELECT * FROM inventory_items WHERE inventory_item_id = {inventoryItemId} FOR UPDATE").SingleOrDefaultAsync();
        if (item is null || item.PropertyId != PropertyId) return NotFound();
        if (item.CurrentQty + quantity < 0) return Bad("Stock cannot fall below zero.", "inventory");
        item.CurrentQty += quantity;
        db.Set<ClientStockMovements>().Add(new() { MovementId = Id(), InventoryItemId = item.InventoryItemId,
            ActorStaffId = StaffId, MovementType = movementType, QtyDelta = quantity, Reason = reason?.Trim(), OccurredAt = DateTime.UtcNow });
        await db.SaveChangesAsync(); await transaction.CommitAsync(); return Done("inventory");
    }

    [HttpPost("staff")]
    public async Task<IActionResult> Staff(string username, string email, string fullName, string password, string roleId)
    {
        if (!await Permit("admin")) return Forbid("ClientCookie");
        var role = await db.Set<ClientRoles>().SingleOrDefaultAsync(x => x.RoleId == roleId && (x.PropertyId == null || x.PropertyId == PropertyId));
        if (role is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName) ||
            !new EmailAddressAttribute().IsValid(email) || string.IsNullOrEmpty(password) || password.Length < 12)
            return Bad("Enter a role, account details and a password of at least 12 characters.", "staff");
        if (await db.Set<ClientStaffUsers>().AnyAsync(x => x.Username == username.Trim() || x.Email == email.Trim()))
            return Bad("That username or email is already in use.", "staff");
        var user = new ClientStaffUsers { StaffId = Id(), PropertyId = PropertyId, Username = username.Trim(),
            Email = email.Trim(), FullName = fullName.Trim(), Status = "ACTIVE", CreatedAt = DateTime.UtcNow };
        user.PasswordHash = passwords.HashPassword(user, password);
        db.Set<ClientStaffUsers>().Add(user);
        db.Set<ClientStaffRoles>().Add(new() { StaffId = user.StaffId, RoleId = roleId, AssignedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(); return Done("staff");
    }

    [HttpPost("staff-status")]
    public async Task<IActionResult> StaffStatus(string staffId, string status)
    {
        if (!await Permit("admin")) return Forbid("ClientCookie");
        if (status is not ("ACTIVE" or "DISABLED")) return Bad("Invalid account status.", "staff");
        var target = await db.Set<ClientStaffUsers>().SingleOrDefaultAsync(x => x.StaffId == staffId && x.PropertyId == PropertyId);
        if (target is null) return NotFound();
        if (target.StaffId == StaffId && status == "DISABLED") return Bad("You cannot disable your own account.", "staff");
        if (status == "DISABLED")
        {
            var superAdmin = await (from sr in db.Set<ClientStaffRoles>() join role in db.Set<ClientRoles>() on sr.RoleId equals role.RoleId
                where sr.StaffId == target.StaffId && role.Code == "SUPER_ADMIN" select sr.StaffId).AnyAsync();
            if (superAdmin)
            {
                var otherAdmins = await (from u in db.Set<ClientStaffUsers>() join sr in db.Set<ClientStaffRoles>() on u.StaffId equals sr.StaffId
                    join role in db.Set<ClientRoles>() on sr.RoleId equals role.RoleId
                    where u.PropertyId == PropertyId && u.StaffId != target.StaffId && u.Status == "ACTIVE" && role.Code == "SUPER_ADMIN"
                    select u.StaffId).AnyAsync();
                if (!otherAdmins) return Bad("The last active administrator must stay enabled.", "staff");
            }
        }
        target.Status = status; await db.SaveChangesAsync(); return Done("staff");
    }

    [HttpPost("property")]
    public async Task<IActionResult> Property(string name, string timezone, string currencyCode, string? taxRegNo)
    {
        if (!await Permit("admin")) return Forbid("ClientCookie");
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(timezone) || currencyCode?.Trim().Length != 3)
            return Bad("Enter a property name, timezone and three-letter currency code.", "property");
        var property = await db.Set<ClientProperties>().SingleAsync(x => x.PropertyId == PropertyId);
        property.Name = name.Trim(); property.Timezone = timezone.Trim(); property.CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        property.TaxRegNo = taxRegNo?.Trim();
        await db.SaveChangesAsync(); return Done("property");
    }
}
