using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace G_NET_7_EF05
{
    public class Account
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; }

        public decimal CurrentBalance { get; set; }

        public string AccountType { get; set; }

        public DateTime OpeningDate { get; set; }

        // FK
        public int BranchId { get; set; }

        // Navigation
        public Branch Branch { get; set; }

        public ICollection<Transaction> Transactions { get; set; }

        public ICollection<CustomerAccount> CustomerAccounts { get; set; }
    }
}
