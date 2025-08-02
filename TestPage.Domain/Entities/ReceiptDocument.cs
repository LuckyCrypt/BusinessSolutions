using System.ComponentModel.DataAnnotations;


namespace TestPage.Domain.Entities
{
    public class ReceiptDocument : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Number { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public List<ReceiptResource> Resources { get; set; } = new();
    }
}
