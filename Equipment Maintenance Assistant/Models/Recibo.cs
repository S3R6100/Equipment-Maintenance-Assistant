using SQLite;
using System;

namespace Equipment_Maintenance_Assistant.Models
{
    public class Recibo
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; }

        public string NumeroRecibo { get; set; }

        public string Periodo { get; set; }

        public DateTime Fecha { get; set; }

        public string Objeto { get; set; }

        public int DiasCredito { get; set; }

        public DateTime FechaCobro { get; set; }

        public DateTime? FechaPagoRecibo { get; set; }

        public decimal Valor { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; } // "Atrasado", "Pagada", "Pendiente"
    }
}
