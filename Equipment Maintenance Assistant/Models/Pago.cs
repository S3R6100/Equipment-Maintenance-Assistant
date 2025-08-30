using System;
using SQLite;

namespace Equipment_Maintenance_Assistant.Models
{
    public class Pago
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NumeroFactura { get; set; }

        public bool RelacionConOrden { get; set; }

        public int? OrdenDeTrabajoId { get; set; } // opcional si está relacionado

        public decimal ValorPago { get; set; }

        public string Tipo { get; set; } // Transferencia, Cheque, Retención

        public string NumeroTipo { get; set; } // número de transferencia/cheque/retención

        public string Periodo { get; set; }

        public string Cliente { get; set; }

        public string Objeto { get; set; }

        public DateTime FechaPago { get; set; }
    }
}
