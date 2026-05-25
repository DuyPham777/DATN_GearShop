using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteLaptopphukien.Models
{
    [Table("ProductVariantConfig")]
    public class MProductVariantConfig
    {
        [Key]
        public int ID { get; set; }
        public int ProductID { get; set; }
        public string Attr1Label { get; set; }
        public bool Attr1HasColor { get; set; }
        public string Attr2Label { get; set; }
    }

    [Table("ProductVariant")]
    public class MProductVariant
    {
        [Key]
        public int ID { get; set; }
        public int ProductID { get; set; }
        public string Attr1Value { get; set; }
        public string Attr1Color { get; set; }
        public string Attr2Value { get; set; }
        public double Price { get; set; }
        public double ProPrice { get; set; }
        public int Quantity { get; set; }
        public string Image { get; set; }
        public int Status { get; set; }
    }
}