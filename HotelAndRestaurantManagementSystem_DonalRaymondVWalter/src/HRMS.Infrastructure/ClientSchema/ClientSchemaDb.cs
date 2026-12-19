using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.ClientSchema;

public class ClientProperties
{
    public string PropertyId { get; set; } = "";
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Timezone { get; set; } = "";
    public string CurrencyCode { get; set; } = "";
    public string? TaxRegNo { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ClientRoles
{
    public string RoleId { get; set; } = "";
    public string? PropertyId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Scope { get; set; } = "";
}

public class ClientPermissions
{
    public string PermissionId { get; set; } = "";
    public string Code { get; set; } = "";
    public string? Description { get; set; }
}

public class ClientRolePermissions
{
    public string RoleId { get; set; } = "";
    public string PermissionId { get; set; } = "";
}

public class ClientStaffUsers
{
    public string StaffId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ClientStaffRoles
{
    public string StaffId { get; set; } = "";
    public string RoleId { get; set; } = "";
    public DateTime AssignedAt { get; set; }
}

public class ClientAuditLogs
{
    public string AuditId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string? ActorStaffId { get; set; }
    public string SystemSource { get; set; } = "";
    public string EntityName { get; set; } = "";
    public string EntityId { get; set; } = "";
    public string Action { get; set; } = "";
    public string? BeforeJson { get; set; }
    public string? AfterJson { get; set; }
    public string? IpAddress { get; set; }
    public DateTime OccurredAt { get; set; }
}

public class ClientLoyaltyTiers
{
    public string LoyaltyTierId { get; set; } = "";
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int RankOrder { get; set; }
    public decimal PointsMultiplier { get; set; }
}

public class ClientGuests
{
    public string GuestId { get; set; } = "";
    public string? LoyaltyTierId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool VipFlag { get; set; }
    public int LoyaltyPoints { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ClientGuestPreferences
{
    public string PreferenceId { get; set; } = "";
    public string GuestId { get; set; } = "";
    public string Category { get; set; } = "";
    public string PrefKey { get; set; } = "";
    public string PrefValue { get; set; } = "";
}

public class ClientCommunicationLogs
{
    public string CommId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string? GuestId { get; set; }
    public string? ReservationId { get; set; }
    public string Channel { get; set; } = "";
    public string? TemplateId { get; set; }
    public string Recipient { get; set; } = "";
    public string? Subject { get; set; }
    public string Status { get; set; } = "";
    public DateTime? SentAt { get; set; }
}

public class ClientSupportTickets
{
    public string TicketId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string? GuestId { get; set; }
    public string? ReporterStaffId { get; set; }
    public string? AssigneeStaffId { get; set; }
    public string? ReservationId { get; set; }
    public string? PosOrderId { get; set; }
    public string Category { get; set; } = "";
    public string Priority { get; set; } = "";
    public string Status { get; set; } = "";
    public string Subject { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

public class ClientDocumentTemplates
{
    public string TemplateId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string DocType { get; set; } = "";
    public string Code { get; set; } = "";
    public int Version { get; set; }
    public string BodyTemplate { get; set; } = "";
    public bool IsActive { get; set; }
}

public class ClientGeneratedDocuments
{
    public string DocumentId { get; set; } = "";
    public string TemplateId { get; set; } = "";
    public string? FolioId { get; set; }
    public string? PaymentId { get; set; }
    public string? ReservationId { get; set; }
    public string DocNumber { get; set; } = "";
    public string StorageUri { get; set; } = "";
    public DateTime IssuedAt { get; set; }
}

public class ClientRoomTypes
{
    public string RoomTypeId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int BaseOccupancy { get; set; }
    public int MaxOccupancy { get; set; }
    public decimal BaseRate { get; set; }
}

public class ClientRooms
{
    public string RoomId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string RoomTypeId { get; set; } = "";
    public string RoomNumber { get; set; } = "";
    public int? FloorNumber { get; set; }
    public string HousekeepingStatus { get; set; } = "";
    public string OccupancyStatus { get; set; } = "";
    public bool IsActive { get; set; }
}

public class ClientRoomStatusHistory
{
    public string RoomStatusHistoryId { get; set; } = "";
    public string RoomId { get; set; } = "";
    public string? ChangedByStaffId { get; set; }
    public string HousekeepingStatus { get; set; } = "";
    public string OccupancyStatus { get; set; } = "";
    public string? Reason { get; set; }
    public DateTime ChangedAt { get; set; }
}

public class ClientRatePeriods
{
    public string RatePeriodId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string Name { get; set; } = "";
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string SeasonType { get; set; } = "";
}

public class ClientDynamicPricingRules
{
    public string PricingRuleId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string? RoomTypeId { get; set; }
    public string? RatePeriodId { get; set; }
    public decimal? OccupancyThresholdPct { get; set; }
    public string AdjustmentType { get; set; } = "";
    public decimal AdjustmentValue { get; set; }
    public int Priority { get; set; }
    public bool IsActive { get; set; }
}

public class ClientPromotions
{
    public string PromotionId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string PromoCode { get; set; } = "";
    public string DiscountType { get; set; } = "";
    public decimal DiscountValue { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
}

public class ClientBookingRestrictions
{
    public string RestrictionId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string? RoomTypeId { get; set; }
    public string? RatePeriodId { get; set; }
    public DateOnly TargetDate { get; set; }
    public int? MinLos { get; set; }
    public int? MaxLos { get; set; }
    public bool ClosedToArrival { get; set; }
    public bool ClosedToDeparture { get; set; }
    public bool StopSell { get; set; }
}

public class ClientBookingChannels
{
    public string ChannelId { get; set; } = "";
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string ChannelType { get; set; } = "";
    public decimal CommissionPct { get; set; }
}

public class ClientGroupBookings
{
    public string GroupBookingId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string GroupName { get; set; } = "";
    public string? ContactGuestId { get; set; }
    public string? MasterFolioId { get; set; }
    public DateOnly ArrivalDate { get; set; }
    public DateOnly DepartureDate { get; set; }
    public string Status { get; set; } = "";
}

public class ClientReservations
{
    public string ReservationId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string ChannelId { get; set; } = "";
    public string? GroupBookingId { get; set; }
    public string PrimaryGuestId { get; set; } = "";
    public string? PromotionId { get; set; }
    public string ConfirmationCode { get; set; } = "";
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public int Adults { get; set; }
    public int Children { get; set; }
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class ClientReservationRooms
{
    public string ReservationRoomId { get; set; } = "";
    public string ReservationId { get; set; } = "";
    public string RoomTypeId { get; set; } = "";
    public string? RoomId { get; set; }
    public decimal NightlyRate { get; set; }
    public DateTime? ActualCheckInAt { get; set; }
    public DateTime? ActualCheckOutAt { get; set; }
}

public class ClientReservationGuests
{
    public string ReservationId { get; set; } = "";
    public string GuestId { get; set; } = "";
    public bool IsPrimary { get; set; }
}

public class ClientExtraChargesCatalog
{
    public string ExtraChargeId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public string ChargeCategory { get; set; } = "";
}

public class ClientReservationExtraCharges
{
    public string ResExtraChargeId { get; set; } = "";
    public string ReservationId { get; set; } = "";
    public string ExtraChargeId { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class ClientHousekeepingTasks
{
    public string TaskId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string RoomId { get; set; } = "";
    public string? ReservationRoomId { get; set; }
    public string? AssignedStaffId { get; set; }
    public string TaskType { get; set; } = "";
    public string Status { get; set; } = "";
    public DateOnly ScheduledFor { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class ClientParkingSpaces
{
    public string ParkingSpaceId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string ZoneCode { get; set; } = "";
    public string SpaceNumber { get; set; } = "";
    public string SpaceType { get; set; } = "";
    public decimal HourlyRate { get; set; }
}

public class ClientParkingPasses
{
    public string ParkingPassId { get; set; } = "";
    public string ParkingSpaceId { get; set; } = "";
    public string? ReservationId { get; set; }
    public string? GuestId { get; set; }
    public string VehiclePlate { get; set; } = "";
    public string PassType { get; set; } = "";
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public string Status { get; set; } = "";
}

public class ClientSpaServices
{
    public string SpaServiceId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int DurationMin { get; set; }
    public decimal BasePrice { get; set; }
}

public class ClientTherapists
{
    public string TherapistId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string StaffId { get; set; } = "";
    public string? LicenseNo { get; set; }
    public string? Specialty { get; set; }
    public bool IsActive { get; set; }
}

public class ClientSpaBookings
{
    public string SpaBookingId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string SpaServiceId { get; set; } = "";
    public string? TherapistId { get; set; }
    public string GuestId { get; set; } = "";
    public string? ReservationId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public string Status { get; set; } = "";
    public decimal QuotedPrice { get; set; }
}

public class ClientDiningAreas
{
    public string DiningAreaId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string Name { get; set; } = "";
    public string AreaType { get; set; } = "";
}

public class ClientDiningTables
{
    public string DiningTableId { get; set; } = "";
    public string DiningAreaId { get; set; } = "";
    public string TableCode { get; set; } = "";
    public int SeatCapacity { get; set; }
    public string Status { get; set; } = "";
}

public class ClientMenuCategories
{
    public string MenuCategoryId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string? ParentCategoryId { get; set; }
    public string Name { get; set; } = "";
    public int SortOrder { get; set; }
}

public class ClientMenuItems
{
    public string MenuItemId { get; set; } = "";
    public string MenuCategoryId { get; set; } = "";
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}

public class ClientMenuModifiers
{
    public string ModifierId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal PriceDelta { get; set; }
}

public class ClientMenuItemModifiers
{
    public string MenuItemId { get; set; } = "";
    public string ModifierId { get; set; } = "";
    public bool IsRequired { get; set; }
}

public class ClientSuppliers
{
    public string SupplierId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ContactEmail { get; set; }
    public string? PaymentTerms { get; set; }
    public bool IsActive { get; set; }
}

public class ClientInventoryItems
{
    public string InventoryItemId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Uom { get; set; } = "";
    public decimal ReorderLevel { get; set; }
    public decimal CurrentQty { get; set; }
}

public class ClientRecipeBom
{
    public string BomId { get; set; } = "";
    public string MenuItemId { get; set; } = "";
    public string InventoryItemId { get; set; } = "";
    public decimal QtyRequired { get; set; }
    public decimal WasteFactorPct { get; set; }
}

public class ClientPurchaseOrders
{
    public string PoId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string SupplierId { get; set; } = "";
    public string PoNumber { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime OrderedAt { get; set; }
}

public class ClientPurchaseOrderLines
{
    public string PoLineId { get; set; } = "";
    public string PoId { get; set; } = "";
    public string InventoryItemId { get; set; } = "";
    public decimal OrderedQty { get; set; }
    public decimal UnitCost { get; set; }
}

public class ClientReceivingRecords
{
    public string ReceivingId { get; set; } = "";
    public string PoId { get; set; } = "";
    public string ReceivedByStaffId { get; set; } = "";
    public string ReceiptNumber { get; set; } = "";
    public DateTime ReceivedAt { get; set; }
}

public class ClientStockMovements
{
    public string MovementId { get; set; } = "";
    public string InventoryItemId { get; set; } = "";
    public string? ReceivingId { get; set; }
    public string? PosOrderId { get; set; }
    public string? ActorStaffId { get; set; }
    public string MovementType { get; set; } = "";
    public decimal QtyDelta { get; set; }
    public string? Reason { get; set; }
    public DateTime OccurredAt { get; set; }
}

public class ClientPosOrders
{
    public string PosOrderId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string OrderType { get; set; } = "";
    public string Status { get; set; } = "";
    public string? GuestId { get; set; }
    public string? ReservationId { get; set; }
    public string ServerStaffId { get; set; } = "";
    public DateTime OpenedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
}

public class ClientPosOrderTableAssignments
{
    public string PosOrderId { get; set; } = "";
    public string DiningTableId { get; set; } = "";
    public DateTime AssignedAt { get; set; }
}

public class ClientPosOrderItems
{
    public string PosOrderItemId { get; set; } = "";
    public string PosOrderId { get; set; } = "";
    public string MenuItemId { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Notes { get; set; }
}

public class ClientPosOrderItemModifiers
{
    public string PosOrderItemId { get; set; } = "";
    public string ModifierId { get; set; } = "";
    public decimal PriceDelta { get; set; }
}

public class ClientFolios
{
    public string FolioId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public string FolioType { get; set; } = "";
    public string? ReservationId { get; set; }
    public string? GuestId { get; set; }
    public string Status { get; set; } = "";
    public DateTime OpenedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
}

public class ClientFolioLineItems
{
    public string LineItemId { get; set; } = "";
    public string FolioId { get; set; } = "";
    public string SourceDomain { get; set; } = "";
    public string SourceRefId { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal NetAmount { get; set; }
    public DateTime PostedAt { get; set; }
}

public class ClientFolioLineTaxBreakdowns
{
    public string TaxBreakdownId { get; set; } = "";
    public string LineItemId { get; set; } = "";
    public string TaxCode { get; set; } = "";
    public decimal TaxRatePct { get; set; }
    public decimal TaxAmount { get; set; }
}

public class ClientPayments
{
    public string PaymentId { get; set; } = "";
    public string FolioId { get; set; } = "";
    public string? ProcessedByStaffId { get; set; }
    public string PaymentMethod { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal Amount { get; set; }
    public string? ProviderAuthRef { get; set; }
    public DateTime ProcessedAt { get; set; }
}

public class ClientRefunds
{
    public string RefundId { get; set; } = "";
    public string PaymentId { get; set; } = "";
    public string ApprovedByStaffId { get; set; } = "";
    public decimal Amount { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime RefundedAt { get; set; }
}

public class ClientNightAudits
{
    public string NightAuditId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public DateOnly AuditBusinessDate { get; set; }
    public string RunByStaffId { get; set; } = "";
    public string Status { get; set; } = "";
    public int RoomsSold { get; set; }
    public decimal Adr { get; set; }
    public decimal Revpar { get; set; }
    public decimal TotalRoomRevenue { get; set; }
    public decimal TotalPosRevenue { get; set; }
    public decimal TotalSpaRevenue { get; set; }
    public decimal TotalParkingRevenue { get; set; }
    public decimal TotalPaymentsCollected { get; set; }
    public decimal VarianceAmount { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class ClientDailyRevenueSnapshots
{
    public string SnapshotId { get; set; } = "";
    public string NightAuditId { get; set; } = "";
    public string PropertyId { get; set; } = "";
    public DateOnly BusinessDate { get; set; }
    public string SourceDomain { get; set; } = "";
    public string? ChannelId { get; set; }
    public decimal GrossRevenue { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal TaxTotal { get; set; }
    public decimal NetRevenue { get; set; }
}

public class ClientSchemaDb(DbContextOptions<ClientSchemaDb> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) => Configure(modelBuilder);
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClientProperties>(entity =>
        {
            entity.ToTable("properties");
            entity.HasKey(x => x.PropertyId);
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Timezone).HasColumnName("timezone").HasMaxLength(64).IsRequired();
            entity.Property(x => x.CurrencyCode).HasColumnName("currency_code").HasMaxLength(3).IsRequired();
            entity.Property(x => x.TaxRegNo).HasColumnName("tax_reg_no").HasMaxLength(60);
            entity.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)").IsRequired();
        });
        modelBuilder.Entity<ClientRoles>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(x => x.RoleId);
            entity.Property(x => x.RoleId).HasColumnName("role_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36);
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(40).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(x => x.Scope).HasColumnName("scope").HasMaxLength(20).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientPermissions>(entity =>
        {
            entity.ToTable("permissions");
            entity.HasKey(x => x.PermissionId);
            entity.Property(x => x.PermissionId).HasColumnName("permission_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(80).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Description).HasColumnName("description").HasMaxLength(255);
        });
        modelBuilder.Entity<ClientRolePermissions>(entity =>
        {
            entity.ToTable("role_permissions");
            entity.HasKey(x => new { x.RoleId, x.PermissionId });
            entity.Property(x => x.RoleId).HasColumnName("role_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PermissionId).HasColumnName("permission_id").HasMaxLength(36).IsRequired();
            entity.HasOne<ClientRoles>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientPermissions>().WithMany().HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientStaffUsers>(entity =>
        {
            entity.ToTable("staff_users");
            entity.HasKey(x => x.StaffId);
            entity.Property(x => x.StaffId).HasColumnName("staff_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Username).HasColumnName("username").HasMaxLength(80).IsRequired();
            entity.HasIndex(x => x.Username).IsUnique();
            entity.Property(x => x.Email).HasColumnName("email").HasMaxLength(160).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();
            entity.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.LastLoginAt).HasColumnName("last_login_at").HasColumnType("datetime(6)");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientStaffRoles>(entity =>
        {
            entity.ToTable("staff_roles");
            entity.HasKey(x => new { x.StaffId, x.RoleId });
            entity.Property(x => x.StaffId).HasColumnName("staff_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.RoleId).HasColumnName("role_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.AssignedAt).HasColumnName("assigned_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.StaffId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientRoles>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientAuditLogs>(entity =>
        {
            entity.ToTable("audit_logs");
            entity.HasKey(x => x.AuditId);
            entity.Property(x => x.AuditId).HasColumnName("audit_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ActorStaffId).HasColumnName("actor_staff_id").HasMaxLength(36);
            entity.Property(x => x.SystemSource).HasColumnName("system_source").HasMaxLength(10).IsRequired();
            entity.Property(x => x.EntityName).HasColumnName("entity_name").HasMaxLength(80).IsRequired();
            entity.Property(x => x.EntityId).HasColumnName("entity_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Action).HasColumnName("action").HasMaxLength(40).IsRequired();
            entity.Property(x => x.BeforeJson).HasColumnName("before_json").HasColumnType("longtext");
            entity.Property(x => x.AfterJson).HasColumnName("after_json").HasColumnType("longtext");
            entity.Property(x => x.IpAddress).HasColumnName("ip_address").HasMaxLength(45);
            entity.Property(x => x.OccurredAt).HasColumnName("occurred_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.ActorStaffId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientLoyaltyTiers>(entity =>
        {
            entity.ToTable("loyalty_tiers");
            entity.HasKey(x => x.LoyaltyTierId);
            entity.Property(x => x.LoyaltyTierId).HasColumnName("loyalty_tier_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
            entity.Property(x => x.RankOrder).HasColumnName("rank_order").IsRequired();
            entity.Property(x => x.PointsMultiplier).HasColumnName("points_multiplier").HasPrecision(5, 2).IsRequired();
        });
        modelBuilder.Entity<ClientGuests>(entity =>
        {
            entity.ToTable("guests");
            entity.HasKey(x => x.GuestId);
            entity.Property(x => x.GuestId).HasColumnName("guest_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.LoyaltyTierId).HasColumnName("loyalty_tier_id").HasMaxLength(36);
            entity.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
            entity.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
            entity.Property(x => x.Email).HasColumnName("email").HasMaxLength(160);
            entity.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(40);
            entity.Property(x => x.VipFlag).HasColumnName("vip_flag").IsRequired();
            entity.Property(x => x.LoyaltyPoints).HasColumnName("loyalty_points").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientLoyaltyTiers>().WithMany().HasForeignKey(x => x.LoyaltyTierId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientGuestPreferences>(entity =>
        {
            entity.ToTable("guest_preferences");
            entity.HasKey(x => x.PreferenceId);
            entity.Property(x => x.PreferenceId).HasColumnName("preference_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.GuestId).HasColumnName("guest_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Category).HasColumnName("category").HasMaxLength(40).IsRequired();
            entity.Property(x => x.PrefKey).HasColumnName("pref_key").HasMaxLength(80).IsRequired();
            entity.Property(x => x.PrefValue).HasColumnName("pref_value").HasMaxLength(255).IsRequired();
            entity.HasOne<ClientGuests>().WithMany().HasForeignKey(x => x.GuestId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientCommunicationLogs>(entity =>
        {
            entity.ToTable("communication_logs");
            entity.HasKey(x => x.CommId);
            entity.Property(x => x.CommId).HasColumnName("comm_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.GuestId).HasColumnName("guest_id").HasMaxLength(36);
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36);
            entity.Property(x => x.Channel).HasColumnName("channel").HasMaxLength(20).IsRequired();
            entity.Property(x => x.TemplateId).HasColumnName("template_id").HasMaxLength(36);
            entity.Property(x => x.Recipient).HasColumnName("recipient").HasMaxLength(160).IsRequired();
            entity.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(255);
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.SentAt).HasColumnName("sent_at").HasColumnType("datetime(6)");
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientGuests>().WithMany().HasForeignKey(x => x.GuestId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientReservations>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientDocumentTemplates>().WithMany().HasForeignKey(x => x.TemplateId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientSupportTickets>(entity =>
        {
            entity.ToTable("support_tickets");
            entity.HasKey(x => x.TicketId);
            entity.Property(x => x.TicketId).HasColumnName("ticket_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.GuestId).HasColumnName("guest_id").HasMaxLength(36);
            entity.Property(x => x.ReporterStaffId).HasColumnName("reporter_staff_id").HasMaxLength(36);
            entity.Property(x => x.AssigneeStaffId).HasColumnName("assignee_staff_id").HasMaxLength(36);
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36);
            entity.Property(x => x.PosOrderId).HasColumnName("pos_order_id").HasMaxLength(36);
            entity.Property(x => x.Category).HasColumnName("category").HasMaxLength(40).IsRequired();
            entity.Property(x => x.Priority).HasColumnName("priority").HasMaxLength(15).IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(200).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)").IsRequired();
            entity.Property(x => x.ResolvedAt).HasColumnName("resolved_at").HasColumnType("datetime(6)");
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientGuests>().WithMany().HasForeignKey(x => x.GuestId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.ReporterStaffId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.AssigneeStaffId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientReservations>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientPosOrders>().WithMany().HasForeignKey(x => x.PosOrderId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientDocumentTemplates>(entity =>
        {
            entity.ToTable("document_templates");
            entity.HasKey(x => x.TemplateId);
            entity.Property(x => x.TemplateId).HasColumnName("template_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.DocType).HasColumnName("doc_type").HasMaxLength(30).IsRequired();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(60).IsRequired();
            entity.Property(x => x.Version).HasColumnName("version").IsRequired();
            entity.Property(x => x.BodyTemplate).HasColumnName("body_template").IsRequired();
            entity.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientGeneratedDocuments>(entity =>
        {
            entity.ToTable("generated_documents");
            entity.HasKey(x => x.DocumentId);
            entity.Property(x => x.DocumentId).HasColumnName("document_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.TemplateId).HasColumnName("template_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.FolioId).HasColumnName("folio_id").HasMaxLength(36);
            entity.Property(x => x.PaymentId).HasColumnName("payment_id").HasMaxLength(36);
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36);
            entity.Property(x => x.DocNumber).HasColumnName("doc_number").HasMaxLength(80).IsRequired();
            entity.HasIndex(x => x.DocNumber).IsUnique();
            entity.Property(x => x.StorageUri).HasColumnName("storage_uri").HasMaxLength(500).IsRequired();
            entity.Property(x => x.IssuedAt).HasColumnName("issued_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientDocumentTemplates>().WithMany().HasForeignKey(x => x.TemplateId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientFolios>().WithMany().HasForeignKey(x => x.FolioId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientPayments>().WithMany().HasForeignKey(x => x.PaymentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientReservations>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientRoomTypes>(entity =>
        {
            entity.ToTable("room_types");
            entity.HasKey(x => x.RoomTypeId);
            entity.Property(x => x.RoomTypeId).HasColumnName("room_type_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
            entity.Property(x => x.BaseOccupancy).HasColumnName("base_occupancy").IsRequired();
            entity.Property(x => x.MaxOccupancy).HasColumnName("max_occupancy").IsRequired();
            entity.Property(x => x.BaseRate).HasColumnName("base_rate").HasPrecision(12, 2).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientRooms>(entity =>
        {
            entity.ToTable("rooms");
            entity.HasKey(x => x.RoomId);
            entity.Property(x => x.RoomId).HasColumnName("room_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.RoomTypeId).HasColumnName("room_type_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.RoomNumber).HasColumnName("room_number").HasMaxLength(20).IsRequired();
            entity.Property(x => x.FloorNumber).HasColumnName("floor_number");
            entity.Property(x => x.HousekeepingStatus).HasColumnName("housekeeping_status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.OccupancyStatus).HasColumnName("occupancy_status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientRoomTypes>().WithMany().HasForeignKey(x => x.RoomTypeId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientRoomStatusHistory>(entity =>
        {
            entity.ToTable("room_status_history");
            entity.HasKey(x => x.RoomStatusHistoryId);
            entity.Property(x => x.RoomStatusHistoryId).HasColumnName("room_status_history_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.RoomId).HasColumnName("room_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ChangedByStaffId).HasColumnName("changed_by_staff_id").HasMaxLength(36);
            entity.Property(x => x.HousekeepingStatus).HasColumnName("housekeeping_status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.OccupancyStatus).HasColumnName("occupancy_status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(255);
            entity.Property(x => x.ChangedAt).HasColumnName("changed_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientRooms>().WithMany().HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.ChangedByStaffId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientRatePeriods>(entity =>
        {
            entity.ToTable("rate_periods");
            entity.HasKey(x => x.RatePeriodId);
            entity.Property(x => x.RatePeriodId).HasColumnName("rate_period_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(x => x.StartDate).HasColumnName("start_date").IsRequired();
            entity.Property(x => x.EndDate).HasColumnName("end_date").IsRequired();
            entity.Property(x => x.SeasonType).HasColumnName("season_type").HasMaxLength(20).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientDynamicPricingRules>(entity =>
        {
            entity.ToTable("dynamic_pricing_rules");
            entity.HasKey(x => x.PricingRuleId);
            entity.Property(x => x.PricingRuleId).HasColumnName("pricing_rule_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.RoomTypeId).HasColumnName("room_type_id").HasMaxLength(36);
            entity.Property(x => x.RatePeriodId).HasColumnName("rate_period_id").HasMaxLength(36);
            entity.Property(x => x.OccupancyThresholdPct).HasColumnName("occupancy_threshold_pct").HasPrecision(5, 2);
            entity.Property(x => x.AdjustmentType).HasColumnName("adjustment_type").HasMaxLength(15).IsRequired();
            entity.Property(x => x.AdjustmentValue).HasColumnName("adjustment_value").HasPrecision(10, 2).IsRequired();
            entity.Property(x => x.Priority).HasColumnName("priority").IsRequired();
            entity.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientRoomTypes>().WithMany().HasForeignKey(x => x.RoomTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientRatePeriods>().WithMany().HasForeignKey(x => x.RatePeriodId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientPromotions>(entity =>
        {
            entity.ToTable("promotions");
            entity.HasKey(x => x.PromotionId);
            entity.Property(x => x.PromotionId).HasColumnName("promotion_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PromoCode).HasColumnName("promo_code").HasMaxLength(40).IsRequired();
            entity.HasIndex(x => x.PromoCode).IsUnique();
            entity.Property(x => x.DiscountType).HasColumnName("discount_type").HasMaxLength(15).IsRequired();
            entity.Property(x => x.DiscountValue).HasColumnName("discount_value").HasPrecision(10, 2).IsRequired();
            entity.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            entity.Property(x => x.ValidTo).HasColumnName("valid_to").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientBookingRestrictions>(entity =>
        {
            entity.ToTable("booking_restrictions");
            entity.HasKey(x => x.RestrictionId);
            entity.Property(x => x.RestrictionId).HasColumnName("restriction_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.RoomTypeId).HasColumnName("room_type_id").HasMaxLength(36);
            entity.Property(x => x.RatePeriodId).HasColumnName("rate_period_id").HasMaxLength(36);
            entity.Property(x => x.TargetDate).HasColumnName("target_date").IsRequired();
            entity.Property(x => x.MinLos).HasColumnName("min_los");
            entity.Property(x => x.MaxLos).HasColumnName("max_los");
            entity.Property(x => x.ClosedToArrival).HasColumnName("closed_to_arrival").IsRequired();
            entity.Property(x => x.ClosedToDeparture).HasColumnName("closed_to_departure").IsRequired();
            entity.Property(x => x.StopSell).HasColumnName("stop_sell").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientRoomTypes>().WithMany().HasForeignKey(x => x.RoomTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientRatePeriods>().WithMany().HasForeignKey(x => x.RatePeriodId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientBookingChannels>(entity =>
        {
            entity.ToTable("booking_channels");
            entity.HasKey(x => x.ChannelId);
            entity.Property(x => x.ChannelId).HasColumnName("channel_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(x => x.ChannelType).HasColumnName("channel_type").HasMaxLength(20).IsRequired();
            entity.Property(x => x.CommissionPct).HasColumnName("commission_pct").HasPrecision(5, 2).IsRequired();
        });
        modelBuilder.Entity<ClientGroupBookings>(entity =>
        {
            entity.ToTable("group_bookings");
            entity.HasKey(x => x.GroupBookingId);
            entity.Property(x => x.GroupBookingId).HasColumnName("group_booking_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.GroupName).HasColumnName("group_name").HasMaxLength(160).IsRequired();
            entity.Property(x => x.ContactGuestId).HasColumnName("contact_guest_id").HasMaxLength(36);
            entity.Property(x => x.MasterFolioId).HasColumnName("master_folio_id").HasMaxLength(36);
            entity.HasIndex(x => x.MasterFolioId).IsUnique();
            entity.Property(x => x.ArrivalDate).HasColumnName("arrival_date").IsRequired();
            entity.Property(x => x.DepartureDate).HasColumnName("departure_date").IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientGuests>().WithMany().HasForeignKey(x => x.ContactGuestId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientFolios>().WithMany().HasForeignKey(x => x.MasterFolioId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientReservations>(entity =>
        {
            entity.ToTable("reservations");
            entity.HasKey(x => x.ReservationId);
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ChannelId).HasColumnName("channel_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.GroupBookingId).HasColumnName("group_booking_id").HasMaxLength(36);
            entity.Property(x => x.PrimaryGuestId).HasColumnName("primary_guest_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PromotionId).HasColumnName("promotion_id").HasMaxLength(36);
            entity.Property(x => x.ConfirmationCode).HasColumnName("confirmation_code").HasMaxLength(40).IsRequired();
            entity.HasIndex(x => x.ConfirmationCode).IsUnique();
            entity.Property(x => x.CheckInDate).HasColumnName("check_in_date").IsRequired();
            entity.Property(x => x.CheckOutDate).HasColumnName("check_out_date").IsRequired();
            entity.Property(x => x.Adults).HasColumnName("adults").IsRequired();
            entity.Property(x => x.Children).HasColumnName("children").IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientBookingChannels>().WithMany().HasForeignKey(x => x.ChannelId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientGroupBookings>().WithMany().HasForeignKey(x => x.GroupBookingId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientGuests>().WithMany().HasForeignKey(x => x.PrimaryGuestId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientPromotions>().WithMany().HasForeignKey(x => x.PromotionId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientReservationRooms>(entity =>
        {
            entity.ToTable("reservation_rooms");
            entity.HasKey(x => x.ReservationRoomId);
            entity.Property(x => x.ReservationRoomId).HasColumnName("reservation_room_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.RoomTypeId).HasColumnName("room_type_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.RoomId).HasColumnName("room_id").HasMaxLength(36);
            entity.Property(x => x.NightlyRate).HasColumnName("nightly_rate").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.ActualCheckInAt).HasColumnName("actual_check_in_at").HasColumnType("datetime(6)");
            entity.Property(x => x.ActualCheckOutAt).HasColumnName("actual_check_out_at").HasColumnType("datetime(6)");
            entity.HasOne<ClientReservations>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientRoomTypes>().WithMany().HasForeignKey(x => x.RoomTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientRooms>().WithMany().HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientReservationGuests>(entity =>
        {
            entity.ToTable("reservation_guests");
            entity.HasKey(x => new { x.ReservationId, x.GuestId });
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.GuestId).HasColumnName("guest_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.IsPrimary).HasColumnName("is_primary").IsRequired();
            entity.HasOne<ClientReservations>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientGuests>().WithMany().HasForeignKey(x => x.GuestId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientExtraChargesCatalog>(entity =>
        {
            entity.ToTable("extra_charges_catalog");
            entity.HasKey(x => x.ExtraChargeId);
            entity.Property(x => x.ExtraChargeId).HasColumnName("extra_charge_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
            entity.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.ChargeCategory).HasColumnName("charge_category").HasMaxLength(30).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientReservationExtraCharges>(entity =>
        {
            entity.ToTable("reservation_extra_charges");
            entity.HasKey(x => x.ResExtraChargeId);
            entity.Property(x => x.ResExtraChargeId).HasColumnName("res_extra_charge_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ExtraChargeId).HasColumnName("extra_charge_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
            entity.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(12, 2).IsRequired();
            entity.HasOne<ClientReservations>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientExtraChargesCatalog>().WithMany().HasForeignKey(x => x.ExtraChargeId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientHousekeepingTasks>(entity =>
        {
            entity.ToTable("housekeeping_tasks");
            entity.HasKey(x => x.TaskId);
            entity.Property(x => x.TaskId).HasColumnName("task_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.RoomId).HasColumnName("room_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ReservationRoomId).HasColumnName("reservation_room_id").HasMaxLength(36);
            entity.Property(x => x.AssignedStaffId).HasColumnName("assigned_staff_id").HasMaxLength(36);
            entity.Property(x => x.TaskType).HasColumnName("task_type").HasMaxLength(20).IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.ScheduledFor).HasColumnName("scheduled_for").IsRequired();
            entity.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("datetime(6)");
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientRooms>().WithMany().HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientReservationRooms>().WithMany().HasForeignKey(x => x.ReservationRoomId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.AssignedStaffId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientParkingSpaces>(entity =>
        {
            entity.ToTable("parking_spaces");
            entity.HasKey(x => x.ParkingSpaceId);
            entity.Property(x => x.ParkingSpaceId).HasColumnName("parking_space_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ZoneCode).HasColumnName("zone_code").HasMaxLength(20).IsRequired();
            entity.Property(x => x.SpaceNumber).HasColumnName("space_number").HasMaxLength(20).IsRequired();
            entity.Property(x => x.SpaceType).HasColumnName("space_type").HasMaxLength(20).IsRequired();
            entity.Property(x => x.HourlyRate).HasColumnName("hourly_rate").HasPrecision(10, 2).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientParkingPasses>(entity =>
        {
            entity.ToTable("parking_passes");
            entity.HasKey(x => x.ParkingPassId);
            entity.Property(x => x.ParkingPassId).HasColumnName("parking_pass_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ParkingSpaceId).HasColumnName("parking_space_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36);
            entity.Property(x => x.GuestId).HasColumnName("guest_id").HasMaxLength(36);
            entity.Property(x => x.VehiclePlate).HasColumnName("vehicle_plate").HasMaxLength(25).IsRequired();
            entity.Property(x => x.PassType).HasColumnName("pass_type").HasMaxLength(20).IsRequired();
            entity.Property(x => x.ValidFrom).HasColumnName("valid_from").HasColumnType("datetime(6)").IsRequired();
            entity.Property(x => x.ValidTo).HasColumnName("valid_to").HasColumnType("datetime(6)").IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.HasOne<ClientParkingSpaces>().WithMany().HasForeignKey(x => x.ParkingSpaceId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientReservations>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientGuests>().WithMany().HasForeignKey(x => x.GuestId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientSpaServices>(entity =>
        {
            entity.ToTable("spa_services");
            entity.HasKey(x => x.SpaServiceId);
            entity.Property(x => x.SpaServiceId).HasColumnName("spa_service_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(140).IsRequired();
            entity.Property(x => x.DurationMin).HasColumnName("duration_min").IsRequired();
            entity.Property(x => x.BasePrice).HasColumnName("base_price").HasPrecision(12, 2).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientTherapists>(entity =>
        {
            entity.ToTable("therapists");
            entity.HasKey(x => x.TherapistId);
            entity.Property(x => x.TherapistId).HasColumnName("therapist_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.StaffId).HasColumnName("staff_id").HasMaxLength(36).IsRequired();
            entity.HasIndex(x => x.StaffId).IsUnique();
            entity.Property(x => x.LicenseNo).HasColumnName("license_no").HasMaxLength(60);
            entity.Property(x => x.Specialty).HasColumnName("specialty").HasMaxLength(120);
            entity.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.StaffId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientSpaBookings>(entity =>
        {
            entity.ToTable("spa_bookings");
            entity.HasKey(x => x.SpaBookingId);
            entity.Property(x => x.SpaBookingId).HasColumnName("spa_booking_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.SpaServiceId).HasColumnName("spa_service_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.TherapistId).HasColumnName("therapist_id").HasMaxLength(36);
            entity.Property(x => x.GuestId).HasColumnName("guest_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36);
            entity.Property(x => x.StartAt).HasColumnName("start_at").HasColumnType("datetime(6)").IsRequired();
            entity.Property(x => x.EndAt).HasColumnName("end_at").HasColumnType("datetime(6)").IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.QuotedPrice).HasColumnName("quoted_price").HasPrecision(12, 2).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientSpaServices>().WithMany().HasForeignKey(x => x.SpaServiceId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientTherapists>().WithMany().HasForeignKey(x => x.TherapistId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientGuests>().WithMany().HasForeignKey(x => x.GuestId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientReservations>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientDiningAreas>(entity =>
        {
            entity.ToTable("dining_areas");
            entity.HasKey(x => x.DiningAreaId);
            entity.Property(x => x.DiningAreaId).HasColumnName("dining_area_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(x => x.AreaType).HasColumnName("area_type").HasMaxLength(20).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientDiningTables>(entity =>
        {
            entity.ToTable("dining_tables");
            entity.HasKey(x => x.DiningTableId);
            entity.Property(x => x.DiningTableId).HasColumnName("dining_table_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.DiningAreaId).HasColumnName("dining_area_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.TableCode).HasColumnName("table_code").HasMaxLength(20).IsRequired();
            entity.Property(x => x.SeatCapacity).HasColumnName("seat_capacity").IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.HasOne<ClientDiningAreas>().WithMany().HasForeignKey(x => x.DiningAreaId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientMenuCategories>(entity =>
        {
            entity.ToTable("menu_categories");
            entity.HasKey(x => x.MenuCategoryId);
            entity.Property(x => x.MenuCategoryId).HasColumnName("menu_category_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ParentCategoryId).HasColumnName("parent_category_id").HasMaxLength(36);
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(x => x.SortOrder).HasColumnName("sort_order").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientMenuCategories>().WithMany().HasForeignKey(x => x.ParentCategoryId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientMenuItems>(entity =>
        {
            entity.ToTable("menu_items");
            entity.HasKey(x => x.MenuItemId);
            entity.Property(x => x.MenuItemId).HasColumnName("menu_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.MenuCategoryId).HasColumnName("menu_category_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Sku).HasColumnName("sku").HasMaxLength(40).IsRequired();
            entity.HasIndex(x => x.Sku).IsUnique();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Price).HasColumnName("price").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            entity.HasOne<ClientMenuCategories>().WithMany().HasForeignKey(x => x.MenuCategoryId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientMenuModifiers>(entity =>
        {
            entity.ToTable("menu_modifiers");
            entity.HasKey(x => x.ModifierId);
            entity.Property(x => x.ModifierId).HasColumnName("modifier_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(x => x.PriceDelta).HasColumnName("price_delta").HasPrecision(12, 2).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientMenuItemModifiers>(entity =>
        {
            entity.ToTable("menu_item_modifiers");
            entity.HasKey(x => new { x.MenuItemId, x.ModifierId });
            entity.Property(x => x.MenuItemId).HasColumnName("menu_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ModifierId).HasColumnName("modifier_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.IsRequired).HasColumnName("is_required").IsRequired();
            entity.HasOne<ClientMenuItems>().WithMany().HasForeignKey(x => x.MenuItemId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientMenuModifiers>().WithMany().HasForeignKey(x => x.ModifierId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientSuppliers>(entity =>
        {
            entity.ToTable("suppliers");
            entity.HasKey(x => x.SupplierId);
            entity.Property(x => x.SupplierId).HasColumnName("supplier_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(160).IsRequired();
            entity.Property(x => x.ContactEmail).HasColumnName("contact_email").HasMaxLength(160);
            entity.Property(x => x.PaymentTerms).HasColumnName("payment_terms").HasMaxLength(60);
            entity.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientInventoryItems>(entity =>
        {
            entity.ToTable("inventory_items");
            entity.HasKey(x => x.InventoryItemId);
            entity.Property(x => x.InventoryItemId).HasColumnName("inventory_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Sku).HasColumnName("sku").HasMaxLength(50).IsRequired();
            entity.HasIndex(x => x.Sku).IsUnique();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(160).IsRequired();
            entity.Property(x => x.Uom).HasColumnName("uom").HasMaxLength(20).IsRequired();
            entity.Property(x => x.ReorderLevel).HasColumnName("reorder_level").HasPrecision(12, 3).IsRequired();
            entity.Property(x => x.CurrentQty).HasColumnName("current_qty").HasPrecision(12, 3).IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientRecipeBom>(entity =>
        {
            entity.ToTable("recipe_bom");
            entity.HasKey(x => x.BomId);
            entity.Property(x => x.BomId).HasColumnName("bom_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.MenuItemId).HasColumnName("menu_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.InventoryItemId).HasColumnName("inventory_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.QtyRequired).HasColumnName("qty_required").HasPrecision(12, 4).IsRequired();
            entity.Property(x => x.WasteFactorPct).HasColumnName("waste_factor_pct").HasPrecision(5, 2).IsRequired();
            entity.HasOne<ClientMenuItems>().WithMany().HasForeignKey(x => x.MenuItemId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientInventoryItems>().WithMany().HasForeignKey(x => x.InventoryItemId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientPurchaseOrders>(entity =>
        {
            entity.ToTable("purchase_orders");
            entity.HasKey(x => x.PoId);
            entity.Property(x => x.PoId).HasColumnName("po_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.SupplierId).HasColumnName("supplier_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PoNumber).HasColumnName("po_number").HasMaxLength(50).IsRequired();
            entity.HasIndex(x => x.PoNumber).IsUnique();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.OrderedAt).HasColumnName("ordered_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientSuppliers>().WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientPurchaseOrderLines>(entity =>
        {
            entity.ToTable("purchase_order_lines");
            entity.HasKey(x => x.PoLineId);
            entity.Property(x => x.PoLineId).HasColumnName("po_line_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PoId).HasColumnName("po_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.InventoryItemId).HasColumnName("inventory_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.OrderedQty).HasColumnName("ordered_qty").HasPrecision(12, 3).IsRequired();
            entity.Property(x => x.UnitCost).HasColumnName("unit_cost").HasPrecision(12, 4).IsRequired();
            entity.HasOne<ClientPurchaseOrders>().WithMany().HasForeignKey(x => x.PoId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientInventoryItems>().WithMany().HasForeignKey(x => x.InventoryItemId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientReceivingRecords>(entity =>
        {
            entity.ToTable("receiving_records");
            entity.HasKey(x => x.ReceivingId);
            entity.Property(x => x.ReceivingId).HasColumnName("receiving_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PoId).HasColumnName("po_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ReceivedByStaffId).HasColumnName("received_by_staff_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ReceiptNumber).HasColumnName("receipt_number").HasMaxLength(50).IsRequired();
            entity.HasIndex(x => x.ReceiptNumber).IsUnique();
            entity.Property(x => x.ReceivedAt).HasColumnName("received_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientPurchaseOrders>().WithMany().HasForeignKey(x => x.PoId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.ReceivedByStaffId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientStockMovements>(entity =>
        {
            entity.ToTable("stock_movements");
            entity.HasKey(x => x.MovementId);
            entity.Property(x => x.MovementId).HasColumnName("movement_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.InventoryItemId).HasColumnName("inventory_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ReceivingId).HasColumnName("receiving_id").HasMaxLength(36);
            entity.Property(x => x.PosOrderId).HasColumnName("pos_order_id").HasMaxLength(36);
            entity.Property(x => x.ActorStaffId).HasColumnName("actor_staff_id").HasMaxLength(36);
            entity.Property(x => x.MovementType).HasColumnName("movement_type").HasMaxLength(20).IsRequired();
            entity.Property(x => x.QtyDelta).HasColumnName("qty_delta").HasPrecision(12, 3).IsRequired();
            entity.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(255);
            entity.Property(x => x.OccurredAt).HasColumnName("occurred_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientInventoryItems>().WithMany().HasForeignKey(x => x.InventoryItemId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientReceivingRecords>().WithMany().HasForeignKey(x => x.ReceivingId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientPosOrders>().WithMany().HasForeignKey(x => x.PosOrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.ActorStaffId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientPosOrders>(entity =>
        {
            entity.ToTable("pos_orders");
            entity.HasKey(x => x.PosOrderId);
            entity.Property(x => x.PosOrderId).HasColumnName("pos_order_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.OrderType).HasColumnName("order_type").HasMaxLength(20).IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.GuestId).HasColumnName("guest_id").HasMaxLength(36);
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36);
            entity.Property(x => x.ServerStaffId).HasColumnName("server_staff_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.OpenedAt).HasColumnName("opened_at").HasColumnType("datetime(6)").IsRequired();
            entity.Property(x => x.ClosedAt).HasColumnName("closed_at").HasColumnType("datetime(6)");
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientGuests>().WithMany().HasForeignKey(x => x.GuestId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientReservations>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.ServerStaffId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientPosOrderTableAssignments>(entity =>
        {
            entity.ToTable("pos_order_table_assignments");
            entity.HasKey(x => new { x.PosOrderId, x.DiningTableId });
            entity.Property(x => x.PosOrderId).HasColumnName("pos_order_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.DiningTableId).HasColumnName("dining_table_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.AssignedAt).HasColumnName("assigned_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientPosOrders>().WithMany().HasForeignKey(x => x.PosOrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientDiningTables>().WithMany().HasForeignKey(x => x.DiningTableId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientPosOrderItems>(entity =>
        {
            entity.ToTable("pos_order_items");
            entity.HasKey(x => x.PosOrderItemId);
            entity.Property(x => x.PosOrderItemId).HasColumnName("pos_order_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PosOrderId).HasColumnName("pos_order_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.MenuItemId).HasColumnName("menu_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
            entity.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(255);
            entity.HasOne<ClientPosOrders>().WithMany().HasForeignKey(x => x.PosOrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientMenuItems>().WithMany().HasForeignKey(x => x.MenuItemId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientPosOrderItemModifiers>(entity =>
        {
            entity.ToTable("pos_order_item_modifiers");
            entity.HasKey(x => new { x.PosOrderItemId, x.ModifierId });
            entity.Property(x => x.PosOrderItemId).HasColumnName("pos_order_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ModifierId).HasColumnName("modifier_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PriceDelta).HasColumnName("price_delta").HasPrecision(12, 2).IsRequired();
            entity.HasOne<ClientPosOrderItems>().WithMany().HasForeignKey(x => x.PosOrderItemId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientMenuModifiers>().WithMany().HasForeignKey(x => x.ModifierId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientFolios>(entity =>
        {
            entity.ToTable("folios");
            entity.HasKey(x => x.FolioId);
            entity.Property(x => x.FolioId).HasColumnName("folio_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.FolioType).HasColumnName("folio_type").HasMaxLength(20).IsRequired();
            entity.Property(x => x.ReservationId).HasColumnName("reservation_id").HasMaxLength(36);
            entity.Property(x => x.GuestId).HasColumnName("guest_id").HasMaxLength(36);
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.OpenedAt).HasColumnName("opened_at").HasColumnType("datetime(6)").IsRequired();
            entity.Property(x => x.ClosedAt).HasColumnName("closed_at").HasColumnType("datetime(6)");
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientReservations>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientGuests>().WithMany().HasForeignKey(x => x.GuestId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientFolioLineItems>(entity =>
        {
            entity.ToTable("folio_line_items");
            entity.HasKey(x => x.LineItemId);
            entity.Property(x => x.LineItemId).HasColumnName("line_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.FolioId).HasColumnName("folio_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.SourceDomain).HasColumnName("source_domain").HasMaxLength(20).IsRequired();
            entity.Property(x => x.SourceRefId).HasColumnName("source_ref_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasMaxLength(255).IsRequired();
            entity.Property(x => x.Quantity).HasColumnName("quantity").HasPrecision(10, 2).IsRequired();
            entity.Property(x => x.GrossAmount).HasColumnName("gross_amount").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.DiscountAmount).HasColumnName("discount_amount").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.TaxAmount).HasColumnName("tax_amount").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.NetAmount).HasColumnName("net_amount").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.PostedAt).HasColumnName("posted_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientFolios>().WithMany().HasForeignKey(x => x.FolioId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientFolioLineTaxBreakdowns>(entity =>
        {
            entity.ToTable("folio_line_tax_breakdowns");
            entity.HasKey(x => x.TaxBreakdownId);
            entity.Property(x => x.TaxBreakdownId).HasColumnName("tax_breakdown_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.LineItemId).HasColumnName("line_item_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.TaxCode).HasColumnName("tax_code").HasMaxLength(30).IsRequired();
            entity.Property(x => x.TaxRatePct).HasColumnName("tax_rate_pct").HasPrecision(6, 3).IsRequired();
            entity.Property(x => x.TaxAmount).HasColumnName("tax_amount").HasPrecision(12, 2).IsRequired();
            entity.HasOne<ClientFolioLineItems>().WithMany().HasForeignKey(x => x.LineItemId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientPayments>(entity =>
        {
            entity.ToTable("payments");
            entity.HasKey(x => x.PaymentId);
            entity.Property(x => x.PaymentId).HasColumnName("payment_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.FolioId).HasColumnName("folio_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ProcessedByStaffId).HasColumnName("processed_by_staff_id").HasMaxLength(36);
            entity.Property(x => x.PaymentMethod).HasColumnName("payment_method").HasMaxLength(20).IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.ProviderAuthRef).HasColumnName("provider_auth_ref").HasMaxLength(120);
            entity.Property(x => x.ProcessedAt).HasColumnName("processed_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientFolios>().WithMany().HasForeignKey(x => x.FolioId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.ProcessedByStaffId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientRefunds>(entity =>
        {
            entity.ToTable("refunds");
            entity.HasKey(x => x.RefundId);
            entity.Property(x => x.RefundId).HasColumnName("refund_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PaymentId).HasColumnName("payment_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.ApprovedByStaffId).HasColumnName("approved_by_staff_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.Reason).HasColumnName("reason").HasMaxLength(255).IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.RefundedAt).HasColumnName("refunded_at").HasColumnType("datetime(6)").IsRequired();
            entity.HasOne<ClientPayments>().WithMany().HasForeignKey(x => x.PaymentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.ApprovedByStaffId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientNightAudits>(entity =>
        {
            entity.ToTable("night_audits");
            entity.HasKey(x => x.NightAuditId);
            entity.Property(x => x.NightAuditId).HasColumnName("night_audit_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.AuditBusinessDate).HasColumnName("audit_business_date").IsRequired();
            entity.Property(x => x.RunByStaffId).HasColumnName("run_by_staff_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.RoomsSold).HasColumnName("rooms_sold").IsRequired();
            entity.Property(x => x.Adr).HasColumnName("adr").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.Revpar).HasColumnName("revpar").HasPrecision(12, 2).IsRequired();
            entity.Property(x => x.TotalRoomRevenue).HasColumnName("total_room_revenue").HasPrecision(14, 2).IsRequired();
            entity.Property(x => x.TotalPosRevenue).HasColumnName("total_pos_revenue").HasPrecision(14, 2).IsRequired();
            entity.Property(x => x.TotalSpaRevenue).HasColumnName("total_spa_revenue").HasPrecision(14, 2).IsRequired();
            entity.Property(x => x.TotalParkingRevenue).HasColumnName("total_parking_revenue").HasPrecision(14, 2).IsRequired();
            entity.Property(x => x.TotalPaymentsCollected).HasColumnName("total_payments_collected").HasPrecision(14, 2).IsRequired();
            entity.Property(x => x.VarianceAmount).HasColumnName("variance_amount").HasPrecision(14, 2).IsRequired();
            entity.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("datetime(6)");
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientStaffUsers>().WithMany().HasForeignKey(x => x.RunByStaffId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClientDailyRevenueSnapshots>(entity =>
        {
            entity.ToTable("daily_revenue_snapshots");
            entity.HasKey(x => x.SnapshotId);
            entity.Property(x => x.SnapshotId).HasColumnName("snapshot_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.NightAuditId).HasColumnName("night_audit_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.PropertyId).HasColumnName("property_id").HasMaxLength(36).IsRequired();
            entity.Property(x => x.BusinessDate).HasColumnName("business_date").IsRequired();
            entity.Property(x => x.SourceDomain).HasColumnName("source_domain").HasMaxLength(20).IsRequired();
            entity.Property(x => x.ChannelId).HasColumnName("channel_id").HasMaxLength(36);
            entity.Property(x => x.GrossRevenue).HasColumnName("gross_revenue").HasPrecision(14, 2).IsRequired();
            entity.Property(x => x.DiscountTotal).HasColumnName("discount_total").HasPrecision(14, 2).IsRequired();
            entity.Property(x => x.TaxTotal).HasColumnName("tax_total").HasPrecision(14, 2).IsRequired();
            entity.Property(x => x.NetRevenue).HasColumnName("net_revenue").HasPrecision(14, 2).IsRequired();
            entity.HasOne<ClientNightAudits>().WithMany().HasForeignKey(x => x.NightAuditId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientProperties>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ClientBookingChannels>().WithMany().HasForeignKey(x => x.ChannelId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
