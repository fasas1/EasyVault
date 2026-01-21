using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyVault.Domain.Enums
{
    public enum TransactionType
    {
        Transfer = 0,      
        Deposit = 1,       
        Withdrawal = 2,    
        BillPayment = 3
    }
}
