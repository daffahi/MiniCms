using MiniCms.Models;
using MiniCms.Services.Interface;

namespace MiniCms.Services
{
    public class ArticleService : IArticleService
    {
        private readonly object _lock = new object();

        private readonly List<Article> _articles = new()
        {
            new Article
            {
                Id = 1,
                Title = "Welcome to MiniCms",
                Summary = "This is the first article published in MiniCms.",
                PublishedOn = new DateTime(2026, 12, 1)
            },
            new Article
            {
                Id = 2,
                Title = "How Widgets Work",
                Summary = "A widget is a reusable component that editors place on a page.",
                PublishedOn = new DateTime(2026, 12, 5)
            }
        };

        public IReadOnlyList<Article> GetLatest(int count)
        {
            lock (_lock)
            {
                return _articles
                    .OrderByDescending(a => a.PublishedOn)
                    .Take(count)
                    .ToList();
            }
        }

        public void Add(Article article)
        {
            lock (_lock)
            {
                article.Id = _articles.Count == 0 ? 1 : _articles.Max(a => a.Id) + 1;
                article.PublishedOn = DateTime.Now;
                _articles.Add(article);
            }
        }
    }
}
