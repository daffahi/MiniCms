using System.ComponentModel;

namespace MiniCms.Entities.NewsList
{
    public class NewsListEntity
    {
        [DisplayName("Widget Title")]
        [DefaultValue("Latest News")]
        public string Title { get; set; } = "Latest News";

        [DisplayName("Number of Articles")]
        [DefaultValue(3)]
        public int Count { get; set; } = 3;
    }
}
