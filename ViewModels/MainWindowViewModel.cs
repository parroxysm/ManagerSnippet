using ReactiveUI;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Reactive;
using System.Collections.Generic;
using ManagerSnippet.Models;
using ManagerSnippet.Services;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input.Platform;

namespace ManagerSnippet.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly DatabaseService _db = new();
    private readonly SearchService _search = new();
    private readonly ApiServer _server;

    private string _searchText = string.Empty;
    private string _newTitle = string.Empty;
    private string _newCode = string.Empty;
    private string _selectedLanguage = "Java";
    private Snippet? _selectedSnippet;
    private ObservableCollection<Snippet> _snippets = new();

    public MainWindowViewModel()
    {
        _server = new ApiServer(_db);
        _server.Start();
        
        SaveSnippetCommand = ReactiveCommand.CreateFromTask(SaveSnippet);
        DeleteSnippetCommand = ReactiveCommand.CreateFromTask(DeleteSnippet);
        CopyToClipboardCommand = ReactiveCommand.CreateFromTask(CopyToClipboard);
        
        _ = LoadSnippetsAsync();
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            this.RaiseAndSetIfChanged(ref _searchText, value);
            PerformSearch();
        }
    }

    public string NewTitle { get => _newTitle; set => this.RaiseAndSetIfChanged(ref _newTitle, value); }
    public string NewCode { get => _newCode; set => this.RaiseAndSetIfChanged(ref _newCode, value); }
    public string SelectedLanguage { get => _selectedLanguage; set => this.RaiseAndSetIfChanged(ref _selectedLanguage, value); }
    public Snippet? SelectedSnippet { get => _selectedSnippet; set => this.RaiseAndSetIfChanged(ref _selectedSnippet, value); }
    public ObservableCollection<Snippet> Snippets { get => _snippets; set => this.RaiseAndSetIfChanged(ref _snippets, value); }
    public ObservableCollection<string> Languages { get; } = new(new[] { "Java", "C#", "C++", "C", "Python", "JavaScript", "TypeScript", "HTML", "CSS", "SQL" });

    public ReactiveCommand<Unit, Unit> SaveSnippetCommand { get; }
    public ReactiveCommand<Unit, Unit> DeleteSnippetCommand { get; }
    public ReactiveCommand<Unit, Unit> CopyToClipboardCommand { get; }

    private async Task LoadSnippetsAsync()
    {
        var data = await _db.GetSnippetsAsync();
        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
        {
            Snippets.Clear();
            foreach (var s in data) Snippets.Add(s);
        });
    }

    private async void PerformSearch()
    {
        var allData = await _db.GetSnippetsAsync();
        var results = _search.FuzzySearch(SearchText, allData);
        Snippets.Clear();
        foreach (var s in results) Snippets.Add(s);
    }

    public async Task SaveSnippet()
    {
        if (string.IsNullOrWhiteSpace(NewTitle) || string.IsNullOrWhiteSpace(NewCode)) return;
        
        var vector = await _search.GetEmbeddingAsync(NewCode);
        var vectorStr = string.Join(",", vector);

        var snip = new Snippet { Title = NewTitle, Code = NewCode, Language = SelectedLanguage, Vector = vectorStr };
        await _db.SaveSnippetAsync(snip);
        
        NewTitle = string.Empty;
        NewCode = string.Empty;
        await LoadSnippetsAsync();
    }

    public async Task DeleteSnippet()
    {
        if (SelectedSnippet != null)
        {
            await _db.DeleteSnippetAsync(SelectedSnippet);
            await LoadSnippetsAsync();
        }
    }

    public async Task CopyToClipboard()
    {
        if (SelectedSnippet != null && Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var clipboard = desktop.MainWindow?.Clipboard;
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(SelectedSnippet.Code ?? string.Empty);
            }
        }
    }
}