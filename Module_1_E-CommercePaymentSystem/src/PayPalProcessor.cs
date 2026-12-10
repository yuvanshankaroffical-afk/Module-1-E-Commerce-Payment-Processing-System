using System;
using System.Collections.Generic;
using System.Text;

namespace Module_1_E_CommercePaymentSystem.src
{
    public class PayPalProcessor : IPaymentProcessor
    {
        private decimal Amount;
        private string PayPalEmail;

        public PayPalProcessor(decimal amount, string email)
        {
            Amount = amount;
            PayPalEmail = email;
        }

        public void ProcessPayment()
        {
            Console.WriteLine("\nValidating PayPal Details...");

            if (string.IsNullOrWhiteSpace(PayPalEmail) ||
                !PayPalEmail.Contains("@") ||
                !PayPalEmail.Contains("."))
            {
                Console.WriteLine("Invalid PayPal Email!");
                return;
            }

            Console.WriteLine("PayPal Email: " + PayPalEmail);
            Console.WriteLine("Checking PayPal Account...");
            Console.WriteLine("Verifying PayPal Login...");
            Console.WriteLine("PayPal Payment Successful!");
        }

        public void PrintReceipt()
        {
            Console.WriteLine("\n----- PayPal Receipt -----");
            Console.WriteLine("Amount Paid: ₹" + Amount);
            Console.WriteLine("Payment Method: PayPal");
        }
    }
}