using ManageCourse.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManageCourse.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class AttendanceModel : PageModel
    {
        private readonly LearningManagementSystemContext _context;

        public AttendanceModel(LearningManagementSystemContext context)
        {
            _context = context;
        }

        public List<AttendanceInfo> Attendances { get; set; } = new List<AttendanceInfo>();
        public double AbsencePercentage { get; set; }
        public string AbsenceMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int classId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToPage("/Login/Login");
            }

            
            var allSessions = Enumerable.Range(1, 20).ToList();

            
            var attendanceData = await _context.StudentAttendances
                .Where(a => a.StudentId == userId && a.ClassId == classId)
                .Select(a => new { a.SessionNumber, a.IsPresent })
                .ToListAsync();

            
            int absentCount = 0;
            foreach (var session in allSessions)
            {
                var attendance = attendanceData.FirstOrDefault(a => a.SessionNumber == session);

                if (attendance != null)
                {
                    
                    string status = attendance.IsPresent == null ? "Not Yet"
                                    : attendance.IsPresent == 1 ? "Present"
                                    : "Absent";

                    Attendances.Add(new AttendanceInfo
                    {
                        SessionNumber = session,
                        IsPresent = status
                    });

                    
                    if (attendance.IsPresent == 0)
                    {
                        absentCount++;
                    }
                }
                else
                {
                    
                    Attendances.Add(new AttendanceInfo
                    {
                        SessionNumber = session,
                        IsPresent = "Not Yet"
                    });
                }
            }

            
            AbsencePercentage = (double)absentCount / 20 * 100;

            
            AbsenceMessage = AbsencePercentage > 20
                ? "Bạn đã nghỉ quá 20% và sẽ không được qua môn này."
                : $"Tỷ lệ nghỉ: {AbsencePercentage:F2}%";

            return Page();
        }

        public class AttendanceInfo
        {
            public int SessionNumber { get; set; }
            public string IsPresent { get; set; }
        }
    }
}
