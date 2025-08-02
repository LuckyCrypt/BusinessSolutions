using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPage.Domain.Entities
{
    public class ReceiptResource : BaseEntity
    {
        public int ResourceId { get; set; }
        public Resource Resource { get; set; }
        public int UnitId { get; set; }
        public Unit Unit { get; set; }
        public decimal Quantity { get; set; }
        public int ReceiptDocumentId { get; set; }
        public ReceiptDocument ReceiptDocument { get; set; }
    }
}
