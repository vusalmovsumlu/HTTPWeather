using System.Net.Http;
using System.Text.Json.Nodes;

Console.Write("Şəhər adını yazın: ");
string city = Console.ReadLine();

string apiKey = "56bfa61d4025725a964463d4557416e5";
string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";

using var client = new HttpClient();
string json = await client.GetStringAsync(url);
var hava = JsonNode.Parse(json);

Console.WriteLine($"Temperatur: {hava["main"]["temp"]}°C");