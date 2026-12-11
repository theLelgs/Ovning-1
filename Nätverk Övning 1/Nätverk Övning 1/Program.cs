//API: Digimon

using System.Text.Json;

JsonSerializerOptions options = new()
{
    PropertyNamingPolicy=JsonNamingPolicy.SnakeCaseLower,
    
};


HttpClient client = new()
{
    BaseAddress=new("https://digi-api.com/api/v1/")
};

HttpResponseMessage response = client.GetAsync("digimon/1").Result;
string json = response.Content.ReadAsStringAsync().Result;

Digimon agumon = JsonSerializer.Deserialize<Digimon>(json, options);


File.WriteAllText("test.json", json);

Console.WriteLine(agumon.Name);
Console.WriteLine(agumon.Id);
Console.ReadLine();