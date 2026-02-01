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
    public class ClassController : Controller
    {
        private readonly SISDbContext _context;

        public ClassController(SISDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            return View(_context.Clases
                                .Where(c=>c.IsDeleted==false).ToList());
        }

        public IActionResult Detail(int id)
        {
            ViewBag.classId = id;
          
          
            List<int> getClassToSubjectIds = _context.SubjectClasses
                                                     .Where(a => a.ClassId == id)
                                                     .Select(b => b.SubjectId)
                                                     .Distinct()
                                                     .ToList();
            List<string> getClassToUserIds = _context.UserClasses
                                                  .Where(a => a.ClassId == id)
                                                  .Select(b => b.AppUserId)
                                                  .Distinct()
                                                  .ToList();
            List<string> getStudentToUserIds = GetUserIdsWithRole("ed233a5e-00c5-4026-9d91-f388f57f7e96");
            var getClassToStudent=_context.Users
                                          .Where(a=> getClassToUserIds.Any(c=>c==a.Id) && getStudentToUserIds.Any(c=>c==a.Id))
                                          .ToList();
            var getClassSubjects = _context.Subjects
                                            .Where(a => a.IsDeleted == false && getClassToSubjectIds
                                            .Any(c => c == a.Id))
                                            .ToList();
            var getClassSubjectId = _context.SubjectClasses.Where(x => x.ClassId == id).Select(i=>i.SubjectId).ToList();
            List<string> teacherIds = _context.UserRoles.Where(a => a.RoleId == "0be29500-dbd4-4c32-9834-2165fcef59b8").Select(b => b.UserId).Distinct().ToList();
            List<string> userCalss = _context.UserClasses.Where(a => a.ClassId == id).Select(b => b.AppUserId).Distinct().ToList();
            var classTeacherId = _context.Users
                                       .Where(a => teacherIds
                                       .Any(c => c == a.Id) && userCalss
                                       .Any(c => c == a.Id)).ToList();
            ViewBag.ClassToSubjectCount = _context.SubjectClasses.Where(x => x.ClassId == id).Select(i => i.Subject.UserSubjects.Where(i => classTeacherId.Any(c=> c.Id == i.AppUserId))).Count();
          
            ClassSubjectsStudentsVM classSubjectsVM = new ClassSubjectsStudentsVM
            {
                Subjects = getClassSubjects,
                Students= getClassToStudent,
                Teachers= classTeacherId
            };
           
            return View(classSubjectsVM);
            
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClassVM classVM)
        {
            if (classVM.ClassLetter == null || classVM.ClassNumber==null)
            {
                ModelState.AddModelError(String.Empty, "Class number or Class char is not null!");
            }
          
            if (!ModelState.IsValid) return View();
            string className = classVM.ClassNumber.ToString() + classVM.ClassLetter;
            bool IsExist = await _context.Subjects
                                  .AnyAsync(c => c.Name.ToLower().Trim() == className.ToLower().Trim());
            if (IsExist)
            {
                ModelState.AddModelError(String.Empty, "This class already exist");
                return View();
            }
            Class newClass = new Class
            {
                Name = className
            };
            await _context.Clases.AddAsync(newClass);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Class Created";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult AddSubjectToClass(int id)
        {
            List<int> getClassToSubjectIds = _context.SubjectClasses
                                                    .Where(a => a.ClassId == id)
                                                    .Select(b => b.SubjectId)
                                                    .Distinct()
                                                    .ToList();
            var getClassSubjects = _context.Subjects
                                          .Where(a => a.IsDeleted == false && !getClassToSubjectIds
                                          .Any(c => c == a.Id))
                                          .ToList();
            ViewBag.Subjects = getClassSubjects;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSubjectToClass(int id ,int [] SubjectIds)
        {
            List<string> getClassToUserIds = _context.UserClasses
                                                 .Where(a => a.ClassId == id)
                                                 .Select(b => b.AppUserId)
                                                 .Distinct()
                                                 .ToList();
            List<string> getStudentToUserIds = GetUserIdsWithRole("ed233a5e-00c5-4026-9d91-f388f57f7e96");
            var getClassToStudentIds = _context.Users
                                          .Where(a => getClassToUserIds.Any(c => c == a.Id) && getStudentToUserIds.Any(c => c == a.Id)).Select(p=>p.Id)
                                          .ToList();
            foreach (var subId in SubjectIds)
            {
                foreach (var stu in getClassToStudentIds)
                {
                    UserSubject userSubject = new UserSubject
                    {
                        AppUserId = stu,
                        SubjectId = subId

                    };
                    await _context.UserSubjects.AddAsync(userSubject);
                    await _context.SaveChangesAsync();
                }
                SubjectClass subjectClass = new SubjectClass
                {
                    ClassId = id,
                    SubjectId = subId

                };
                await _context.SubjectClasses.AddAsync(subjectClass);
                await _context.SaveChangesAsync();
            }
            TempData["Success"] = "Subject Added To Class";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult AddStudentToClass()
        {
            List<string> getStudentToUserIds = GetUserIdsWithRole("ed233a5e-00c5-4026-9d91-f388f57f7e96");
            List<string> notCalssUserIds = _context.UserClasses
                                                   .Where(s => s.ClassId != 0)
                                                   .Select(b => b.AppUserId)
                                                   .Distinct()
                                                   .ToList(); 
            var StudentUser = _context.Users.Where(a => a.IsStaus == true && 
                                                                            getStudentToUserIds.Any(c => c == a.Id) &&
                                                                            !notCalssUserIds.Any(c=>c==a.Id)).ToList();

            ViewBag.Students = StudentUser;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStudentToClass(int id, string[] StudentIds)
        {
            var subjectIds = _context.SubjectClasses.Where(i => i.ClassId == id).Select(i => i.SubjectId).ToList();
            var subjectId = _context.SubjectClasses.Where(i => i.ClassId == id).Select(i => i.SubjectId).FirstOrDefault();
          

            foreach (var stuId in StudentIds)
            {
                foreach(var subId in subjectIds)
                {
                   
                    UserSubject userSubject = new UserSubject
                    {
                        SubjectId = subId,
                        AppUserId = stuId
                    };
                    await _context.UserSubjects.AddAsync(userSubject);
                    await _context.SaveChangesAsync();
                }
               

                UserClass userClass = new UserClass
                {
                    ClassId = id,
                    AppUserId = stuId

                };
                await _context.UserClasses.AddAsync(userClass);
                await _context.SaveChangesAsync();
            }
            TempData["Success"] = "Added Student To Class";
            return RedirectToAction(nameof(Index));
        }

      
        public IActionResult SubjectWhoTeacher(int id,int classId)
        {
            
           
                var subjectUserIds = _context.UserSubjects.Where(i => i.SubjectId == id).Select(i => i.AppUserId).ToList();
                var classUserList = _context.UserClasses.Where(x => x.ClassId == classId).Select(x => x.AppUserId).ToList();
                var teacherRoleIds = GetUserIdsWithRole("0be29500-dbd4-4c32-9834-2165fcef59b8");
                var teacherUser = _context.Users.Where(a => a.IsStaus == true &&
                                                                              subjectUserIds.Any(c => c == a.Id) &&
                                                                              teacherRoleIds.Any(c => c == a.Id)
                                                                              && !classUserList.Any(c => c == a.Id)).ToList();
                ViewBag.classId = classId;
            
           
            return View(teacherUser);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubjectWhoTeacher(string TeacherId,int classId)
        {
            UserClass userClass = new UserClass
            {
                AppUserId=TeacherId,
                ClassId=classId
            };
            await _context.UserClasses.AddAsync(userClass);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Teacher Added";
            
            return RedirectToAction(nameof(Detail),new {id=classId });
        }
        public async Task<IActionResult> RemoveThisSubjectTeacherClass(int id, int classId)
        {
            var subjectUserIds = _context.UserSubjects.Where(i => i.SubjectId == id).Select(i => i.AppUserId).ToList();
            var classUserIds = _context.UserClasses.Where(i => i.ClassId == classId).Select(i => i.AppUserId).ToList();
            var userTeacherRoleIds = GetUserIdsWithRole("0be29500-dbd4-4c32-9834-2165fcef59b8");
            var teacherUser = _context.Users.Where(a => a.IsStaus == true &&
                                                                             subjectUserIds.Any(c => c == a.Id) &&
                                                                             userTeacherRoleIds.Any(c => c == a.Id)
                                                                             && classUserIds.Any(c => c == a.Id)).FirstOrDefault();
            if (teacherUser != null)
            {
                var currentSubjectTeacher = _context.UserClasses.Where(i => i.AppUserId == teacherUser.Id && i.ClassId == classId).FirstOrDefault();
                _context.RemoveRange(currentSubjectTeacher);
                await _context.SaveChangesAsync();
                TempData["Error"] = "Teacher Deleted To Class";
                return RedirectToAction(nameof(Detail), new { id = classId });

            }
            
            else
            {
                
                return RedirectToAction(nameof(SubjectWhoTeacher), new { id,classId });
            }

        }

        public async Task<IActionResult> Delete(int id)
        {
            Class room = await _context.Clases.Where(c => c.IsDeleted == false && c.Id == id).FirstOrDefaultAsync();
            var classUserList = _context.Clases.Include(x => x.UserClasses).Select(x=>x.UserClasses.Where(x=>x.ClassId==id));
            var classSubjectList = _context.Clases.Include(x => x.SubjectClasses).Select(x => x.SubjectClasses.Where(x => x.ClassId == id));
            foreach (var item in classUserList)
            {
                _context.UserClasses.RemoveRange(item);
            }
            foreach (var item in classSubjectList)
            {
                _context.SubjectClasses.RemoveRange(item);
            }
            if (room == null) return NotFound();
            room.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> DeleteStudent(string userId,int classId)
        {
            AppUser user = await _context.Users.Where(c => c.Id == userId).FirstOrDefaultAsync();
            var classUserList = _context.Clases.Include(x => x.UserClasses).Select(x => x.UserClasses.Where(x => x.AppUserId == userId)).ToList();
            var userSubjectList = _context.UserSubjects.Where(i => i.AppUserId == userId).ToList();
            if (user == null) return NotFound();
            foreach (var item in classUserList)
            {
                _context.UserClasses.RemoveRange(item);
            }
            foreach (var item in userSubjectList)
            {
                _context.UserSubjects.RemoveRange(item);
            }
            await _context.SaveChangesAsync();
            TempData["Error"] = "Student Deleted To Class";
            return RedirectToAction(nameof(Detail),new {id=classId});
        }
        public async Task<IActionResult> DeleteSubjectThisClass(int subId,int classId)
        {
           
            var classSubject = _context.SubjectClasses.Where(x => x.SubjectId == subId && x.ClassId==classId).ToList();
          
          
            foreach (var item in classSubject)
            {
                _context.SubjectClasses.RemoveRange(item);
            }

            List<string> getClassToUserIds = _context.UserClasses
                                                 .Where(a => a.ClassId == classId)
                                                 .Select(b => b.AppUserId)
                                                 .Distinct()
                                                 .ToList();
            var userTeacherRoleIds = GetUserIdsWithRole("0be29500-dbd4-4c32-9834-2165fcef59b8");
            List<string> getStudentToUserIds = GetUserIdsWithRole("ed233a5e-00c5-4026-9d91-f388f57f7e96");
            var getClassToStudent = _context.Users
                                          .Where(a => getClassToUserIds.Any(c => c == a.Id) && getStudentToUserIds.Any(c => c == a.Id))
                                          .Select(i=>i.Id)
                                          .ToList();
            var getClassToTeacher = _context.Users
                                          .Where(a => getClassToUserIds.Any(c => c == a.Id) && userTeacherRoleIds.Any(c => c == a.Id))
                                          .Select(i => i.Id)
                                          .ToList();
            foreach (var teacherId in getClassToTeacher)
            {
                var thisClassTeacherRela = _context.UserClasses.Where(i => i.AppUserId == teacherId && i.ClassId == classId).ToList();
                foreach (var item in thisClassTeacherRela)
                {
                    _context.UserClasses.RemoveRange(item);
                }
            }
            foreach (var stuId in getClassToStudent)
            {
                var thisClassStudentSubRela = _context.UserSubjects.Where(i => i.AppUserId == stuId && i.SubjectId == subId).ToList();
                foreach (var item in thisClassStudentSubRela)
                {
                    _context.UserSubjects.RemoveRange(item);
                }
            }
            await _context.SaveChangesAsync();
            TempData["Erorr"] = "Deleted Subject To Class";
            return RedirectToAction(nameof(Detail), new {id=classId});
        }
        public IActionResult ClassToSubjectInfo(int id,int classId)
        {
           
            List<string> getTeacherToUserIds = GetUserIdsWithRole("0be29500-dbd4-4c32-9834-2165fcef59b8");
            var classUserList = _context.UserClasses.Where(x => x.ClassId == classId).Select(x=>x.AppUserId).ToList();
            var subjectUserIds = _context.UserSubjects.Where(i => i.SubjectId == id).Select(i => i.AppUserId).ToList();
            var thisSubjectTeacher = _context.Users.Where(a => a.IsStaus == true &&
                                                                         subjectUserIds.Any(c => c == a.Id) &&
                                                                         getTeacherToUserIds.Any(c => c == a.Id)
                                                                         && classUserList.Any(c => c == a.Id)).ToList();
            ViewBag.classId=classId;
            return View(thisSubjectTeacher);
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
