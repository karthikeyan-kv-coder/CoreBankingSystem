using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CoreBankingSystem.Models
{
    public class Account
    {
        public int AccountNumber { get; set; }

        public int CIFNumber { get; set; }

        public int BranchId { get; set; }

        public string AccountType { get; set; }

        public decimal Balance { get; set; }

        public decimal MinimumBalance { get; set; }

        public string Status { get; set; }

        public DateTime OpenDate { get; set; }
    }
}
