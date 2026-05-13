using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_EF05
{
    public class Manager
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime HireDate { get; set; }

        // FK
        public int BranchId { get; set; }

        // Navigation
        public Branch Branch { get; set; }
    }
}
