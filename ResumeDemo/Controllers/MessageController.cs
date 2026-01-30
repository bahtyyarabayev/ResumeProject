using Microsoft.AspNetCore.Mvc;
using ResumeDemo.Context;

namespace ResumeDemo.Controllers
{
    public class MessageController : Controller
    {
        private readonly ResumeContext _context;

        public MessageController(ResumeContext context)
        {
            _context = context;
        }

        public IActionResult MessageList(bool unreadOnly = false)
        {
            var query = _context.Messages.AsQueryable();

            if (unreadOnly)
            {
                query = query.Where(x => !x.IsRead);
            }

            // Bildirim sayısı (layout için)
            ViewBag.UnreadCount = _context.Messages.Count(x => !x.IsRead);

            var values = query
                .OrderByDescending(x => x.MessageId)
                .ToList();

            return View(values);
        }

        public IActionResult Details(int id)
        {
            var message = _context.Messages.FirstOrDefault(x => x.MessageId == id);
            if (message == null)
                return NotFound();

            // Okundu olarak işaretle
            if (!message.IsRead)
            {
                message.IsRead = true;
                _context.SaveChanges();
            }

            return RedirectToAction("MessageList",message);
        }
        public IActionResult DeleteMessage(int id)
        {
            var values = _context.Messages.Find(id);
            _context.Messages.Remove(values);
            _context.SaveChanges();
            return RedirectToAction("MessageList");

        }

    }
}
