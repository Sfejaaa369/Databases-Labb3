using System;
using System.Collections.Generic;

namespace Labb3.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<CourseRegistration> CourseRegistrations { get; set; } = new List<CourseRegistration>();

    public virtual ICollection<GradeRecord> GradeRecords { get; set; } = new List<GradeRecord>();
}
