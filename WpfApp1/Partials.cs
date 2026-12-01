using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    partial class Product
    {
        public string Image { get { return Photo.Length == 0 ? "\\Resources\\picture.png" : "\\Resources\\" + Photo; } }
        public string Category0 { get { return Sex ? "Мужское" : "Женское"; } }
        public decimal FinalPrice { get { return Decimal.Round(Price * (100 - Discount) / 100, 2); } }
        public bool DiscountNz { get { return Discount != 0; } }
        public bool DiscountGt15 { get { return Discount > 15; } }
        public bool NotAvailable { get { return Remains == 0; } }
    }
}
