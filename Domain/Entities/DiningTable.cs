using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public  class DiningTable
    {
        public int Id { get; set; }

        public string TableName { get; set; } = null!;

        public bool IsActive { get; set; }

        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
