using Microsoft.AspNetCore.Mvc;
using MiniCms.Entities.NewsList;
using MiniCms.Infrastructure;
using MiniCms.Models;
using MiniCms.Services;
using MiniCms.Services.Interface;

namespace MiniCms.ViewComponents;

public class NewsListViewComponent : ViewComponent
{
    private readonly IArticleService _articleService;

    public NewsListViewComponent(IArticleService articleService)
    {
        _articleService = articleService;
    }

    public Task<IViewComponentResult> InvokeAsync(IViewComponentContext<NewsListEntity> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var entity = context.Entity;
        var count = Math.Clamp(entity.Count, 1, 20);

        var model = new NewsListViewModel(entity.Title, _articleService.GetLatest(count));

        return Task.FromResult<IViewComponentResult>(View(model));
    }
}