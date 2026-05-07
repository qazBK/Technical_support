using System;
using System.Collections.Generic;
using teh_support.Models;

namespace teh_support;

public partial class UserDevice
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int? DeviceModelId { get; set; }

    public int? WindowsVersionId { get; set; }

    public string DeviceName { get; set; } = null!;

    public string? SerialNumber { get; set; }

    public string? InventoryNumber { get; set; }

    public string? Location { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public DateOnly? WarrantyUntil { get; set; }

    public DateTime? LastUpdated { get; set; }

    public virtual DeviceModel? DeviceModel { get; set; }

    public virtual ICollection<DeviceProperty> DeviceProperties { get; set; } = new List<DeviceProperty>();

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    public virtual User User { get; set; } = null!;

    public virtual WindowsVersion? WindowsVersion { get; set; }
}
