using System;
using System.Collections.Generic;

namespace teh_support;

public partial class VCurrentAssignment
{
    public int? RequestId { get; set; }

    public string? RequestNumber { get; set; }

    public int? EngineerId { get; set; }

    public string? EngineerName { get; set; }

    public DateTime? AssignedAt { get; set; }

    public DateTime? StartedAt { get; set; }
}
