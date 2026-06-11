using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Windows.Forms;

namespace CFTPresupuestoCalculador
{
    public partial class Form1 : Form
    {
        private const decimal PrecioAlmuerzoPorDia = 2000m;

        public Form1()
        {
            InitializeComponent();

            calcularBtn.Click += CalcularBtn_Click;
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                var jsonPath = FindJsonInParents("transporte.json") ?? Path.Combine(AppContext.BaseDirectory, "transporte.json");
                List<TransportOption>? options = null;

                if (jsonPath != null && File.Exists(jsonPath))
                {
                    var json = File.ReadAllText(jsonPath);
                    options = JsonSerializer.Deserialize<List<TransportOption>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                if (options == null || options.Count == 0)
                {
                    options = new List<TransportOption>
                    {
                        new TransportOption { Name = "Colectivo", Price = 1000m },
                        new TransportOption { Name = "Micro", Price = 800m },
                        new TransportOption { Name = "Auto", Price = 500m }
                    };
                }

                transporte.DisplayMember = "Name";
                transporte.ValueMember = "Price";
                transporte.DataSource = options;
            }
            catch
            {
            }
        }

        private static string? FindJsonInParents(string fileName)
        {
            try
            {
                var dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null)
                {
                    var candidate = Path.Combine(dir.FullName, fileName);
                    if (File.Exists(candidate))
                        return candidate;
                    dir = dir.Parent;
                }
            }
            catch
            {
            }
            return null;
        }

        private void CalcularBtn_Click(object? sender, EventArgs e)
        {
            if (!decimal.TryParse(presupuestoBox.Text, out var presupuesto))
            {
                MessageBox.Show("Ingrese un valor numérico válido en Presupuesto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var almuerzaEnCft = almuerzoChk.Checked;

            var dias = (int)diasSemanales.Value;

            decimal gastoAlmuerzo = 0m;
            if (!almuerzaEnCft)
            {
                gastoAlmuerzo = PrecioAlmuerzoPorDia * dias;
            }

            decimal gastoTransporte = 0m;
            if (transporte.SelectedItem is TransportOption opt)
            {
                gastoTransporte = opt.Price * 2m * dias;
            }

            var gastoTotal = gastoAlmuerzo + gastoTransporte;

            if (gastoTotal > presupuesto)
            {
                var transporteNombre = transporte.SelectedItem is TransportOption t ? t.Name ?? "-" : "-";
                var detalle = $"Detalle de gastos:\n" +
                              $"- Almuerzo: {gastoAlmuerzo:C} ({(almuerzaEnCft ? "Almuerza en CFT" : $"No almuerza: {PrecioAlmuerzoPorDia:C} x {dias} días")})\n" +
                              $"- Transporte: {gastoTransporte:C} ({transporteNombre} x ida y vuelta x {dias} días)\n" +
                              $"\nGasto total: {gastoTotal:C} - Presupuesto: {presupuesto:C} (Excede)";

                MessageBox.Show(detalle, "Presupuesto Excedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                porcentajeOcupadoBar.Value = 100;
                return;
            }

            var sobra = presupuesto - gastoTotal;
            var porcentajeOcupado = presupuesto == 0 ? 0m : (gastoTotal / presupuesto) * 100m;
            var porcentajeInt = (int)Math.Round(porcentajeOcupado);
            porcentajeInt = Math.Clamp(porcentajeInt, 0, 100);

            porcentajeOcupadoBar.Value = porcentajeInt;

            var transporteNombreOk = transporte.SelectedItem is TransportOption tOk ? tOk.Name ?? "-" : "-";
            var detalleOk = $"Detalle de gastos:\n" +
                            $"- Almuerzo: {gastoAlmuerzo:C} ({(almuerzaEnCft ? "Almuerza en CFT" : $"No almuerza: {PrecioAlmuerzoPorDia:C} x {dias} días")})\n" +
                            $"- Transporte: {gastoTransporte:C} ({transporteNombreOk} x ida y vuelta x {dias} días)\n" +
                            $"\nGasto total: {gastoTotal:C}\nSobra: {sobra:C}\nPorcentaje ocupado: {porcentajeInt}%";

            MessageBox.Show(detalleOk, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private class TransportOption
        {
            public string? Name { get; set; }
            public decimal Price { get; set; }

            public override string? ToString() => Name;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
