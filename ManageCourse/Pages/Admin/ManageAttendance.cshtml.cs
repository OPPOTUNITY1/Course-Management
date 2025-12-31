using ManageCourse.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ManageCourse.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ManageAttendanceModel : PageModel
    {
        private readonly LearningManagementSystemContext _context;

        public ManageAttendanceModel(LearningManagementSystemContext context)
        {
            _context = context;
        }

        public Class Class { get; set; }
        public List<int> SessionNumbers { get; set; } = new List<int>();

        public async Task OnGetAsync(int classId)
        {
            
            Class = await _context.Classes
                .Include(c => c.StudentAttendances)
                .FirstOrDefaultAsync(c => c.ClassId == classId);

            if (Class != null)
            {
                //SessionNumbers = await _context.Schedules
                //    .Where(s => s.ClassId == classId)
                //    .Select(s => s.Session)
                //    .Distinct()
                //    .OrderBy(s => s)
                //    .ToListAsync();
                SessionNumbers = Enumerable.Range(1, 20).ToList();
            }
            if (Class.Status == 2)
            {
                TempData["Error"] = "Môn học đã kết thúc, không thể cập nhật điểm danh!";
                RedirectToPage("/Admin/ManageAttendance", new { classId });
            }
        }
    }
}
