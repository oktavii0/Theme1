using System;

namespace EquipmentReplacement.Core
{
    /// <summary>
    /// Проверка корректности исходных данных задачи.
    /// Вынесена из алгоритма, чтобы алгоритм оставался чистым.
    /// </summary>
    public static class InputValidator
    {
        public const int MinN = 1;
        public const int MaxN = 50;
        public const int MinInitialAge = 0;
        public const int MaxInitialAge = 100;

        public static void Validate(int n, double replaceCost, double[] runningCosts, int initialAge)
        {
            if (n < MinN || n > MaxN)
                throw new ArgumentException(
                    $"Срок планирования должен быть целым числом от {MinN} до {MaxN}.");

            if (runningCosts == null || runningCosts.Length == 0)
                throw new ArgumentException("Таблица затрат на эксплуатацию пуста.");

            if (replaceCost < 0)
                throw new ArgumentException("Стоимость замены не может быть отрицательной.");

            if (initialAge < MinInitialAge || initialAge > MaxInitialAge)
                throw new ArgumentException(
                    $"Начальный возраст должен быть от {MinInitialAge} до {MaxInitialAge}.");

            foreach (var c in runningCosts)
                if (c < 0)
                    throw new ArgumentException("Затраты на эксплуатацию не могут быть отрицательными.");
        }
    }
}