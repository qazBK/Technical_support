using System;
using System.Collections.Generic;

namespace teh_support;

public partial class WindowsVersion
{
    public int Id { get; set; }

    public string VersionName { get; set; } = null!;

    public string? VersionNumber { get; set; }

    public string? BuildNumber { get; set; }

    public bool? IsSupported { get; set; }

    public virtual ICollection<UserDevice> UserDevices { get; set; } = new List<UserDevice>();
}
