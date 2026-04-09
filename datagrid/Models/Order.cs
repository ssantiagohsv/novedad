using System;
using System.ComponentModel.DataAnnotations;

namespace datagrid.Models
{
    public class Order
    {
        public int ID { get; set; }

        [Display(Name = "Invoice Number")]
        public int OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public int SaleAmount { get; set; }
        public string Terms { get; set; }
        public int TotalAmount { get; set; }

        [Display(Name = "State")]
        public string CustomerStoreState { get; set; }

        [Display(Name = "City")]
        public string CustomerStoreCity { get; set; }
        public string Employee { get; set; }

        public string Info { get; set; }
    }
}