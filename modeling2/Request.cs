using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public enum RequestName
    {
        CashWithdrawal,
        CardTopUp,
        UtilityPayment,
        CreditConsultation,
        TransferBetweenAccounts,
        AccountStatementRequest,
        MortgageApplication,
        AccountOpening,
        CurrencyExchangeOperation,
        CardBlockRequest
    };

    public static class RequestNameTranslation
    {
        private static readonly Dictionary<RequestName, string> translations = new()
        {
            { RequestName.CashWithdrawal, "Снятие наличных" },
            { RequestName.CardTopUp, "Пополнение карты" },
            { RequestName.UtilityPayment, "Оплата коммунальных услуг" },
            { RequestName.CreditConsultation, "Консультация по кредитам" },
            { RequestName.TransferBetweenAccounts, "Перевод между счетами" },
            { RequestName.AccountStatementRequest, "Запрос выписки по счету" },
            { RequestName.MortgageApplication, "Заявка на ипотеку" },
            { RequestName.AccountOpening, "Открытие счета" },
            { RequestName.CurrencyExchangeOperation, "Операция обмена валюты" },
            { RequestName.CardBlockRequest, "Запрос на блокировку карты" }
        };

        public static string GetTranslation(RequestName requestName)
        {
            return translations.TryGetValue(requestName, out var translation) ? translation : "Неизвестный запрос";
        }
    }

    public class Request
    {
        public RequestName mName;
        public string mTranslation;
        public int mDuration;

        public Request(RequestName name, int duration) 
        {
            mName = name;
            mTranslation = RequestNameTranslation.GetTranslation(name);
            mDuration = duration;
        }
    }
}
