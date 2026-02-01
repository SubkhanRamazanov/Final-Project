using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIS.Business.ViewModel;
using SIS.Core.Entities;
using SIS.Data.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentInformationSystems.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SubjectController : Controller
    {
        private readonly SISDbContext _context;

        public SubjectController(SISDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {


            var getSubjectTeachers = _context.Subjects.Where(i => i.IsDeleted == false).ToList();                                        
            return View(getSubjectTeachers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubjectVM subjectVM)
        {
            if (subjectVM.Name == null)
            {
                ModelState.AddModelError("Name", "Name is not null!");
            }
            if (!ModelState.IsValid) return View();
            bool IsExist = await _context.Subjects
                                  .AnyAsync(c => c.Name.ToLower().Trim() == subjectVM.Name.ToLower().Trim());
            if (IsExist)
            {
                ModelState.AddModelError("Name", "This category already exist");
                return View();
            }
            Subject newSubject = new Subject
            {
                Name = subjectVM.Name
            };
            await _context.Subjects.AddAsync(newSubject);
            await _context.SaveChangesAsync();
            var examIds = _context.Exams.Select(x => x.Id).ToList();
            foreach (var exId in examIds)
            {
                SubjectExam subject = new SubjectExam
                {
                    ExamId = exId,
                    SubjectId = newSubject.Id
                };
                 await _context.SubjectExams.AddAsync(subject);
                await _context.SaveChangesAsync();
            }
            TempData["Success"] = "Subject Created";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult AddTeacherWhoTeaches(int id)
        {
            List<string> getSubjectToUserIds = _context.UserSubjects
                                                 .Where(a => a.SubjectId == id)
                                                 .Select(b => b.AppUserId)
                                                 .Distinct()
                                                 .ToList();
            List<string> getTeacherToUserIds = GetUserIdsWithRole("0be29500-dbd4-4c32-9834-2165fcef59b8");
            var getSubjectTeachers = _context.Users
                                          .Where(a => !getSubjectToUserIds.Any(c => c == a.Id) && getTeacherToUserIds.Any(c => c == a.Id))
                                          .ToList();
            
            return View(getSubjectTeachers);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTeacherWhoTeaches(int id, string TeacherId)
        {
            UserSubject userSubject = new UserSubject
            {
                AppUserId = TeacherId,
                SubjectId = id

            };
            await _context.UserSubjects.AddAsync(userSubject);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Teacher Added to Subject";
            return RedirectToAction(nameof(Index));
        }
        public IActionResult RemoveTeacherToSubject(int id)
        {
            List<string> getSubjectToUserIds = _context.UserSubjects
                                                 .Where(a => a.SubjectId == id)
                                                 .Select(b => b.AppUserId)
                                                 .Distinct()
                                                 .ToList();
            List<string> getTeacherToUserIds = GetUserIdsWithRole("0be29500-dbd4-4c32-9834-2165fcef59b8");
            var getSubjectTeachers = _context.Users
                                          .Where(a => getSubjectToUserIds.Any(c => c == a.Id) && getTeacherToUserIds.Any(c => c == a.Id))
                                          .ToList();
            
            return View(getSubjectTeachers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveTeacherToSubject(int id, string TeacherId)
        {
          var chooseTeacher=  _context.UserSubjects.Where(i => i.SubjectId == id && i.AppUserId == TeacherId).FirstOrDefault();
            _context.UserSubjects.Remove(chooseTeacher);
            await _context.SaveChangesAsync();
            TempData["Error"] = "Teacher Deleted To Subject";
            return RedirectToAction(nameof(Index));
        }
        public  async Task<IActionResult> Delete(int id)
        {
            Subject subject = await _context.Subjects.Where(c => c.IsDeleted == false && c.Id == id).FirstOrDefaultAsync();
            var subjectUserList = _context.Subjects.Include(x => x.UserSubjects).Select(x => x.UserSubjects.Where(x => x.SubjectId == id));
            var subjectLessonList=_context.Lesson.Where(x => x.SubjectId == id);
            var subjectCalssList=_context.Subjects.Include(x => x.SubjectClasses).Select(x => x.SubjectClasses.Where(x => x.SubjectId == id));
            foreach (var item in subjectUserList)
            {
                _context.UserSubjects.RemoveRange(item);
            }
            foreach (var item in subjectLessonList)
            {
                _context.Lesson.RemoveRange(item);
            }
            foreach (var item in subjectCalssList)
            {
                _context.SubjectClasses.RemoveRange(item);
            }
            if (subject == null) return NotFound();
            subject.IsDeleted = true;
            await _context.SaveChangesAsync();
            TempData["Error"] = "Subject Deleted";
            return RedirectToAction(nameof(Index));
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
