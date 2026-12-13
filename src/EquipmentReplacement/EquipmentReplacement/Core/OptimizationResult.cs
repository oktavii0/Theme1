using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentReplacement.Core
{
    /// <summary>
    /// Результат решения задачи о замене оборудования.
    /// Содержит минимальные затраты, план замен по годам и вспомогательные таблицы.
    /// </summary>
    public class OptimizationResult
    {
        /// <summary>Минимальные суммарные затраты за весь срок планирования.</summary>
        public double TotalCost { get; set; }

        /// <summary>План: true — сохранить оборудование в этом году, false — заменить.</summary>
        public bool[] Keep { get; set; }

        /// <summary>Возраст оборудования на начало каждого года.</summary>
        public int[] AgeAtYearStart { get; set; }

        /// <summary>Затраты в каждом году (эксплуатация + замена, если была).</summary>
        public double[] YearCost { get; set; }

        /// <summary>Таблица F[t, s]: минимальные затраты с года t до конца при возрасте s в начале года t.</summary>
        public double[,] CostTable { get; set; }
    }
}
