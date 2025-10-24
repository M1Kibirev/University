using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    /// <summary>
    /// Класс генератора заявок
    /// </summary>
    public class Generator
    {
        private Dictionary<RequestName, double> mRequestFrequency;

        private Dictionary<RequestName, int> mRequestAverageDuration;

        public Generator(List<double> frequencyValues, List<int> averageDurationValues)
        {
            mRequestFrequency = new()
            {
                { RequestName.CashWithdrawal, frequencyValues[0] },             // 19
                { RequestName.CardTopUp, frequencyValues[1] },                  // 16
                { RequestName.UtilityPayment, frequencyValues[2] },             // 14
                { RequestName.CreditConsultation, frequencyValues[3] },         // 12
                { RequestName.TransferBetweenAccounts, frequencyValues[4] },    // 12
                { RequestName.AccountStatementRequest, frequencyValues[5] },    // 10
                { RequestName.MortgageApplication, frequencyValues[6] },        // 7
                { RequestName.AccountOpening, frequencyValues[7] },             // 5
                { RequestName.CurrencyExchangeOperation, frequencyValues[8] },  // 3
                { RequestName.CardBlockRequest, frequencyValues[9] }            // 2
            };

            mRequestAverageDuration = new()
            {
                { RequestName.CashWithdrawal, averageDurationValues[0] },               // 5
                { RequestName.CardTopUp, averageDurationValues[1] },                    // 5
                { RequestName.UtilityPayment, averageDurationValues[2] },               // 10
                { RequestName.CreditConsultation, averageDurationValues[3] },           // 15
                { RequestName.TransferBetweenAccounts, averageDurationValues[4] },      // 10
                { RequestName.AccountStatementRequest, averageDurationValues[5] },      // 5
                { RequestName.MortgageApplication, averageDurationValues[6] },          // 40
                { RequestName.AccountOpening, averageDurationValues[7] },               // 20
                { RequestName.CurrencyExchangeOperation, averageDurationValues[8] },    // 15
                { RequestName.CardBlockRequest, averageDurationValues[9] }              // 5
            };
        }

        public Request? GenerateRequest()
        {
            double randomValue = new Random().NextDouble();
            double cumulativeProbability = 0.0;

            foreach (var kvp in mRequestFrequency)
            {
                cumulativeProbability += kvp.Value;
                if (randomValue <= cumulativeProbability)
                {
                    int duration = mRequestAverageDuration[kvp.Key];
                    return new Request(kvp.Key, duration);
                }
            }

            // Если ничего не сработало, возвращаем null
            return null;
        }
    }
}
