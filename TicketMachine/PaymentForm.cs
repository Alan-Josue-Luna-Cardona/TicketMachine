using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Models;
using Core;
using Utils;

namespace Forms
{
    public partial class PaymentForm : Form
    {
        private Destination destination;
        private int quantity;
        private decimal totalPrice;
        private decimal inserted = 0m;

        // Se mantienen las declaraciones para los controles
        private Label lblDetails;
        private Label lblInserted;
        private FlowLayoutPanel billsPanel;
        private Button btnPay;
        private Button btnCancel;

        public PaymentForm(Destination dest, int qty)
        {
            destination = dest;
            quantity = qty;
            totalPrice = dest.Price * qty;

            // ⚠️ Importante: Llama primero a InitializeComponent() del diseñador.
            InitializeComponent();

            // ✅ Llama al nuevo método que contiene la configuración manual de la UI.
            ConfigureUI();

            UpdateInsertedLabel();
        }

        // ✅ Este es el nuevo método que contiene toda la configuración de la interfaz de usuario que hiciste manualmente.
        // Hemos ELIMINADO la definición de 'InitializeComponent' aquí para evitar la ambigüedad CS0121.
        private void ConfigureUI()
        {
            this.Text = "Pago";
            this.Size = new Size(480, 320);
            this.StartPosition = FormStartPosition.CenterParent;

            lblDetails = new Label
            {
                Text = $"{destination.Name}\nPrecio por boleto: {CurrencyHelper.FormatQuetzales(destination.Price)}\nBoletos: {quantity}\nTotal: {CurrencyHelper.FormatQuetzales(totalPrice)}",
                Location = new Point(10, 10),
                Size = new Size(440, 80)
            };
            this.Controls.Add(lblDetails);

            lblInserted = new Label
            {
                Text = $"Ingresado: {CurrencyHelper.FormatQuetzales(inserted)}",
                Location = new Point(10, 100),
                Size = new Size(440, 30),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(lblInserted);

            var lblChoose = new Label { Text = "Agregar billete:", Location = new Point(10, 140), Size = new Size(200, 20) };
            this.Controls.Add(lblChoose);

            billsPanel = new FlowLayoutPanel
            {
                Location = new Point(10, 165),
                Size = new Size(440, 60),
                AutoSize = false
            };
            this.Controls.Add(billsPanel);

            // Crear botones para billetes aceptados en TicketMachine.AcceptedBills
            // (Asumo que TicketMachine es una clase o namespace que contiene AcceptedBills)
            foreach (var bill in Core.TicketMachine.AcceptedBills)
            {
                var btn = new Button
                {
                    Text = CurrencyHelper.FormatQuetzales(bill),
                    Tag = bill,
                    Width = 80,
                    Height = 40,
                    Margin = new Padding(6)
                };
                btn.Click += BillButton_Click;
                billsPanel.Controls.Add(btn);
            }

            btnPay = new Button { Text = "Pagar", Location = new Point(90, 240), Size = new Size(100, 35) };
            btnPay.Click += BtnPay_Click;
            this.Controls.Add(btnPay);

            btnCancel = new Button { Text = "Cancelar", Location = new Point(250, 240), Size = new Size(100, 35) };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; };
            this.Controls.Add(btnCancel);
        }

        private void BillButton_Click(object sender, EventArgs e)
        {
            var bill = (decimal)((Button)sender).Tag;
            inserted += bill;
            UpdateInsertedLabel();
        }

        private void UpdateInsertedLabel()
        {
            lblInserted.Text = $"Ingresado: {CurrencyHelper.FormatQuetzales(inserted)}    |   Total: {CurrencyHelper.FormatQuetzales(totalPrice)}";
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            if (inserted < totalPrice)
            {
                MessageBox.Show($"Saldo insuficiente. Le faltan {CurrencyHelper.FormatQuetzales(totalPrice - inserted)}", "Pago insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Reservar asientos (se descuenta)
            bool reserved = Core.TicketMachine.TryReserveSeats(destination, quantity);
            if (!reserved)
            {
                MessageBox.Show("No se pudieron reservar los asientos. Es posible que se hayan agotado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                return;
            }

            decimal change = inserted - totalPrice;
            var breakdown = Core.TicketMachine.GetChangeBreakdown(change);

            // Mostrar mensaje de compra exitosa
            string msg = $"Compra exitosa!\nDestino: {destination.Name}\nBoletos: {quantity}\nTotal pagado: {CurrencyHelper.FormatQuetzales(inserted)}\nVuelto: {CurrencyHelper.FormatQuetzales(change)}\n\nDesglose del vuelto:";
            foreach (var kv in breakdown)
            {
                if (kv.Value > 0)
                    msg += $"\n{kv.Value} billete(s) de {CurrencyHelper.FormatQuetzales(kv.Key)}";
            }

            MessageBox.Show(msg, "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Cerrar con OK para notificar al formulario padre
            this.DialogResult = DialogResult.OK;
        }
    }
}