using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace serverConnection_04_28
{
    public class serverConnection
    {
        
        HttpClient client = new HttpClient();
        public serverConnection(string url)
        {
            client.BaseAddress = new Uri(url);
        }
        public async Task<List<Fish>> GetFishes()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/fish");
                response.EnsureSuccessStatusCode();
                string responseString = await response.Content.ReadAsStringAsync();
                List<Fish> allFishes = JsonSerializer.Deserialize<List<Fish>>(responseString);
                return allFishes;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }
        public async Task<bool> Register(string username, string password)
        {
            try
            {
                User newUser = new(username, password);
                string jsonString = JsonSerializer.Serialize(newUser);
                StringContent sendThis = new StringContent(jsonString, Encoding.UTF8, "Application/JSON");
                HttpResponseMessage response = await client.PostAsync("/registration", sendThis);
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }
    }
}
