using System.ComponentModel;

namespace MiniCms.Entities.ContactForm
{
    public class ContactFormEntity
    {
        [DisplayName("Widget title")]
        [DefaultValue("Contact Us")]
        public string Title { get; set; } = "Contact Us";

        [DisplayName("Button text")]
        [DefaultValue("Send")]
        public string ButtonText { get; set; } = "Send";
    }
}
