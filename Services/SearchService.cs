using FuzzySharp;
using ManagerSnippet.Models;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System;

namespace ManagerSnippet.Services;

public class SearchService
{
    private readonly HttpClient _http = new();

    public List<Snippet> FuzzySearch(string query, List<Snippet> allSnippets)
    {
        if (string.IsNullOrWhiteSpace(query)) return allSnippets;
        var results = Process.ExtractTop(query, allSnippets.Select(s => s.Title + " " + s.Language), limit: 10);
        return results.Select(r => allSnippets[r.Index]).ToList();
    }

    public async Task<float[]> GetEmbeddingAsync(string text)
    {
        try
        {
            var payload = new { model = "nomic-embed-text", prompt = text };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("http://localhost:11434/api/embeddings", content);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(json);
                return doc.RootElement.GetProperty("embedding").EnumerateArray().Select(e => e.GetSingle()).ToArray();
            }
        }
        catch { }
        return Array.Empty<float>();
    }
}