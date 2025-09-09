using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static TaskApiDesktop.TaskApi;
using System.Windows.Forms;
using Newtonsoft.Json;
namespace TaskApiDesktop
{
    public static class Logowanie
    {
        public class LoginResponse
        {
            public string token { get; set; }
        }
        public static async Task<bool> Login(string login, string password)
        {
            var httpClient = new HttpClient();
            var request = new
            {
                Username = login,
                Password = password
            };



            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await httpClient.PostAsync("https://localhost:7056/api/Login/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<LoginResponse>(responseBody);
                    Session.Token = result.token;
                    Session.Username = request.Username;
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd połączenia z serwerem: {ex.Message}");
            }
            return false;
        }
    }
}
