using SQLite;
using ManagerSnippet.Models;
using System.Collections.Generic;
using System.IO;
using System;
using System.Threading.Tasks;

namespace ManagerSnippet.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;

    public DatabaseService() { }

    private async Task InitAsync()
    {
        if (_db != null) return;

        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "snippets.db");
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTableAsync<Snippet>();
    }

    public async Task<List<Snippet>> GetSnippetsAsync()
    {
        await InitAsync();
        return await _db!.Table<Snippet>().ToListAsync();
    }
    
    public async Task<int> SaveSnippetAsync(Snippet snippet)
    {
        await InitAsync();
        return snippet.Id != 0 ? await _db!.UpdateAsync(snippet) : await _db!.InsertAsync(snippet);
    }
    
    public async Task<int> DeleteSnippetAsync(Snippet snippet)
    {
        await InitAsync();
        return await _db!.DeleteAsync(snippet);
    }
}