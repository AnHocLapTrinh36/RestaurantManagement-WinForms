using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public  class Employee
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public string? Phone { get; set; }

        public string Role { get; set; } = null!;

        public decimal HourlyRate { get; set; }

        public string Password { get; set; } = null!;

        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
