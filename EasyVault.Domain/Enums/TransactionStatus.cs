using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyVault.Domain.Enums
{
        public enum TransactionStatus
        {
            Pending = 0,    
            Success = 1,    
            Failed = 2,     
            Reversed = 3    
        }
    }
