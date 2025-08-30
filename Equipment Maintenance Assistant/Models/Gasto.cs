using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Equipment_Maintenance_Assistant.Models
{
    public class Gasto
    {
        public int Id { get; set; }
        public DateTime FechaGasto { get; set; }
        public int OrdenDeTrabajoId { get; set; }  // FK a OrdenDeTrabajo
        public string NumeroFactura { get; set; }
        public string Proveedor { get; set; }
        public string RUCFactura { get; set; }
        public string Material { get; set; }
        public decimal GastoSinIVA { get; set; }
        public decimal GastoConIVA { get; set; }
    }
}

