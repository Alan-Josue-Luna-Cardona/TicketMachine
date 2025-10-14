using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Core;
using Models;
using TicketMachine;
using Utils;

namespace Forms
{
    public partial class SelectDestinationForm : Form
    {
        private FlowLayoutPanel flowPanel;
        private Label titleLabel;

        public SelectDestinationForm()
        {
            InitializeComponent(); // ✅ el único InitializeComponent debe estar en el Designer
            ConfigureUI();         // 👈 creamos un método propio para configurar los controles
            LoadDestinations();
        }

        private void ConfigureUI()
        {
            this.Text = "Máquina expendedora de boletos - Seleccionar destino";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            titleLabel = new Label
            {
                Text = "Seleccione su destino",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(titleLabel);

            flowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(10),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
            this.Controls.Add(flowPanel);
        }

        private void LoadDestinations()
        {
            flowPanel.Controls.Clear();
            foreach (var d in Core.TicketMachine.Destination)
            {
                var panel = CreateDestinationPanel(d);
                flowPanel.Controls.Add(panel);
            }
        }

        private Panel CreateDestinationPanel(Destination d)
        {
            var p = new Panel
            {
                Width = 260,
                Height = 120,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(8)
            };

            var lblName = new Label
            {
                Text = $"{d.Name}",
                AutoSize = false,
                Width = 200,
                Height = 30,
                Location = new Point(10, 5),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            p.Controls.Add(lblName);

            var lblCodePrice = new Label
            {
                Text = $"{d.Code} - {CurrencyHelper.FormatQuetzales(d.Price)}",
                Location = new Point(10, 35),
                AutoSize = false,
                Width = 200
            };
            p.Controls.Add(lblCodePrice);

            var lblSeats = new Label
            {
                Text = $"Asientos: {d.SeatsAvailable}",
                Location = new Point(10, 60),
                AutoSize = false,
                Width = 200
            };
            p.Controls.Add(lblSeats);

            var btnSelect = new Button
            {
                Text = "Seleccionar",
                Width = 90,
                Height = 30,
                Location = new Point(150, 35),
                Tag = d
            };
            btnSelect.Click += (s, e) =>
            {
                var dest = (Destination)((Button)s).Tag;
                if (dest.SeatsAvailable <= 0)
                {
                    MessageBox.Show("Lo sentimos, no hay asientos disponibles para este viaje.", "Sin asientos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadDestinations();
                    return;
                }

                var qForm = new QuantityForm(dest);
                var dr = qForm.ShowDialog(this);
                if (dr == DialogResult.OK)
                {
                    LoadDestinations();
                }
            };
            p.Controls.Add(btnSelect);

            if (d.SeatsAvailable <= 0)
            {
                btnSelect.Enabled = false;
                btnSelect.BackColor = Color.LightCoral;
            }

            return p;
        }
    }
}
