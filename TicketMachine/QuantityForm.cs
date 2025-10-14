using System;
using System.Drawing;
using System.Windows.Forms;
using Models;
using Utils;
using Core;
using TicketMachine;

namespace Forms
{
    // La palabra clave 'partial' indica que la clase está dividida en archivos.
    public partial class QuantityForm : Form
    {
        private Destination destination;
        private NumericUpDown nudQuantity;
        private Label lblInfo;
        private Button btnConfirm;
        private Button btnBack;

        public int SelectedQuantity { get; private set; } = 0;

        public QuantityForm(Destination dest)
        {
            destination = dest;

            // 1. Llama a InitializeComponent() (el generado por el diseñador).
            InitializeComponent();

            // 2. Llama al método que contendrá la configuración manual de la UI.
            ConfigureUI();

            // Lógica de configuración específica de datos (se queda en el constructor o en ConfigureUI)
            lblInfo.Text = $"{dest.Name} - {CurrencyHelper.FormatQuetzales(dest.Price)} por boleto\nAsientos disponibles: {dest.SeatsAvailable}";
            nudQuantity.Maximum = dest.SeatsAvailable;
            nudQuantity.Minimum = dest.SeatsAvailable > 0 ? 1 : 0;
        }

        // ✅ Nuevo método para la configuración manual de la UI.
        // Hemos movido aquí el contenido que estaba en tu método InitializeComponent() manual.
        private void ConfigureUI()
        {
            this.Text = "Cantidad de boletos";
            this.Size = new Size(400, 240);
            this.StartPosition = FormStartPosition.CenterParent;

            lblInfo = new Label
            {
                Location = new Point(10, 10),
                Size = new Size(360, 60)
            };
            this.Controls.Add(lblInfo);

            var lblQty = new Label { Text = "Cantidad:", Location = new Point(10, 80), Size = new Size(70, 25) };
            this.Controls.Add(lblQty);

            nudQuantity = new NumericUpDown { Location = new Point(90, 80), Size = new Size(80, 25), DecimalPlaces = 0 };
            this.Controls.Add(nudQuantity);

            btnConfirm = new Button { Text = "Confirmar", Location = new Point(90, 130), Size = new Size(100, 30) };
            btnConfirm.Click += BtnConfirm_Click;
            this.Controls.Add(btnConfirm);

            btnBack = new Button { Text = "Regresar", Location = new Point(210, 130), Size = new Size(100, 30) };
            btnBack.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnBack);
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            int qty = (int)nudQuantity.Value;
            if (qty <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor que 0.", "Cantidad inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (qty > destination.SeatsAvailable)
            {
                MessageBox.Show("La cantidad excede los asientos disponibles.", "Cantidad inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Abrir formulario de pago
            var payForm = new PaymentForm(destination, qty);
            var dr = payForm.ShowDialog(this);
            if (dr == DialogResult.OK)
            {
                // Compra realizada: cerrar y notificar al formulario padre
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}