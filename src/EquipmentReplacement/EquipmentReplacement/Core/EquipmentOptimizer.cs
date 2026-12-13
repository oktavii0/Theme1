using System;

namespace EquipmentReplacement.Core
{
    /// <summary>
    /// Расчётный модуль задачи о замене оборудования.
    /// Динамическое программирование: заполнение таблицы F[t, s] от конца горизонта к началу,
    /// восстановление оптимального плана — прямым проходом по годам.
    /// </summary>
    public static class EquipmentOptimizer
    {
        /// <summary>
        /// Решает задачу о замене оборудования.
        /// </summary>
        /// <param name="n">Срок планирования (лет).</param>
        /// <param name="replaceCost">Стоимость приобретения нового оборудования.</param>
        /// <param name="runningCosts">Затраты на эксплуатацию по возрастам (индекс = возраст на начало года).</param>
        /// <param name="initialAge">Возраст оборудования в начале первого года.</param>
        public static OptimizationResult Solve(int n, double replaceCost, double[] runningCosts, int initialAge)
        {
            InputValidator.Validate(n, replaceCost, runningCosts, initialAge);

            int maxAge = runningCosts.Length - 1;
            var F = BuildCostTable(n, replaceCost, runningCosts, maxAge);
            return RestorePlan(n, replaceCost, runningCosts, initialAge, maxAge, F);
        }

        // ---------- 1. Заполнение таблицы F (обратный ход по времени) ----------

        private static double[,] BuildCostTable(int n, double replaceCost, double[] runningCosts, int maxAge)
        {
            var F = new double[n, maxAge + 1];

            // Базовый случай: последний год
            for (int s = 0; s <= maxAge; s++)
            {
                double keep = Cost(runningCosts, s);
                double replace = replaceCost + Cost(runningCosts, 0);
                F[n - 1, s] = Math.Min(keep, replace);
            }

            // Рекуррентность Беллмана
            for (int t = n - 2; t >= 0; t--)
            {
                for (int s = 0; s <= maxAge; s++)
                {
                    double keep = Cost(runningCosts, s) + F[t + 1, Math.Min(s + 1, maxAge)];
                    double replace = replaceCost + Cost(runningCosts, 0) + F[t + 1, Math.Min(1, maxAge)];
                    F[t, s] = Math.Min(keep, replace);
                }
            }
            return F;
        }

        // ---------- 2. Восстановление плана (прямой ход по годам) ----------

        private static OptimizationResult RestorePlan(
            int n, double replaceCost, double[] runningCosts, int initialAge, int maxAge, double[,] F)
        {
            var keepPlan = new bool[n];
            var ages = new int[n];
            var yearCost = new double[n];
            int age = Math.Min(initialAge, maxAge);

            for (int t = 0; t < n; t++)
            {
                ages[t] = age;
                double keep = Cost(runningCosts, age)
                              + (t < n - 1 ? F[t + 1, Math.Min(age + 1, maxAge)] : 0);
                double replace = replaceCost + Cost(runningCosts, 0)
                              + (t < n - 1 ? F[t + 1, Math.Min(1, maxAge)] : 0);

                keepPlan[t] = keep <= replace;          // при равенстве — сохранить
                yearCost[t] = keepPlan[t]
                    ? Cost(runningCosts, age)
                    : replaceCost + Cost(runningCosts, 0);

                age = keepPlan[t] ? Math.Min(age + 1, maxAge) : 1;
            }

            return new OptimizationResult
            {
                TotalCost = F[0, Math.Min(initialAge, maxAge)],
                Keep = keepPlan,
                AgeAtYearStart = ages,
                YearCost = yearCost,
                CostTable = F
            };
        }

        // ---------- Вспомогательное ----------

        /// <summary>Стоимость эксплуатации оборудования заданного возраста (с «схлопыванием» на maxAge).</summary>
        private static double Cost(double[] runningCosts, int age)
            => runningCosts[Math.Min(age, runningCosts.Length - 1)];
    }
}