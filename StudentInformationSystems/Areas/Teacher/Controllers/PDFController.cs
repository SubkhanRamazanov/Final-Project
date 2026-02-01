using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SIS.Business.Implementations.Utilities.File;
using SIS.Business.ViewModel;
using SIS.Core.Entities;
using SIS.Data.DAL;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace StudentInformationSystems.Areas.Teacher.Controllers
{
    [Area("Teacher")]
    [Authorize(Roles ="Teacher,Admin")]

    public class PDFController : Controller
    {
        private readonly SISDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public PDFController(SISDbContext context, UserManager<AppUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }
        public async Task<IActionResult> Index(int classId)
        {
            ViewBag.classId = classId;
            var currentUser = await _userManager.GetUserAsync(User);
            var subjectId = _context.UserSubjects.Where(i => i.AppUserId == currentUser.Id).Select(i => i.Subject.Id).FirstOrDefault();
            var Pdfs = _context.Pdfs.Where(i => i.IsDeleted == false && i.ClassId == classId && i.SubjectId == subjectId).ToList();
            return View(Pdfs);
        }
        public IActionResult Upload()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(PdfVM pdfUpload, int classId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var subjectId = _context.UserSubjects.Where(i => i.AppUserId == currentUser.Id).Select(i => i.Subject.Id).FirstOrDefault();
            if (!ModelState.IsValid) return View();
            if (!ModelState.IsValid) return View(pdfUpload);
            if (ModelState["PdfDoc"].ValidationState == ModelValidationState.Invalid) return View();

            if (!pdfUpload.PdfDoc.CheckFileSize(10000))
            {
                ModelState.AddModelError("Photo", "Secilmis faylin Olcusu boyukdur!");
                return View();
            }
            string fileName = await pdfUpload.PdfDoc.SaveFile(_env.WebRootPath, "assets","document");

            Pdf newFile = new Pdf
            {
                Title = pdfUpload.Title,

                UrlPdf = fileName,
                ClassId= classId,
                SubjectId=subjectId

            };
            await _context.Pdfs.AddAsync(newFile);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Successfully uploaded";

            return RedirectToAction("Index", new {classId=classId} );

        }
        [HttpGet]
        public IActionResult DownloadPdf(int id)
        {

            var pdfUrl = _context.Pdfs.Where(i => i.Id == id).Select(i => i.UrlPdf).FirstOrDefault();

            string resultPath = Path.Combine("assets","document", pdfUrl);
            var path = Path.Combine(_env.WebRootPath, resultPath);
            var download = new FileStream(path, FileMode.Open);
            return File(download, "assets/document", pdfUrl);
        }
        public IActionResult Delete(int id,int classId)
        {

            var pdfUrl = _context.Pdfs.FirstOrDefault(i => i.Id == id);
            _context.Remove(pdfUrl);
            _context.SaveChanges();
            TempData["Error"] = "File deleted";
           return RedirectToAction("Index", new { classId=classId } );
        }
        public IActionResult Update()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdatePdfVM updatePdf, int classId,int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var subjectId = _context.UserSubjects.Where(i => i.AppUserId == currentUser.Id).Select(i => i.Subject.Id).FirstOrDefault();
           var currentPdf = _context.Pdfs.FirstOrDefault(x => x.Id == id);
            if (currentPdf == null) return NotFound();
            
            if (!ModelState.IsValid) return View();
            if (!ModelState.IsValid) return View(updatePdf);
           
            if (updatePdf.PdfDoc!=null && updatePdf.Title!=null )
            {
                if (ModelState["PdfDoc"].ValidationState == ModelValidationState.Invalid) return View();
                if (!updatePdf.PdfDoc.CheckFileSize(10000))
                {
                    ModelState.AddModelError("Photo", "Secilmis faylin Olcusu boyukdur!");
                    return View();
                }
                string fileName = await updatePdf.PdfDoc.SaveFile(_env.WebRootPath, "assets", "document");

                currentPdf.Title=updatePdf.Title;
                currentPdf.UrlPdf=fileName;
                _context.Pdfs.Update(currentPdf);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Successfully updated";
            }
            else if(updatePdf.PdfDoc != null && updatePdf.Title == null)
            {
                if (ModelState["PdfDoc"].ValidationState == ModelValidationState.Invalid) return View();
                if (!updatePdf.PdfDoc.CheckFileSize(10000))
                {
                    ModelState.AddModelError("Photo", "Secilmis faylin Olcusu boyukdur!");
                    return View();
                }
                string fileName = await updatePdf.PdfDoc.SaveFile(_env.WebRootPath, "assets", "document");
                currentPdf.UrlPdf = fileName;
                _context.Pdfs.Update(currentPdf);
                await _context.SaveChangesAsync();
                TempData["Success"] = "PDF file updated";
            }
            else if(updatePdf.PdfDoc == null && updatePdf.Title != null)
            {
                currentPdf.Title = updatePdf.Title;
                _context.Pdfs.Update(currentPdf);
                await _context.SaveChangesAsync();
                TempData["Success"] = "PDF title Update";
            }
            else
            {
                TempData["Warning"] = "There is no change";
            }

            
            return RedirectToAction("Index", new { classId = classId });

        }
    }
}
