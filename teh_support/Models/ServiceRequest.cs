using System;
using System.Collections.Generic;
using teh_support.Models;

namespace teh_support;

public partial class ServiceRequest
{
    public int Id { get; set; }

    public string RequestNumber { get; set; } = null!;

    public int UserId { get; set; }

    public int? DeviceId { get; set; }

    public int ServiceTypeId { get; set; }

    public int StatusId { get; set; }

    public int PriorityId { get; set; }

    public string Subject { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? DesiredCompletionDate { get; set; }

    public string? AttachmentFilename { get; set; }

    public bool? IsOtherIssue { get; set; }

    public string? OtherIssueText { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual UserDevice? Device { get; set; }

    public virtual Priority Priority { get; set; } = null!;

    public virtual ICollection<RequestAssignment> RequestAssignments { get; set; } = new List<RequestAssignment>();

    public virtual ICollection<RequestComment> RequestComments { get; set; } = new List<RequestComment>();

    public virtual ICollection<RequestStatusHistory> RequestStatusHistories { get; set; } = new List<RequestStatusHistory>();

    public virtual ServiceType ServiceType { get; set; } = null!;

    public virtual RequestStatus Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
