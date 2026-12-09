using MiniCms.Models;

namespace MiniCms.Services.Interface
{
    public interface IArticleService
    {
        IReadOnlyList<Article> GetLatest(int count);

        void Add(Article article);
    }
}
