using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public  class Attendance
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public DateOnly WorkDate { get; set; }

        public double HoursWorked { get; set; }

        public virtual Employee Employee { get; set; } = null!;
    }
}
