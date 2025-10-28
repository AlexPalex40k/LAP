using System;

namespace LAP.Warehouse.Models
{
    /// <summary>
    /// Элемент складского учёта: наименование, категория, количество, единица измерения, местоположение и даты поставок/дозаказа.
    /// </summary>
    public class WarehouseItem
    {
        /// <summary>
        /// Наименование товара/материала.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Категория (класс/группа) товара.
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Текущее количество на складе.
        /// Указывается в единицах измерения, определённых свойством <see cref="Unit"/>.
        /// </summary>
        public double Quantity { get; set; }

        /// <summary>
        /// Единица измерения количества (например: "шт", "кг", "л").
        /// </summary>
        public string Unit { get; set; } = string.Empty;

        /// <summary>
        /// Местоположение на складе (зона/ряд/полка/ячейка или произвольное обозначение).
        /// </summary>
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Дата и время последней поставки (прихода) на склад.
        /// </summary>
        public DateTime LastDelivery { get; set; }

        /// <summary>
        /// Плановая дата следующего дозаказа/пополнения.
        /// </summary>
        public DateTime NextReorder { get; set; }

        /// <summary>
        /// Дополнительный комментарий (условия хранения, примечания и т.п.).
        /// </summary>
        public string Comment { get; set; } = string.Empty;
    }
}