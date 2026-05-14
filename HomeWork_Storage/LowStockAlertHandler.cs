using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_Storage
{
    public delegate void LowStockAlertHandler(
        string itemName,
        int currentQuantity);
}
