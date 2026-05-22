using System;
using System.Linq;
using System.Security.Principal;



namespace Console_Banking_Application_1
{
    internal class Program
    {
        
        static void Main(string[] args)
        {

            Welcome();

            Account account = new Account();

            string BankName = "BOC";
            string holdername = "Thivi";
            string accountnumber = "123456789";
            decimal accountbalance = 00.00m;
            Console.WriteLine($"BankName: {BankName}");
            Console.WriteLine($"holdername: {holdername}");
            Console.WriteLine($"accountnumber: {accountnumber}");
            Console.WriteLine($"current balance:{accountbalance}");


            Console.Write("Enter Your Bank Name: ");
            account.BankName = Console.ReadLine();
            Console.WriteLine(account.BankName);


            Console.Write("Enter your Name: ");
            account.Name = Console.ReadLine();
            Console.WriteLine("welcome" + account.Name);


            Console.Write("Enter Your Account Number: ");
            account.accountnumber = int.Parse(Console.ReadLine());
            Console.WriteLine(account.accountnumber);


            Console.Write("Enter Your opening balance: ");
            account.Balance = decimal.Parse(Console.ReadLine());
            Console.WriteLine(account.Balance);

            AccountDetails(account);


            bool running = true;
            while (running)
            {
                MainMenu();
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {

                    case 1:
                        Console.WriteLine("ViewAccount");
                        Console.WriteLine($"Account holdername         :Rs{account.Balance}");
                        Console.WriteLine("please enter any key");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine("CheckBalance");
                        Console.WriteLine($"AccountBalance            :Rs{account.Balance}");
                        Console.WriteLine("please enter any key");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 3:
                        account.Deposit();
                        break;

                    case 4:
                        account.Withdrawl();
                        break;


                    case 5:
                        account.transactions();
                        break;

                    case 6:

                        Console.Clear();
                        Console.WriteLine("Thankyou come agin!");
                        running = false;
                        Console.WriteLine("Thankyou Enter any key");
                        break;
                    default:
                        Console.WriteLine("Invaild");
                        Console.WriteLine("please enter any key");
                        Console.ReadKey();
                        Console.Clear();
                        break;





                }
            }
            Console.ReadKey();
        }

        static void Welcome()
        {
            Console.WriteLine("--------------------------");
            Console.WriteLine("         BOC BANK         ");
            Console.WriteLine("--------------------------");
            Console.WriteLine("==========================");
            Console.WriteLine("   Welcome to BOC BANK    ");
            Console.WriteLine("==========================");
        }


        public static void MainMenu()
        {
            Console.WriteLine("***********************");
            Console.WriteLine("      MainMenu         ");
            Console.WriteLine("***********************");
            Console.WriteLine();

            Console.WriteLine("1)ViewAccount \n2)CheackBalance \n3)Deposit \n4)Withdraw \n5)Transation\n6)Exit");


        }

        public static void AccountDetails(Account account)
        {
            Console.Clear();
            Console.WriteLine();
            Console.Clear();

        }


    }
    public class Account
    {
        public string BankName;
        public string Name;
        public decimal Balance;
        public int accountnumber;
        public decimal depositAmount;
        public decimal withdrawAmount;

        List<string> transactionHistory = new List<string>();

        public void Deposit()
        {
            Console.Clear();
            Console.WriteLine("Deposit Amount");
            decimal depositAmount = decimal.Parse(Console.ReadLine());
            if (depositAmount > 0)
            {
                decimal Balance = +depositAmount;
                Console.WriteLine("Deposit Successful!");
                transactionHistory.Add($"Deposit:{depositAmount}on {DateTime.Now}");
                Console.WriteLine($"updatebalance                 :Rs {Balance}");
            }

            else
            {
                Console.WriteLine("Invalid Ammount");
            }
            Console.Write("Enter any key");
            Console.ReadKey();
            Console.Clear();
        }





        public void Withdrawl()
        {
            Console.WriteLine("Withdrawl");
            Console.WriteLine("Enter Withdraw amount");
            decimal Withdraw = decimal.Parse(Console.ReadLine());
            if (Withdraw > 0 && withdrawAmount < Balance)
            {
                decimal Balance = +withdrawAmount;
                Console.WriteLine("withdraw Successful!");
                transactionHistory.Add($"Deposit:{withdrawAmount}on {DateTime.Now}");
                Console.WriteLine($"updatebalance                 :Rs {Balance}");
            }
            else
            {
                Console.WriteLine("you have't enough money");
            }

            Console.Write("Enter any key");
            Console.ReadKey();
            Console.Clear();

        }

    public void transactions()
        {
            Console.WriteLine("Transation History");
            Console.WriteLine();

            if (transactionHistory.Count == 0)
            {
                Console.WriteLine("No transation");
            }
            else
            {
                foreach (var item in transactionHistory)
                {
                    Console.WriteLine(item);
                }
            }

            Console.WriteLine();
            Console.WriteLine($"AccountBalance         :Rs{Balance}.00");
            Console.WriteLine("please enter any key");
            Console.ReadKey();
            Console.Clear();
        }
    }

}


