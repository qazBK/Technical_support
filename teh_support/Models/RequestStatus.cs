using System;
using System.Collections.Generic;

namespace teh_support;

public partial class RequestStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool? IsFinal { get; set; }

    public int? SortOrder { get; set; }

    public virtual ICollection<RequestStatusHistory> RequestStatusHistoryNewStatuses { get; set; } = new List<RequestStatusHistory>();

    public virtual ICollection<RequestStatusHistory> RequestStatusHistoryOldStatuses { get; set; } = new List<RequestStatusHistory>();

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
}
