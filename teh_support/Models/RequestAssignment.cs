using System;
using System.Collections.Generic;

namespace teh_support;

public partial class RequestAssignment
{
    public int Id { get; set; }

    public int RequestId { get; set; }

    public int EngineerId { get; set; }

    public DateTime? AssignedAt { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? FinishedAt { get; set; }

    public string? AssignmentNote { get; set; }

    public bool? IsCurrent { get; set; }

    public virtual User Engineer { get; set; } = null!;

    public virtual ServiceRequest Request { get; set; } = null!;
}
