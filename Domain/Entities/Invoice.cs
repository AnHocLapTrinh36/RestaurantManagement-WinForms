using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Invoice
    {
        public int Id { get; set; }

        public int TableId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime CreatedDate { get; set; }

        public decimal TotalAmount { get; set; }

        public int Status { get; set; }

        public virtual Employee Employee { get; set; } = null!;
        //  ICollection  Đây là collection navigation property trong Entity Framework.

        //Nó cho phép 1 đối tượng Invoice tham chiếu tới nhiều đối tượng InvoiceDetail liên quan.

        //EF dùng property này để ánh xạ quan hệ 1-nhiều giữa Invoice và InvoiceDetail.
        public virtual ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();

        public virtual DiningTable Table { get; set; } = null!;
    }
}
