using System.Text.Json.Serialization;

namespace TestDotnetAPI;

public class CharactersDTO
{
    [JsonConverter(typeof(HashidsJsonConverter))]
    public int id { get; set; }
    
    public string name { get; set; }
    
    public string game { get; set; }
    
    public string role { get; set; }
}