using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIS.Business.ViewModel;
using SIS.Core.Entities;
using SIS.Data.DAL;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace StudentInformationSystems.Controllers
{
    public class SubjectController : Controller
    {
        private readonly SISDbContext _context;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IWebHostEnvironment _env;

        public SubjectController(SISDbContext context,
                               UserManager<AppUser> userManager,
                               SignInManager<AppUser> signInManager,
                               RoleManager<IdentityRole> roleManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var user = _context.UserSubjects.Where(i => i.AppUserId == currentUser.Id).Include(i => i.Subject);
            return View(user);
        }
        public async Task<IActionResult> Pdf(int subId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var classId = _context.UserClasses.Where(i => i.AppUserId == currentUser.Id).Select(i=>i.ClassId).FirstOrDefault();
            var Pdfs = _context.Pdfs.Where(i => i.IsDeleted == false && i.ClassId == classId && i.SubjectId == subId).ToList();
            return View(Pdfs);
        }

        [HttpGet]
        public IActionResult DownloadPdf(int id)
        {

            var pdfUrl = _context.Pdfs.Where(i => i.Id == id).Select(i => i.UrlPdf).FirstOrDefault();

            string resultPath = Path.Combine("assets", "document", pdfUrl);
            var path = Path.Combine(_env.WebRootPath, resultPath);
            var download = new FileStream(path, FileMode.Open);
            
            return File(download, "assets/document", pdfUrl);
           
        }
        public async Task<IActionResult> GetLessonEvaluation(int subId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var lessons = await _context.Lesson.Where(s => s.AppUserId == currentUser.Id && s.SubjectId == subId ).Include(i=>i.LessonType).ToListAsync();
            return View(lessons);
        }
        public async Task<IActionResult> GetExamsEvaluation(int subId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var lessons = await _context.Lesson.Where(s => s.AppUserId == currentUser.Id && s.SubjectId == subId).Include(i => i.LessonType).ToListAsync();
            return View(lessons);
        }
        public async Task<IActionResult> ChartForStudent()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            List<ChartStudentStatistics> subAndResult = new List<ChartStudentStatistics>();
            var subjects = _context.UserSubjects.Where(i => i.AppUserId == currentUser.Id).Select(i => i.Subject).ToList();
            foreach (var sub in subjects)
            {
                int? result = 0;
                int? i = 0;
                int a = 0;
                var subjectLessons = _context.Lesson.Where(i => i.AppUserId == currentUser.Id && i.SubjectId == sub.Id ).Include(i=>i.LessonType).ToList();
                foreach (var lesson in subjectLessons)
                {
                    if (lesson.LessonType.Name=="Exam")
                    {
                        i += lesson.Point;
                        a++;
                    }
                   

                }
                if (a > 0)
                {
                    result = i / a;
                }
                else { result = 0; }


                subAndResult.Add(new ChartStudentStatistics()
                {
                    Subname = sub.Name,
                    Fresult = result
                });

            }
           
            return View(subAndResult);
        }


        
    }
}
