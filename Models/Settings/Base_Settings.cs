using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control.Models.Settings
{
    public class Base_Settings
    {
        public string ColumnCode { get; set; } = "Artículo";
        public string ColumnUnits { get; set; } = "Stock";
        public string ColumnDescription { get; set; } = "Descripción";
        public string ColumnSerialNumber { get; set; } = "Nro Serie";
        public string ColumnDueDate { get; set; } = "Fecha Vto.";

        /// <summary>
        /// Unifica los ítems del Anexo que comparten código, serie y vencimiento,
        /// sumando sus cantidades al importar un Excel.
        /// </summary>
        public bool UnifyItems { get; set; } = true;

        /// <summary>
        /// Unifica los ítems de la pestaña Valija / Productos que comparten
        /// código, serie y vencimiento, sumando sus cantidades.
        /// </summary>
        public bool UnifyReceivedItems { get; set; } = true;
    }
}
