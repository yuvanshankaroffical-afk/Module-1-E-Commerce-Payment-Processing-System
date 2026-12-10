using System;
using System.Collections.Generic;
using System.Text;

namespace Module_1_E_CommercePaymentSystem.src
{
    public interface IPaymentProcessor
    {
        void ProcessPayment();
        void PrintReceipt();


    }
}
