using System;
using System.Collections.Generic;

namespace Labb3.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public string Grade1 { get; set; } = null!;

    public virtual ICollection<GradeRecord> GradeRecords { get; set; } = new List<GradeRecord>();
}
