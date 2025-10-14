namespace Models
{
    public class Destination
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int SeatsAvailable { get; set; }

        public Destination(string code, string name, decimal price, int seatsAvailable)
        {
            Code = code;
            Name = name;
            Price = price;
            SeatsAvailable = seatsAvailable;
        }

        public override string ToString()
        {
            return $"{Name} ({Code}) - Q{Price:0.00} - {SeatsAvailable} asientos";
        }
    }
}
