using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CoreBankingSystem.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }

        public int? FromAccount { get; set; }

        public int? ToAccount { get; set; }

        public decimal Amount { get; set; }

        public string TransactionType { get; set; }

        public DateTime TransactionDate { get; set; }
    }
}

    
