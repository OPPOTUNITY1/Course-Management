using ManageCourse.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ManageCourse.Pages.Student
{
    public class NotificationDetailsModel : PageModel
    {
        private readonly LearningManagementSystemContext _context;

        public NotificationDetailsModel(LearningManagementSystemContext context)
        {
            _context = context;
        }
        public Notification Notification { get; set; } = new Notification();
        public void OnGet(int? id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                Response.Redirect("/Login/Login"); // Redirect to login page if not logged in
                return;
            }
            
            Notification = _context.Notifications.FirstOrDefault(n => n.NotificationId == id && n.ReceiverId == userId);
        }
    }
}
