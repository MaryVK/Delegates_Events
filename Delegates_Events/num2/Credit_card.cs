using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates_Events.num2
{
    public delegate void CardEventHandler(string message);
    public class Credit_card
    {
        public event CardEventHandler OnDeposit;
        public event CardEventHandler Spend_Money;
        public event CardEventHandler CreditUse;
        public event CardEventHandler AmountReached;
        public event CardEventHandler PinChange;

        public string CardNum { get; private set; }
        public string Name { get; private set; }
        public DateTime CardDeadline { get; private set; }

        private int _PIN;
        public decimal CreditLimit { get; private set; }

        public decimal Balance { get; private set; }

        public Credit_card(string card_num, string name, DateTime cardDeadline, int pin, decimal credit_limit, decimal balance)
        {
            CardNum = card_num;
            Name = name;
            CardDeadline = cardDeadline;
            _PIN = pin;
            CreditLimit = credit_limit;
            Balance = balance;
        }


        public void Deposit(decimal amount)
        {
            Balance += amount;
            OnDeposit?.Invoke($"Пополнение счёта + {amount}. Баланс {Balance}");

            if (Balance >= 15000)
            {
                AmountReached?.Invoke($"Целевая сумма достигнута: ");
            }
        }

        public void spendMoney(decimal amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                Spend_Money?.Invoke($"Со счёта снято - {amount}. Баланс {Balance}");
            }
           else
            {
                decimal credit = amount - Balance;

                if (credit > CreditLimit)
                {
                    Spend_Money?.Invoke($"Недостаточно средств! Нужно {amount}, доступно с кредитом: {Balance + CreditLimit}");
                }

                CreditUse?.Invoke($"Начато использ-е кредитных денег: {credit}");
                Balance -= amount;

                Spend_Money?.Invoke($"Снято с кредитом: {amount}. Баланс: {Balance}");
            }
        }

        public void ChangePin(int newPin)
        {
            _PIN = newPin;
            PinChange?.Invoke($"PIN-код изменён !");
        }
    }
}
