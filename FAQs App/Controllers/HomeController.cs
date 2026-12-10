using FAQs_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FAQs_App.Controllers
{
    public class HomeController : Controller
    {
        private FaqsContext context { get; set; }

        public HomeController(FaqsContext ctx)
        {
            context = ctx;
        }

        [Route("topic/{topic}/category/{category}")]
        [Route("topic/{topic}")]
        [Route("category/{category}")]
        [Route("")]
        public IActionResult Index(string topic, string category)
        {
            ViewBag.Topics = context.Topics.OrderBy(t => t.Name).ToList();
            ViewBag.Categories = context.Categories.OrderBy(c => c.Name).ToList();
            ViewBag.SelectedTopic = topic;
            ViewBag.SelectedCategory = category;

            IQueryable<FAQ> query = context.FAQs
                .Include(f => f.Topic)
                .Include(f => f.Category)
                .OrderBy(f => f.Question);

            if (!string.IsNullOrEmpty(topic))
            {
                query = query.Where(f => f.TopicId == topic);
            }

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(f => f.CategoryId == category);
            }

            var faqs = query.ToList();
            return View(faqs);
        }
    }
}
