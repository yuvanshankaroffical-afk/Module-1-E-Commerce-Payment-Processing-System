using Module_1_E_CommercePaymentSystem.src;
using System;
using System.Collections.Generic;

namespace Module_1_E_CommercePaymentSystem {

    class Program
    {
        static void Main(string[] args)
        {
            IPaymentProcessor payment = null;

            Console.WriteLine("===== E-Commerce Payment System =====");

            Console.Write("Enter Payment Amount: ₹");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount)
                || amount <= 0)
            {
                Console.WriteLine("Invalid payment amount!");
                return;
            }

            Console.WriteLine("\nSelect Payment Method:");
            Console.WriteLine("1. Credit Card");
            Console.WriteLine("2. PayPal");

            Console.Write("\nEnter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid payment option!");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- Credit Card Details ---");

                    Console.Write("Enter Card Holder Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter 16-digit Demo Card Number: ");
                    string cardNumber = Console.ReadLine();

                    Console.Write("Enter Expiry Date (MM/YY): ");
                    string expiry = Console.ReadLine();

                    payment = new CreditCardProcessor(
                        amount, name, cardNumber, expiry);

                    break;

                case 2:
                    Console.WriteLine("\n--- PayPal Details ---");

                    Console.Write("Enter PayPal Email: ");
                    string email = Console.ReadLine();

                    payment = new PayPalProcessor(amount, email);

                    break;

                default:
                    Console.WriteLine("Invalid Payment Option!");
                    return;
            }

            // Common payment processing
            payment.ProcessPayment();

            // Print receipt
            payment.PrintReceipt();

            Console.WriteLine("\nThank You For Shopping!");
        }
    }
}