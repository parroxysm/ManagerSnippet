using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ManagerSnippet.Services;

public class ApiServer
{
    private readonly HttpListener _listener = new();
    private readonly DatabaseService _db;

    public ApiServer(DatabaseService db)
    {
        _db = db;
        _listener.Prefixes.Add("http://localhost:5000/api/");
    }

    public void Start()
    {
        try
        {
            _listener.Start();
            Task.Run(ListenAsync);
        }
        catch { }
    }

    private async Task ListenAsync()
    {
        while (_listener.IsListening)
        {
            try
            {
                var context = await _listener.GetContextAsync();
                var request = context.Request;
                var response = context.Response;

                if (request.Url?.AbsolutePath == "/api/snippets" && request.HttpMethod == "GET")
                {
                    var snippets = await _db.GetSnippetsAsync();
                    var json = JsonSerializer.Serialize(snippets);
                    var buffer = Encoding.UTF8.GetBytes(json);
                    response.ContentType = "application/json";
                    response.ContentLength64 = buffer.Length;
                    await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                }
                response.Close();
            }
            catch { }
        }
    }
}