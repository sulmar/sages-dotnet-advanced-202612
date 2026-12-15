using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub;

public class UnsafeBudget
{
    private decimal _balance;
    public UnsafeBudget(decimal initialBalance) => _balance = initialBalance;
    public decimal Balance => _balance;

    public bool TryReserve(decimal amount)
    {
        var currentBalance = _balance; 

        if (currentBalance < amount)
        {            
            return false;
        }

        Thread.Sleep(TimeSpan.FromSeconds(1)); // symulacja opóźnienia w przetwarzaniu

        _balance = currentBalance - amount;

        return true;

    }

}
