using Equipment_Maintenance_Assistant.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Equipment_Maintenance_Assistant.Data
{
    public class AppDatabase
    {
        private SQLiteAsyncConnection _database;

        public AppDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Cliente>().Wait();
            _database.CreateTableAsync<Proveedor>().Wait();
            _database.CreateTableAsync<Proforma>().Wait();
            _database.CreateTableAsync<OrdenDeTrabajo>().Wait();
            _database.CreateTableAsync<Gasto>().Wait();
            _database.CreateTableAsync<Factura>().Wait();
            _database.CreateTableAsync<Pago>().Wait();
            _database.CreateTableAsync<Recibo>().Wait();
        }

        // ======================
        // Clientes
        // ======================
        public Task<List<Cliente>> GetClientesAsync() =>
            _database.Table<Cliente>().ToListAsync();

        public Task<int> SaveClienteAsync(Cliente cliente) =>
            cliente.Id != 0 ? _database.UpdateAsync(cliente) : _database.InsertAsync(cliente);

        public Task<int> DeleteClienteAsync(Cliente cliente) =>
            _database.DeleteAsync(cliente);

        // ======================
        // Proveedores
        // ======================
        public Task<List<Proveedor>> GetProveedoresAsync() =>
            _database.Table<Proveedor>().ToListAsync();

        public Task<int> SaveProveedorAsync(Proveedor proveedor) =>
            proveedor.Id != 0 ? _database.UpdateAsync(proveedor) : _database.InsertAsync(proveedor);

        public Task<int> DeleteProveedorAsync(Proveedor proveedor) =>
            _database.DeleteAsync(proveedor);

        // ======================
        // Proformas
        // ======================
        public Task<List<Proforma>> GetProformasAsync() =>
            _database.Table<Proforma>().ToListAsync();

        public Task<int> SaveProformaAsync(Proforma proforma) =>
            proforma.Id != 0 ? _database.UpdateAsync(proforma) : _database.InsertAsync(proforma);

        public Task<int> DeleteProformaAsync(Proforma proforma) =>
            _database.DeleteAsync(proforma);

        // ======================
        // Órdenes de Trabajo
        // ======================
        public Task<List<OrdenDeTrabajo>> GetOrdenesDeTrabajoAsync() =>
            _database.Table<OrdenDeTrabajo>().ToListAsync();

        public Task<int> SaveOrdenDeTrabajoAsync(OrdenDeTrabajo orden) =>
            orden.Id != 0 ? _database.UpdateAsync(orden) : _database.InsertAsync(orden);

        public Task<Cliente> GetClienteByIdAsync(int id) =>
            _database.Table<Cliente>().FirstOrDefaultAsync(c => c.Id == id);

        public Task<int> DeleteOrdenDeTrabajoAsync(OrdenDeTrabajo orden) =>
            _database.DeleteAsync(orden);

        // Nuevo método para traer órdenes con proforma
        public Task<List<OrdenDeTrabajo>> GetOrdenesDeTrabajoConProformaAsync()
        {
            return _database.QueryAsync<OrdenDeTrabajo>(
                "SELECT o.*, p.Objeto, p.ValorSinIVA, p.ValorConIVA, p.ClienteNombre " +
                "FROM OrdenDeTrabajo o " +
                "LEFT JOIN Proforma p ON o.ProformaId = p.Id"
            );
        }


        // ======================
        // Gastos
        // ======================
        public Task<List<Gasto>> GetGastosAsync() =>
            _database.Table<Gasto>().ToListAsync();

        public Task<List<Gasto>> GetGastosPorOrdenAsync(int ordenDeTrabajoId) =>
            _database.Table<Gasto>()
                     .Where(g => g.OrdenDeTrabajoId == ordenDeTrabajoId)
                     .ToListAsync();

        public Task<int> SaveGastoAsync(Gasto gasto) =>
            gasto.Id != 0 ? _database.UpdateAsync(gasto) : _database.InsertAsync(gasto);

        public Task<int> DeleteGastoAsync(Gasto gasto) =>
            _database.DeleteAsync(gasto);

        public async Task<decimal> CalcularGastoAcumuladoSinIVA(int ordenDeTrabajoId)
        {
            var gastos = await GetGastosPorOrdenAsync(ordenDeTrabajoId);
            return gastos.Sum(g => g.GastoSinIVA);
        }

        public async Task<decimal> CalcularGastoAcumuladoConIVA(int ordenDeTrabajoId)
        {
            var gastos = await GetGastosPorOrdenAsync(ordenDeTrabajoId);
            return gastos.Sum(g => g.GastoConIVA);
        }

        // ======================
        // Facturas
        // ======================
        public Task<List<Factura>> GetFacturasAsync() =>
            _database.Table<Factura>().ToListAsync();

        public Task<Factura> GetFacturaByIdAsync(int id) =>
            _database.Table<Factura>().Where(f => f.Id == id).FirstOrDefaultAsync();

        public Task<int> SaveFacturaAsync(Factura factura) =>
            factura.Id != 0 ? _database.UpdateAsync(factura) : _database.InsertAsync(factura);

        public Task<int> DeleteFacturaAsync(Factura factura) =>
            _database.DeleteAsync(factura);

        // ======================
        // Recibos
        // ======================
        public Task<List<Recibo>> GetRecibosAsync() =>
            _database.Table<Recibo>().ToListAsync();

        public Task<int> SaveReciboAsync(Recibo recibo) =>
            recibo.Id != 0 ? _database.UpdateAsync(recibo) : _database.InsertAsync(recibo);

        public Task<int> DeleteReciboAsync(Recibo recibo) =>
            _database.DeleteAsync(recibo);

        // ======================
        // Pagos
        // ======================
        public Task<List<Pago>> GetPagosAsync() =>
            _database.Table<Pago>().ToListAsync();

        public Task<int> SavePagoAsync(Pago pago) =>
            pago.Id != 0 ? _database.UpdateAsync(pago) : _database.InsertAsync(pago);

        public Task<int> DeletePagoAsync(Pago pago) =>
            _database.DeleteAsync(pago);

        // ======================
        // KPIs por mes
        // ======================

        // Valor neto facturado: suma de VALOR (sin IVA) de facturas pagadas en el mes
        public async Task<decimal> GetFacturadoNetoMesAsync(int mes, int anio)
        {
            var inicio = new DateTime(anio, mes, 1);
            var fin = inicio.AddMonths(1);

            var facturasMes = await _database.Table<Factura>()
            .Where(f => f.FechaCobro >= inicio && f.FechaCobro < fin)
            .ToListAsync();

            return facturasMes.Sum(f => f.Total);

        }

        // Valor total de recibos pagados en el mes
        public async Task<decimal> GetRecibosMesAsync(int mes, int anio)
        {
            var inicio = new DateTime(anio, mes, 1);
            var fin = inicio.AddMonths(1);

            var recibosMes = await _database.Table<Recibo>()
            .Where(r => r.FechaCobro >= inicio && r.FechaCobro < fin)
            .ToListAsync();

            return recibosMes.Sum(r => r.Total);

        }

        // Producido: suma del valor de órdenes finalizadas en el mes
        public async Task<decimal> GetProducidoMesAsync(int mes, int anio)
        {
            var inicio = new DateTime(anio, mes, 1);
            var fin = inicio.AddMonths(1);

            var ordenes = await _database.Table<OrdenDeTrabajo>().ToListAsync();

            var finalizadasEnMes = ordenes
                .Where(o => o.FechaFin.HasValue && o.FechaFin.Value >= inicio && o.FechaFin.Value < fin);

            return finalizadasEnMes.Sum(o => o.ValorSinIVA);
        }

        // Valor facturado con IVA (existente)
        public async Task<decimal> GetFacturadoMesAsync(int mes, int anio)
        {
            var inicio = new DateTime(anio, mes, 1);
            var fin = inicio.AddMonths(1);

            var facturasMes = await _database.Table<Factura>()
                .Where(f => f.FechaPagoFactura != null && f.FechaPagoFactura >= inicio && f.FechaPagoFactura < fin)
                .ToListAsync();

            return facturasMes.Sum(f => f.Total);
        }
    }
}
