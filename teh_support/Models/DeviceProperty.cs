using System;
using System.Collections.Generic;

namespace teh_support.Models;

public partial class DeviceProperty
{
    public int Id { get; set; }

    public int DeviceId { get; set; }

    public string PropertyName { get; set; } = null!;

    public string PropertyValue { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual UserDevice Device { get; set; } = null!;
}
