namespace PaymentProject
{
    [TestClass]
    public class TestPurchasePayment
    {
        private static double[,] Discounts()
        {
            return new double[,] { { 1000, 5000, 10000 }, { 5, 10, 15 } };
        }

        ///<summary>
        ///Позитивный тест
        ///Таблица скидок корректна
        ///</summary>
        [TestMethod]
        public void IsDiscountsCorrectTest()
        {
            PurchasePayment payment = new PurchasePayment();
            payment.Discounts = Discounts();
            Assert.IsTrue(payment.IsDiscountsCorrect());
        }
        ///<summary>
        ///Негативный тест
        ///За меньшую сумму скидка больше
        ///</summary>
        [TestMethod]
        public void IsDiscountsCorrectTestDecreasingPercent()
        {
            PurchasePayment payment = new PurchasePayment();
            payment.Discounts = new double[,] { { 1000, 5000 }, { 10, 5 } };
            Assert.IsFalse(payment.IsDiscountsCorrect());
        }
        ///<summary>
        ///Негативный тест
        ///Минимальные суммы убывают
        ///</summary>
        [TestMethod]
        public void IsDiscountsCorrectTestNotAscendingSums()
        {
            PurchasePayment payment = new PurchasePayment();
            payment.Discounts = new double[,] { { 5000, 1000 }, { 5, 10 } };
            Assert.IsFalse(payment.IsDiscountsCorrect());
        }
        ///<summary>
        ///Негативный тест
        ///Процент скидки вне диапазона от 0 до 100
        ///</summary>
        [TestMethod]
        public void IsDiscountsCorrectTestPercentOutOfRange()
        {
            PurchasePayment payment = new PurchasePayment();
            payment.Discounts = new double[,] { { 1000 }, { 150 } };
            Assert.IsFalse(payment.IsDiscountsCorrect());
        }
        ///<summary>
        ///Позитивный тест
        ///Процент скидки для суммы между порогами
        ///</summary>
        [TestMethod]
        public void GetDiscountPercentTest()
        {
            PurchasePayment payment = new PurchasePayment(7000, Discounts());
            Assert.AreEqual(10, payment.GetDiscountPercent(7000));
        }
        ///<summary>
        ///Позитивный тест
        ///Сумма меньше минимальной, скидки нет
        ///</summary>
        [TestMethod]
        public void GetDiscountPercentTestNoDiscount()
        {
            PurchasePayment payment = new PurchasePayment(500, Discounts());
            Assert.AreEqual(0, payment.GetDiscountPercent(500));
        }
        ///<summary>
        ///Позитивный тест
        ///Сумма на оплату со скидкой 10%
        ///</summary>
        [TestMethod]
        public void GetPaymentSumTest()
        {
            PurchasePayment payment = new PurchasePayment(7000, Discounts());
            Assert.AreEqual(6300, payment.GetPaymentSum(7000), 0.001);
        }
        ///<summary>
        ///Позитивный тест
        ///Сумма на оплату на границе первой скидки
        ///</summary>
        [TestMethod]
        public void GetPaymentSumTestOnBoundary()
        {
            PurchasePayment payment = new PurchasePayment(1000, Discounts());
            Assert.AreEqual(950, payment.GetPaymentSum(1000), 0.001);
        }
        ///<summary>
        ///Позитивный тест
        ///Сумма на оплату для суммы покупки из поля класса
        ///</summary>
        [TestMethod]
        public void GetPaymentSumTestByPurchaseSum()
        {
            PurchasePayment payment = new PurchasePayment(6000, Discounts());
            Assert.AreEqual(5400, payment.GetPaymentSum(), 0.001);
        }
        ///<summary>
        ///Негативный тест
        ///Некорректная таблица скидок, сумму на оплату вычислить нельзя
        ///</summary>
        [TestMethod]
        public void GetPaymentSumTestIncorrectTable()
        {
            PurchasePayment payment = new PurchasePayment(7000, new double[,] { { 1000, 5000 }, { 10, 5 } });
            Assert.ThrowsException<InvalidOperationException>(() => payment.GetPaymentSum(7000));
        }
    }
}
