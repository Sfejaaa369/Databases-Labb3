using System;
using System.Collections.Generic;

namespace Labb3.Models;

public partial class Department
{
    public int DepartmentId { get; set; }

    public string Department1 { get; set; } = null!;

    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
