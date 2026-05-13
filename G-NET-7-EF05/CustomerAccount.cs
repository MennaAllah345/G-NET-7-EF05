using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_EF05
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }

        public int AccountId { get; set; }

        public string OwnershipType { get; set; }

        public DateTime OwnershipStartDate { get; set; }

        public bool AccountStatus { get; set; }

        // Navigation
        public Customer Customer { get; set; }

        public Account Account { get; set; }
    }
}
