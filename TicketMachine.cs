using System.Collections.Generic;
using Models;
using Utils;

namespace Core
{
    public static class TicketMachine
    {
        // Lista compartida de destinos
        public static List<Destination> Destinations { get; private set; } = new List<Destination>();

        public static readonly decimal[] AcceptedBills = new decimal[] { 5m, 10m, 20m, 50m, 100m };

        public static void InitializeDefaultDestinations()
        {
            Destinations = new List<Destination>
            {
                new Destination("Ju1","Asunción Mita",15m,15),
                new Destination("Ju2","Atescatempa",20m,15),
                new Destination("Ju3","El Progreso (Jutiapa)",10m,15),
                new Destination("Ju4","Santa Catarina Mita",10m,15),
                new Destination("Ju5","Jalpatagua",30m,20),
                new Destination("Ju6","Agua Blanca",15m,15),
                new Destination("Ju7","Moyuta",30m,20),
                new Destination("Ju8","Quesada",20m,20),
                new Destination("Ja1","Monjas (Jalapa)",40m,25),
                new Destination("Ja2","Jalapa (cabecera)",45m,30),
                new Destination("Chi1","Chiquimula (cabecera)",20m,30),
                new Destination("Cap1","Guatemala (capital)",50m,35)
            };
        }

        // Intenta reservar; devuelve true si hay suficientes asientos
        public static bool TryReserveSeats(Destination dest, int quantity)
        {
            if (dest == null || quantity <= 0) return false;
            if (dest.SeatsAvailable >= quantity)
            {
                dest.SeatsAvailable -= quantity;
                return true;
            }
            return false;
        }

        // Calcula el vuelto (desglose de billetes)
        public static Dictionary<decimal, int> GetChangeBreakdown(decimal change)
        {
            return CurrencyHelper.GetBillBreakdown(change, new decimal[] { 100m, 50m, 20m, 10m, 5m });
        }
    }
}

