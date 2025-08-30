using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Equipment_Maintenance_Assistant.Models
{
    public class OrdenDeTrabajo
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NumeroOrden { get; set; } // OT + valor manual
        public int ClienteId { get; set; } // Relación con tabla Clientes

        [SQLite.Ignore]
        public string ClienteNombre { get; set; }
        public string Objeto { get; set; }

        public decimal ValorSinIVA { get; set; }
        public decimal ValorConIVA { get; set; }

        public DateTime FechaCreacion { get; set; } // Fecha actual al guardar
        public DateTime FechaInicio { get; set; }
        public DateTime FechaEstimadaFin { get; set; }
        public DateTime? FechaFin { get; set; } // Nullable porque puede no haberse terminado

        public string Situacion { get; set; } // Calculada según reglas
        public decimal GastoAcumuladoNeto { get; set; }
        public decimal GastoAcumuladoConIVA { get; set; }

        public bool Alerta { get; set; } // True si gasto acumulado sin IVA > 70% del valor de la orden

        public int? ProformaId { get; set; }
    }

}
