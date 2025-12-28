using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    public static class AuthClient
    {
        private static readonly HttpClient _http = new()
        {
            BaseAddress = new Uri("http://localhost:5126")
        };

        public static async Task<string?> Login()
        {
            Console.Write("Username: ");
            var username = Console.ReadLine();

            Console.Write("Password: ");
            var password = Console.ReadLine();

            var response = await _http.PostAsJsonAsync("/api/auth/login", new
            {
                username,
                password
            });

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Login inválido.");
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            Console.WriteLine("Login efetuado com sucesso.");

            return result?.Token;
        }
    }
}

public class LoginResponse
{
    public string Token { get; set; }
}
