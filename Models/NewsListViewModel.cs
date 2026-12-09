namespace MiniCms.Models;

public record NewsListViewModel(string Title, IReadOnlyList<Article> Items);