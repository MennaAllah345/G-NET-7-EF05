using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_EF05
{
    public class Branch
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        // Navigation
        public Manager Manager { get; set; }

        public ICollection<Account> Accounts { get; set; }
    }
}