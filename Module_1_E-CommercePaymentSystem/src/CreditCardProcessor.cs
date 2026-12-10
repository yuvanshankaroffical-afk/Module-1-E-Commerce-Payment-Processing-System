using System;
using System.Collections.Generic;
using System.Text;

namespace Module_1_E_CommercePaymentSystem.src
{
    public class CreditCardProcessor : IPaymentProcessor
    {
        private decimal Amount;
        private string CardHolderName;
        private string CardNumber;
        private string ExpiryDate;

        public CreditCardProcessor(
            decimal amount,
            string name,
            string cardNumber,
            string expiryDate)
        {
            Amount = amount;
            CardHolderName = name;
            CardNumber = cardNumber;
            ExpiryDate = expiryDate;
        }

        public void ProcessPayment()
        {
            Console.WriteLine("\nValidating Credit Card Details...");

            if (string.IsNullOrWhiteSpace(CardHolderName) ||
                CardNumber.Length != 16 ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    CardNumber, @"^\d{16}$") ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    ExpiryDate, @"^(0[1-9]|1[0-2])/\d{2}$"))
            {
                Console.WriteLine("Invalid Credit Card Details!");
                return;
            }

            Console.WriteLine("Card Holder: " + CardHolderName);
            Console.WriteLine("Card Number: **** **** **** " +
                CardNumber.Substring(12));

            Console.WriteLine("Authorizing Credit Card...");
            Console.WriteLine("Credit Card Payment Successful!");
        }

        public void PrintReceipt()
        {
            Console.WriteLine("\n----- Credit Card Receipt -----");
            Console.WriteLine("Amount Paid: ₹" + Amount);
            Console.WriteLine("Payment Method: Credit Card");
        }
    }
}