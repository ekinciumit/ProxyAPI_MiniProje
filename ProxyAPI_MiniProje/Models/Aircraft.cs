namespace ProxyAPI_MiniProje.Models
{
    public class Aircraft
    {
        public int Id { get; set; }
        public string Model { get; set; } = default!;
        public int Capacity { get; set; }
        public string Airline { get; set; } = default!;

    }
}
