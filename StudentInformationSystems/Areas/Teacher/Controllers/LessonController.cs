using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIS.Business.ViewModel;
using SIS.Core.Entities;
using SIS.Data.DAL;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentInformationSystems.Areas.Teacher.Controllers
{
    [Area("Teacher")]
    [Authorize(Roles = "Teacher,Admin")]

    public class LessonController : Controller
    {
        private readonly SISDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public LessonController(SISDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> AddLesson(int classId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var subjectId = _context.UserSubjects.Where(i => i.AppUserId == currentUser.Id).Select(i => i.Subject.Id).FirstOrDefault();
            var getClassToStudent = await GetStudentIncludeEvaluationAsync(classId, subjectId);
            ViewBag.LessonTypes =  _context.LessonType.ToList();
            ViewBag.Users = getClassToStudent;


            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddLesson(int classId,CreateLessonVM newLesson,int lessonType)
        {
            int i = 0;
            var currentUser = await _userManager.GetUserAsync(User);
            var subjectId = _context.UserSubjects.Where(i => i.AppUserId == currentUser.Id).Select(i => i.Subject.Id).FirstOrDefault();
            foreach (var a in newLesson.AppUserId)
            {

                Lesson lesson = new Lesson
                {
                    AppUserId = a,
                    SubjectId = subjectId,
                    Point=newLesson.Point[i],
                    Name=newLesson.Name,
                    LessonTypeId= lessonType

                };
                await _context.Lesson.AddAsync(lesson);
                await _context.SaveChangesAsync();
                i++;
            }
            TempData["Success"] = "Successfully completed";
            return RedirectToAction("GetClases", "Home" );
        }


        public async Task<IActionResult> GetStudentEvaluation(int classId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var subjectId = _context.UserSubjects.Where(i => i.AppUserId == currentUser.Id).Select(i => i.Subject.Id).FirstOrDefault();
            List<string> getClassToUserIds = GetUserIdsWithClass(classId);
            List<string> getSubjectToUserIds = GetUserIdsWithSubject(subjectId);
            List<string> getStudentToUserIds = GetUserIdsWithRole("ed233a5e-00c5-4026-9d91-f388f57f7e96");

            var getClassToStudent = _context.Users
                                          .Where(a => getClassToUserIds.Any(c => c == a.Id) && getStudentToUserIds.Any(c => c == a.Id)).Select(i=>i.Id).ToList();
            var lesson = _context.Lesson.Where(a => getClassToStudent.Any(c => c == a.AppUserId) && a.SubjectId == subjectId).Include(i=>i.LessonType).Include(x=>x.AppUser).ToList();

            return View(lesson);
        }

        private List<string> GetUserIdsWithClass(int id)
        {
            List<string> getUserIdsWithClass = _context.UserClasses
                                                 .Where(a => a.ClassId == id)
                                                 .Select(b => b.AppUserId)
                                                 .Distinct()
                                                 .ToList();
            return getUserIdsWithClass;
        }
        private List<string> GetUserIdsWithSubject(int id)
        {
            List<string> getUserIdsWithSubject = _context.UserSubjects
                                                 .Where(a => a.SubjectId == id)
                                                 .Select(b => b.AppUserId)
                                                 .Distinct()
                                                 .ToList();
            return getUserIdsWithSubject;
        }
        private async Task<List<AppUser>> GetStudentIncludeEvaluationAsync(int classId, int subjectId)
        {


            List<string> getClassToUserIds = GetUserIdsWithClass(classId);
            List<string> getSubjectToUserIds = GetUserIdsWithSubject(subjectId);
            List<string> getStudentToUserIds = GetUserIdsWithRole("ed233a5e-00c5-4026-9d91-f388f57f7e96");

            var getClassToStudent = _context.Users
                                          .Where(a => getClassToUserIds.Any(c => c == a.Id) && getStudentToUserIds.Any(c => c == a.Id) && getSubjectToUserIds.Any(c => c == a.Id)).Include(i => i.Lessons).ToList();
            return getClassToStudent;

        }
        private List<string> GetUserIdsWithRole(string id)
        {
            List<string> getUserIdsWithRole = _context.UserRoles
                                               .Where(a => a.RoleId == id)
                                               .Select(b => b.UserId)
                                               .Distinct()
                                               .ToList();
            return getUserIdsWithRole;
        }
    }
}
