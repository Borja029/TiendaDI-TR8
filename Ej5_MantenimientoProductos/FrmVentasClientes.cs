using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TiendaDI.Informes;
using TiendaDI.Modelo;
using Microsoft.EntityFrameworkCore;

namespace TiendaDI
{
    public partial class FrmVentasClientes : Form
    {

        private ReportViewer rvInforme = new ReportViewer();
        private List<LineaVentaCliente> datos = new List<LineaVentaCliente>();
        private string periodoActual = "";
        private string estadoActual = "Todos";



        public FrmVentasClientes()
        {
            InitializeComponent();
            rvInforme.Dock = DockStyle.Fill;
            Controls.Add(rvInforme);
            rvInforme.BringToFront();
        }

        private void FrmVentasClientes_Load(object sender, EventArgs e)
        {

            dtpDesde.Value = new DateTime(2026, 9, 1);
            dtpHasta.Value = new DateTime(2026, 10, 31);
            cmbEstado.SelectedIndex = 0;

            rvInforme.LocalReport.ReportEmbeddedResource =
                "TiendaDI.Informes.InformeClientes.rdlc";

            btnVer_Click(this, EventArgs.Empty);


        }

        private void btnVer_Click(object sender, EventArgs e)
        {


            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha Desde no puede ser posterior a Hasta.",
                    "Fechas incorrectas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateOnly desde = DateOnly.FromDateTime(dtpDesde.Value);
            DateOnly hasta = DateOnly.FromDateTime(dtpHasta.Value);
            estadoActual = cmbEstado.SelectedItem!.ToString()!;
            periodoActual = "Periodo del " + dtpDesde.Value.ToString("dd/MM/yyyy") +
                            " al " + dtpHasta.Value.ToString("dd/MM/yyyy");

            using (var db = new TiendaDIContext())
            {
                var consulta = from p in db.Pedidos
                               join c in db.Clientes on p.ClienteId equals c.Id
                               join lp in db.LineasPedido on p.Id equals lp.PedidoId
                               join pr in db.Productos on lp.ProductoId equals pr.Id
                               join cat in db.Categorias on pr.CategoriaId equals cat.Id
                               where p.Fecha >= desde && p.Fecha <= hasta
                               select new
                               {
                                   PedidoId = p.Id,
                                   p.Fecha,
                                   p.Estado,
                                   Cliente = c.Nombre + " " + c.Apellidos,
                                   c.Ciudad,
                                   Producto = pr.Nombre,
                                   Categoria = cat.Nombre,
                                   lp.Cantidad,
                                   Importe = lp.Cantidad * lp.PrecioUnitario
                               };

                if (estadoActual != "Todos")
                {
                    consulta = consulta.Where(x => x.Estado == estadoActual);
                }

                consulta = consulta.OrderBy(x => x.Cliente).ThenBy(x => x.Fecha);

                Debug.WriteLine("=== SQL GENERADO (" + estadoActual + ") ===");
                Debug.WriteLine(consulta.ToQueryString());

                datos = consulta.ToList()
                    .Select(x => new LineaVentaCliente
                    {
                        PedidoId = x.PedidoId,
                        Fecha = x.Fecha.ToDateTime(TimeOnly.MinValue),
                        Estado = x.Estado,
                        Cliente = x.Cliente,
                        Ciudad = x.Ciudad,
                        Producto = x.Producto,
                        Categoria = x.Categoria,
                        Cantidad = x.Cantidad,
                        Importe = x.Importe
                    })
                    .ToList();
            }

            rvInforme.LocalReport.DataSources.Clear();
            rvInforme.LocalReport.DataSources.Add(new ReportDataSource("dsClientes", datos));
            rvInforme.LocalReport.SetParameters(new[]
            {
                new ReportParameter("pPeriodo", periodoActual),
                new ReportParameter("pEstado", estadoActual)
            });

            rvInforme.SetDisplayMode(DisplayMode.PrintLayout);
            rvInforme.ZoomMode = ZoomMode.PageWidth;
            rvInforme.RefreshReport();




        }



        public static byte[] Generar(object datos, string periodo, string estado, string formato)
        {
            var informe = new LocalReport();
            informe.ReportEmbeddedResource = "TiendaDI.Informes.InformeClientes.rdlc";
            informe.DataSources.Add(new ReportDataSource("dsClientes", datos));
            informe.SetParameters(new[]
            {
        new ReportParameter("pPeriodo", periodo),
        new ReportParameter("pEstado", estado)
            });
            return informe.Render(formato);
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "Documento PDF|*.pdf";
                dlg.FileName = $"VentasClientes_{dtpDesde.Value:yyyyMMdd}_{dtpHasta.Value:yyyyMMdd}.pdf";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                byte[] pdf = Generar(datos, periodoActual, estadoActual, "PDF");
                File.WriteAllBytes(dlg.FileName, pdf);

                if (MessageBox.Show("Informe generado correctamente. ¿Quieres abrir el fichero?",
                    "Exportar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
                }
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "Libro de Excel|*.xlsx";
                dlg.FileName = $"VentasClientes_{dtpDesde.Value:yyyyMMdd}_{dtpHasta.Value:yyyyMMdd}.xlsx";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                byte[] excel = Generar(datos, periodoActual, estadoActual, "EXCELOPENXML");
                File.WriteAllBytes(dlg.FileName, excel);

                if (MessageBox.Show("Informe generado correctamente. ¿Quieres abrir el fichero?",
                    "Exportar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
                }
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            rvInforme.PrintDialog();
        }
    }
}
