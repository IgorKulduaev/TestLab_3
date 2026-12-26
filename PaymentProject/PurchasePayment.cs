using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentProject
{
    ///<summary>
    ///Оплата покупки
    ///</summary>
    public class PurchasePayment
    {
        ///<summary>
        ///Сумма покупки
        ///</summary>
        public double PurchaseSum { get; set; }

        ///<summary>
        ///Таблица скидок: первая строка - минимальные суммы для начисления скидки,
        ///вторая строка - проценты скидки
        ///</summary>
        public double[,]? Discounts { get; set; }

        public PurchasePayment()
        {
        }

        public PurchasePayment(double purchaseSum, double[,]? discounts)
        {
            PurchaseSum = purchaseSum;
            Discounts = discounts;
        }

        ///<summary>
        ///Проверка корректности таблицы скидок:
        ///в таблице две непустые строки, минимальные суммы возрастают,
        ///за меньшую сумму скидка не больше, проценты от 0 до 100
        ///</summary>
        public bool IsDiscountsCorrect()
        {
            if (Discounts is null || Discounts.GetLength(0) != 2 || Discounts.GetLength(1) == 0)
            {
                return false;
            }

            for (int i = 0; i < Discounts.GetLength(1); i++)
            {
                double minSum = Discounts[0, i];
                double percent = Discounts[1, i];

                if (minSum < 0 || percent < 0 || percent > 100)
                {
                    return false;
                }

                if (i > 0 && (minSum <= Discounts[0, i - 1] || percent < Discounts[1, i - 1]))
                {
                    return false;
                }
            }

            return true;
        }

        ///<summary>
        ///Процент скидки для суммы: берётся последний подходящий порог из таблицы
        ///</summary>
        public double GetDiscountPercent(double sum)
        {
            var discounts = Discounts;
            if (!IsDiscountsCorrect() || discounts is null)
            {
                throw new InvalidOperationException("Таблица скидок заполнена некорректно");
            }

            double percent = 0;
            for (int i = 0; i < discounts.GetLength(1); i++)
            {
                if (sum >= discounts[0, i])
                {
                    percent = discounts[1, i];
                }
            }

            return percent;
        }

        ///<summary>
        ///Сумма на оплату с учётом скидки для исходной суммы
        ///</summary>
        public double GetPaymentSum(double sum)
        {
            if (sum < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sum), "Сумма покупки не может быть отрицательной");
            }

            double percent = GetDiscountPercent(sum);
            return Math.Round(sum * (100 - percent) / 100, 2, MidpointRounding.AwayFromZero);
        }

        ///<summary>
        ///Сумма на оплату с учётом скидки для суммы покупки из поля класса
        ///</summary>
        public double GetPaymentSum()
        {
            return GetPaymentSum(PurchaseSum);
        }
    }
}
