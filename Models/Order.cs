using Azure;
using Azure.Data.Tables;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace ABCRetailers.Models
{
    public class Order : ITableEntity
    {
        public string PartitionKey { get; set; } = "Order";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        [Display(Name = "Order ID")]
        public string OrderId => RowKey;
        [Required]
        [Display(Name = "Customer")]
        public string CustomerId { get; set; } = string.Empty;

        [Display(Name = "Username")]  // Remove [Required]
        public string Username { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Product")]
        public string ProductId { get; set; } = string.Empty;
        [Display(Name = "Product Name")]  // Remove [Required]
        public string ProductName { get; set; } = string.Empty;
        [Required]
        [Display(Name = "Order Date")]
        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; } = DateTime.Today;
        [Required]
        [Display(Name = "Quantity")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be atleast 1")]
        public int Quantity { get; set; }
        // Store as double for Azure Table Storage compatibility
        private double _unitPrice;
        private double _totalPrice;
        [Display(Name = "Unit Price")]
        [DataType(DataType.Currency)]
        public decimal UnitPrice
        {
            get => (decimal)_unitPrice;
            set => _unitPrice = (double)value;
        }
        [Display(Name = "Total Price")]
        [DataType(DataType.Currency)]
        public decimal TotalPrice
        {
            get => (decimal)_totalPrice;
            set => _totalPrice = (double)value;
        }
        // These properties are what actually get stored in Azure Table Storage
        public double UnitPriceStorage
        {
            get => _unitPrice;
            set => _unitPrice = value;
        }
        public double TotalPriceStorage
        {
            get => _totalPrice;
            set => _totalPrice = value;
        }
        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; } = "Submitted";
    }
}