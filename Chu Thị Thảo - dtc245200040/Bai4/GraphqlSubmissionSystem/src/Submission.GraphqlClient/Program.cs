
using System.Net.Http.Json;
using System.Text.Json;

var httpClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5000")
};

var queries = new[]
{
    new
    {
        Name = "TRUY VAN RUT GON",
        Query = """
        query {
            assignments {
                id
                title
            }
        }
        """
    },
    new
    {
        Name = "TRUY VAN DAY DU",
        Query = """
        query {
            assignments {
                id
                title
                description
                dueDate
                isOpen
                submissionCount
            }
        }
        """
    },
    new
    {
        Name = "TRUY VAN KHONG HOP LE",
        Query = """
        query {
            assignments {
                id
                score
            }
        }
        """
    }
};

var options = new JsonSerializerOptions
{
    WriteIndented = true
};

foreach (var item in queries)
{
    Console.WriteLine();
    Console.WriteLine($"=== {item.Name} ===");

    var request = new { query = item.Query };

    var response = await httpClient.PostAsJsonAsync(
        "/graphql",
        request
    );

    Console.WriteLine($"HTTP Status: {(int)response.StatusCode}");

    var json = await response.Content.ReadAsStringAsync();

    using var document = JsonDocument.Parse(json);

    Console.WriteLine(
        JsonSerializer.Serialize(document.RootElement, options)
    );
}

Console.WriteLine();
Console.WriteLine("=== KET THUC KIEM TRA ===");
