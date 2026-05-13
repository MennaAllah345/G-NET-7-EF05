using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_EF05
{
    public class Transaction
    {
        public int Id { get; set; }

        public string TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        public decimal Amount { get; set; }

        public string TransactionType { get; set; }

        public string Note { get; set; }

        // FK
        public int AccountId { get; set; }

        // Navigation
        public Account Account { get; set; }
    }
}
