using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Equipment_Maintenance_Assistant.Models
{
    public class Proforma
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NumeroProforma { get; set; } // Ejemplo: "PR0001"

        public int ClienteId { get; set; } // FK a Cliente

        public string Objeto { get; set; } // descripción

        public decimal ValorSinIVA { get; set; }

        public decimal ValorConIVA { get; set; }

        [Ignore] // Para que SQLite lo ignore
        public string NombreCliente { get; set; }

    }
}

