using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TestProject.Data.Entity;

public partial class Document
{
    public int Id { get; set; }

    public string DocumentNo { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public string FromOrganization { get; set; } = null!;

    public string ToOrganization { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? ModifiedBy { get; set; }

    public virtual ICollection<DocumentAssignment> DocumentAssignments { get; set; } = new List<DocumentAssignment>();
}
