using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    public static class FlightClient
    {
        private static readonly HttpClient _http = new()
        {
            BaseAddress = new Uri("http://localhost:5126")
        };

        public static async Task ListFlights(string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var flights = await _http.GetFromJsonAsync<List<FlightDto>>("/api/flights");

            foreach (var f in flights)
            {
                Console.WriteLine($"{f.FlightNumber}: {f.OriginAirportId} -> {f.DestinationAirportId}");
            }
        }
    }
}

public class FlightDto
{
    public string FlightNumber { get; set; }
    public short OriginAirportId { get; set; }
    public short DestinationAirportId { get; set; }
}
