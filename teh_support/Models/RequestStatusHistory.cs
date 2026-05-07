using System;
using System.Collections.Generic;

namespace teh_support;

public partial class RequestStatusHistory
{
    public int Id { get; set; }

    public int RequestId { get; set; }

    public int? OldStatusId { get; set; }

    public int NewStatusId { get; set; }

    public int ChangedBy { get; set; }

    public DateTime? ChangedAt { get; set; }

    public string? ChangeReason { get; set; }

    public virtual User ChangedByNavigation { get; set; } = null!;

    public virtual RequestStatus NewStatus { get; set; } = null!;

    public virtual RequestStatus? OldStatus { get; set; }

    public virtual ServiceRequest Request { get; set; } = null!;
}
