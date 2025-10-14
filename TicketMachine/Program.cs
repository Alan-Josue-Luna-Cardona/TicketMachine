using Forms;
using System;
using System.Windows.Forms;
using TicketMachine;

namespace TicketVendingMachine
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Inicializar destinos en la máquina
            Core.TicketMachine.InitializeDefaultDestinations();
            Application.Run(new SelectDestinationForm());
        }
    }
}
