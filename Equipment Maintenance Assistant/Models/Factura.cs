using SQLite;
using System;

namespace Equipment_Maintenance_Assistant.Models
{
    public class Factura
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NumeroFactura { get; set; }

        // Guardaremos el periodo como "MM/yyyy"
        public string Periodo { get; set; }

        public DateTime Fecha { get; set; }

        public string Objeto { get; set; }

        public int DiasCredito { get; set; }

        public DateTime FechaCobro { get; set; }

        public DateTime? FechaPagoFactura { get; set; }

        public decimal Valor { get; set; }

        public decimal Iva { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; }

        // Relación con cliente
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; }
    }
}
