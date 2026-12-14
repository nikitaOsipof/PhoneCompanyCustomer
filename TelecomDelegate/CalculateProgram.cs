using System;
using System.Text;

namespace TelecomDelegates
{
    public class CallCostCalculator
    {
        private readonly decimal _pricePerMinute = 6.00m; // 6 рублей в минуту

        // Метод принимает: длительность звонка и ДЕЛЕГАТ Action<decimal>
        // Этот делегат — ссылка на метод, который "сделает что-то" с итоговой ценой
        public void CalculateAndProcess(double minutes, Action<decimal> discountAlgorithm)
        {
            decimal baseCost = (decimal)minutes * _pricePerMinute;
            Console.WriteLine($"[Калькулятор]: Базовая стоимость звонка за {minutes} мин: {baseCost} руб.");

            // Вызываем переданный нам метод-делегат и отдаем ему посчитанную цену!
            discountAlgorithm.Invoke(baseCost);
            // (Можно писать короче, без слова Invoke, просто: discountAlgorithm(baseCost);)
        }
    }

    // КЛАСС С РАЗНЫМИ ВАРИАНТАМИ СКИДОК (НАШИ МЕТОДЫ)
    public class MarketingCampaigns
    {
        // Сигнатура метода строго соответствует делегату Action<decimal> (принимает decimal, возвращает void)
        public static void ApplyNightDiscount(decimal cost)
        {
            decimal finalCost = cost * 0.5m; // Скидка 50%
            Console.WriteLine($"[Маркетинг]: Применена НОЧНАЯ скидка 50%. Итого к оплате: {finalCost} руб.");
        }

        public static void ApplyVipDiscount(decimal cost)
        {
            decimal finalCost = cost * 0.8m; // Скидка 20%
            Console.WriteLine($"[Маркетинг]: Применена VIP скидка 20%. Итого к оплате: {finalCost} руб.");
        }
    }

    class CalculateProgram
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== ДЕМОНСТРАЦИЯ РАБОТЫ ЧИСТЫХ ДЕЛЕГАТОВ ===\n");

            CallCostCalculator calculator = new CallCostCalculator();

            // ----------------──────────────────────────────────────────────────────
            // Вариант 1: Передаем метод по имени
            // ----------------──────────────────────────────────────────────────────
            Console.WriteLine("--- Сценарий 1: Ночной звонок ---");

            // Мы передаем сам метод ApplyNightDiscount в качестве параметра!
            calculator.CalculateAndProcess(5, MarketingCampaigns.ApplyNightDiscount);


            // ----------------──────────────────────────────────────────────────────
            // Вариант 2: Передаем другой метод
            // ----------------──────────────────────────────────────────────────────
            Console.WriteLine("\n--- Сценарий 2: Звонок VIP-клиента ---");

            calculator.CalculateAndProcess(5, MarketingCampaigns.ApplyVipDiscount);


            // ----------------──────────────────────────────────────────────────────
            // Вариант 3: Передаем лямбда-выражение (метод без имени, созданный на лету)
            // ----------------──────────────────────────────────────────────────────
            Console.WriteLine("\n--- Сценарий 3: Срочная акция (создаем логику на лету) ---");

            // Знак '=>' создает анонимный метод прямо в круглых скобках.
            // C# сам понимает, что 'c' — это пришедшая из калькулятора цена (decimal).
            calculator.CalculateAndProcess(5, (c) =>
            {
                decimal freePrice = c - 10.00m; // Просто вычитаем 10 рублей
                if (freePrice < 0) freePrice = 0;
                Console.WriteLine($"[Лямбда]: Скидка по купону -10 руб. Итого: {freePrice} руб.");
            });
        }
    }
}

