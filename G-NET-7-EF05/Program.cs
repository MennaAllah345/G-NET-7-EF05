using G_NET_7_EF05;
using Microsoft.EntityFrameworkCore;

namespace BankSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using BankDbContext context = new BankDbContext();

            bool exit = false;

            while (!exit)
            {
                Console.Clear();

                Console.WriteLine("===== BANK MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Add New Customer");
                Console.WriteLine("2. Open New Account");
                Console.WriteLine("3. Update Account Status");
                Console.WriteLine("4. Remove Account From Customer");
                Console.WriteLine("5. List All Customers");
                Console.WriteLine("0. Exit");

                Console.Write("Choose Option: ");

                bool isParsed = int.TryParse(Console.ReadLine(), out int choice);

                if (!isParsed)
                {
                    Console.WriteLine("Invalid Input !");
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddCustomer(context);
                        break;

                    case 2:
                        OpenAccount(context);
                        break;

                    case 3:
                        UpdateAccountStatus(context);
                        break;

                    case 4:
                        RemoveAccount(context);
                        break;

                    case 5:
                        ListCustomers(context);
                        break;

                    case 0:
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid Choice !");
                        break;
                }

                Console.WriteLine("\nPress Any Key To Return...");
                Console.ReadKey();
            }
        }

        // =========================================

        static void AddCustomer(BankDbContext context)
        {
            Console.Write("Full Name: ");
            string name = Console.ReadLine();

            Console.Write("National ID: ");
            string nationalId = Console.ReadLine();

            Console.Write("Date Of Birth: ");
            DateTime dob = DateTime.Parse(Console.ReadLine());

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Phone: ");
            string phone = Console.ReadLine();

            Console.Write("Address: ");
            string address = Console.ReadLine();

            Console.Write("Customer Type (Individual/Business): ");
            string type = Console.ReadLine();

            Customer customer = new Customer()
            {
                FullName = name,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = type
            };

            context.Customers.Add(customer);

            context.SaveChanges();

            Console.WriteLine("Customer Added Successfully");
        }

        // =========================================

        static void OpenAccount(BankDbContext context)
        {
            Console.Write("Account Number: ");
            string accNumber = Console.ReadLine();

            Console.Write("Account Type: ");
            string accType = Console.ReadLine();

            Console.Write("Branch Id: ");
            int branchId = int.Parse(Console.ReadLine());

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            Console.Write("Ownership Type (Primary/CoHolder): ");
            string ownership = Console.ReadLine();

            Branch branch = context.Branches.FirstOrDefault(b => b.Id == branchId);

            Customer customer = context.Customers.FirstOrDefault(c => c.Id == customerId);

            if (branch == null)
            {
                Console.WriteLine("Branch Not Found !");
                return;
            }

            if (customer == null)
            {
                Console.WriteLine("Customer Not Found !");
                return;
            }

            Account account = new Account()
            {
                AccountNumber = accNumber,
                AccountType = accType,
                CurrentBalance = 0,
                OpeningDate = DateTime.Now,
                BranchId = branchId
            };

            context.Accounts.Add(account);

            context.SaveChanges();

            CustomerAccount customerAccount = new CustomerAccount()
            {
                CustomerId = customerId,
                AccountId = account.Id,
                OwnershipType = ownership,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = true
            };

            context.CustomerAccounts.Add(customerAccount);

            context.SaveChanges();

            Console.WriteLine("Account Created Successfully");
        }

        // =========================================

        static void UpdateAccountStatus(BankDbContext context)
        {
            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            Console.Write("Account Id: ");
            int accountId = int.Parse(Console.ReadLine());

            CustomerAccount customerAccount =
                context.CustomerAccounts
                .FirstOrDefault(ca =>
                    ca.CustomerId == customerId &&
                    ca.AccountId == accountId);

            if (customerAccount == null)
            {
                Console.WriteLine("Relationship Not Found !");
                return;
            }

            customerAccount.AccountStatus = !customerAccount.AccountStatus;

            context.SaveChanges();

            Console.WriteLine("Account Status Updated");
        }

        // =========================================

        static void RemoveAccount(BankDbContext context)
        {
            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            Console.Write("Account Id: ");
            int accountId = int.Parse(Console.ReadLine());

            CustomerAccount customerAccount =
                context.CustomerAccounts
                .FirstOrDefault(ca =>
                    ca.CustomerId == customerId &&
                    ca.AccountId == accountId);

            if (customerAccount == null)
            {
                Console.WriteLine("Relationship Not Found !");
                return;
            }

            context.CustomerAccounts.Remove(customerAccount);

            context.SaveChanges();

            Console.WriteLine("Account Removed From Customer");
        }

        // =========================================

        static void ListCustomers(BankDbContext context)
        {
            var customers = context.Customers
                .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                .ToList();

            foreach (var customer in customers)
            {
                Console.WriteLine("----------------------------------");

                Console.WriteLine($"Customer Id : {customer.Id}");
                Console.WriteLine($"Name        : {customer.FullName}");
                Console.WriteLine($"Email       : {customer.Email}");

                Console.WriteLine("Accounts:");

                foreach (var ca in customer.CustomerAccounts)
                {
                    Console.WriteLine($"   Account Number : {ca.Account.AccountNumber}");
                    Console.WriteLine($"   Type           : {ca.Account.AccountType}");
                    Console.WriteLine($"   Balance        : {ca.Account.CurrentBalance}");
                    Console.WriteLine($"   Status         : {ca.AccountStatus}");
                }
            }
        }
    }
}
