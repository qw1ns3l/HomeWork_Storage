using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_Storage.Delegates;

public delegate void LowStockAlertHandler(string itemName, int currentQuantity);
