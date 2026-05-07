using System;
using System.Collections.Generic;

namespace teh_support;

public partial class RequestComment
{
    public int Id { get; set; }

    public int RequestId { get; set; }

    public int UserId { get; set; }

    public string CommentText { get; set; } = null!;

    public bool? IsInternal { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ServiceRequest Request { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
