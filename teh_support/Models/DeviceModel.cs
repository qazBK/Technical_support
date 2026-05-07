using System;
using System.Collections.Generic;

namespace teh_support.Models;

public partial class DeviceModel
{
    public int Id { get; set; }

    public string ModelName { get; set; } = null!;

    public string Manufacturer { get; set; } = null!;

    public int DeviceTypeId { get; set; }

    public virtual DeviceType DeviceType { get; set; } = null!;

    public virtual ICollection<UserDevice> UserDevices { get; set; } = new List<UserDevice>();
}
