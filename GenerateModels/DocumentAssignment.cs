using System;
using System.Collections.Generic;

namespace TestProject.GenerateModels;

public partial class DocumentAssignment
{
    public int Id { get; set; }

    public int DocumentId { get; set; }

    public int AssignedTo { get; set; }

    public DateTime AssignedOn { get; set; }

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public int ModifiedBy { get; set; }

    public DateTime ModifedOn { get; set; }

    public virtual Document Document { get; set; } = null!;
}
