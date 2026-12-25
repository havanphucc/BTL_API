using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Invoice
    {
        public string InvoiceID { get; set; } = string.Empty;
        public string MemberID { get; set; } = string.Empty;
        public string MemberShipID { get; set; } = string.Empty;
        public decimal OriginalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status_INV { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }

    public class CreateInvoiceDto
    {
        public string MemberID { get; set; } = string.Empty;
        public string MemberShipID { get; set; } = string.Empty;
        public decimal OriginalAmount { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
    }


    public class CancelInvoiceDto
    {
        public string? Reason { get; set; }
    }
}
