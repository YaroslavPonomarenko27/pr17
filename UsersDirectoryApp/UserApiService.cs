using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace UsersDirectoryApp;

public class AddressModel
{
    [JsonPropertyName("city")]
    public string City { get; set; } = string.Empty;
}

public class UserModel
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("address")]
    public AddressModel Address { get; set; } = new();

    public override string ToString() => $"{Id}. {Name}";
}

public class UserApiService
{
    private const string ApiUrl = "https://jsonplaceholder.typicode.com/users";
    private readonly HttpClient _httpClient;

    public UserApiService()
    {
        var handler = new SocketsHttpHandler
        {
            ConnectCallback = async (context, cancellationToken) =>
            {
                var socket = new System.Net.Sockets.Socket(
                    System.Net.Sockets.AddressFamily.InterNetwork,
                    System.Net.Sockets.SocketType.Stream,
                    System.Net.Sockets.ProtocolType.Tcp);
                socket.NoDelay = true;
                await socket.ConnectAsync("172.67.152.14", context.DnsEndPoint.Port, cancellationToken);
                return new System.Net.Sockets.NetworkStream(socket, ownsSocket: true);
            }
        };

        _httpClient = new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        // Заголовки звичайного браузера, щоб сервер не блокував запит кодом 429
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    }

    public async Task<List<UserModel>> FetchUsersAsync()
    {
        HttpResponseMessage response = await _httpClient.GetAsync(ApiUrl);
        response.EnsureSuccessStatusCode();

        string jsonContent = await response.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        List<UserModel>? users = JsonSerializer.Deserialize<List<UserModel>>(jsonContent, options);
        return users ?? new List<UserModel>();
    }
}
