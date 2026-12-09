using Microsoft.AspNetCore.Mvc;
using MiniCms.Models;
using MiniCms.Services;
using MiniCms.Services.Interface;

namespace MiniCms.Controllers;

public class ArticlesController : Controller
{
    private readonly IArticleService _articleService;

    public ArticlesController(IArticleService articleService)
    {
        _articleService = articleService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Title,Summary")] Article article)
    {
        if (!ModelState.IsValid)
        {
            return View(article);
        }

        _articleService.Add(article);

        TempData["SuccessMessage"] = "Article published successfully.";
        return RedirectToAction("Index", "Home");
    }
}