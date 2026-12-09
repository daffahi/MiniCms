# MiniCms

A small CMS-style web application built with ASP.NET Core MVC to practice the concepts used in Sitefinity development: reusable widgets, editor-managed content, and jQuery-based interaction.

This is a learning project. It does not use the Sitefinity product or its NuGet packages. The code follows the same structure as a Sitefinity ASP.NET Core widget so the concepts carry over.

## Features

- **NewsList widget**: shows the latest articles. The title and the number of articles are widget properties.
- **ContactForm widget**: a contact form submitted with jQuery AJAX, with client-side and server-side validation.
- **Article form**: an admin page where an editor adds a new article without touching code. The new article appears in the NewsList widget.

## How the concepts map to Sitefinity

| Sitefinity (ASP.NET Core Renderer) | MiniCms |
|---|---|
| Widget | View component (`NewsListViewComponent`, `ContactFormViewComponent`) |
| Widget properties edited by editors | Entity class with public properties (`NewsListEntity`, `ContactFormEntity`) |
| Widget view | `Views/Shared/Components/<WidgetName>/Default.cshtml` |
| `IViewComponentContext<T>` passed to `InvokeAsync` | Own minimal version in `Infrastructure/ViewComponentContext.cs` |
| `[SitefinityWidget]` registration | Not used. Widgets are placed with `Component.InvokeAsync` |
| Content maintained by editors | `Article` model and the form at `/Articles/Create` |
| Content source | In-memory `IArticleService` (stand-in for a real content source) |
| jQuery on the page | `wwwroot/js/contact-form.js` using `$.ajax` |

## Project structure

- `Controllers/`: `HomeController`, `ArticlesController`, `ContactController`
- `Entities/`: widget properties, one folder per widget
- `Infrastructure/`: widget context types
- `Models/`: `Article`, `ContactMessage`, `NewsListViewModel`
- `Services/`: `IArticleService` and `ArticleService`
- `ViewComponents/`: the widgets
- `Views/`: Razor views, including `Shared/Components/` for widget views
- `wwwroot/`: CSS and JavaScript

## Tech stack

C#, ASP.NET Core MVC, Razor, dependency injection, jQuery (AJAX), Bootstrap, CSS.

## Run locally

1. Install Visual Studio with the **ASP.NET and web development** workload.
2. Open `MiniCms.sln`.
3. Press **F5**.

Pages:
- `/` shows both widgets.
- `/Articles/Create` is the article form.

## Known limitations

- Articles are stored in memory and reset when the application restarts.
- `/Articles/Create` has no authentication. A real CMS must restrict it to logged-in editors.
- The contact form validates and responds, but does not send an email or save the message.
- Widget settings are written in `Views/Home/Index.cshtml`. In Sitefinity, editors set them in the page designer.
