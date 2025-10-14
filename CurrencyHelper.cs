using System;
using System.Collections.Generic;

namespace Utils
{
    public static class CurrencyHelper
    {
        // Retorna diccionario con conteo de billetes para el monto dado según las denominaciones (mayor a menor)
        public static Dictionary<decimal, int> GetBillBreakdown(decimal amount, decimal[] denominations)
        {
            var result = new Dictionary<decimal, int>();
            decimal remaining = Math.Round(amount, 2);
            foreach (var denom in denominations)
            {
                int count = (int)Math.Floor(remaining / denom);
                if (count > 0)
                {
                    result[denom] = count;
                    remaining -= count * denom;
                    remaining = Math.Round(remaining, 2);
                }
                else
                {
                    result[denom] = 0;
                }
            }
            // Si queda algo menor que la menor denominación (por ejemplo centavos), lo ignoramos
            return result;
        }

        public static string FormatQuetzales(decimal amount)
        {
            return $"Q{amount:0.00}";
        }
    }
}
