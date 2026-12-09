using Microsoft.AspNetCore.Mvc;
using MiniCms.Entities.ContactForm;
using MiniCms.Infrastructure;

namespace MiniCms.ViewComponents
{
    public class ContactFormViewComponent : ViewComponent
    {
        public Task<IViewComponentResult> InvokeAsync(IViewComponentContext<ContactFormEntity> context)
        {
            ArgumentNullException.ThrowIfNull(context);

            return Task.FromResult<IViewComponentResult>(View(context.Entity));
        }
    }
}
