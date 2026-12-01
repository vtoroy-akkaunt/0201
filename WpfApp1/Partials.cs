using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    partial class Product
    {
        public string Image { get { return "\\Resources\\" + Photo; } }
        public string Category0 { get { return Sex ? "Мужское" : "Женское"; } }
        public int FinalPrice { get { return Price * (100 - Discount) / 100; } }
        public bool DiscountNz { get { return Discount != 0; } }
        public bool DiscountGt15 { get { return Discount > 15; } }
        public bool NotAvailable { get { return Remains == 0; } }
    }
}
