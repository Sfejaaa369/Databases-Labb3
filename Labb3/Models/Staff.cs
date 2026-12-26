using System;
using System.Collections.Generic;

namespace Labb3.Models;

public partial class Staff
{
    public int StaffId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int RoleId { get; set; }

    public DateOnly? HiringDate { get; set; }

    public decimal? MonthlySalary { get; set; }

    public int? DepartmentId { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual Department? Department { get; set; }

    public virtual ICollection<GradeRecord> GradeRecords { get; set; } = new List<GradeRecord>();

    public virtual Role Role { get; set; } = null!;
}
