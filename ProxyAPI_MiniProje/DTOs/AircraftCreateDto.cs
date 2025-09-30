using System.ComponentModel.DataAnnotations;

namespace ProxyAPI_MiniProje.DTOs
{
    public class AircraftCreateDto
    {
        [Required, MinLength(3)]
        public string Model { get; set; } = default!;

        [Range(1, 1000)]
        public int Capacity { get; set; }

        [Required, MinLength(2)]
        public string Airline { get; set; } = default!;
    }
}

