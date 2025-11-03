using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PortfolioFinal.DB;
using PortfolioFinal.DB_Controllers;

namespace PortfolioFinal.Pages
{
    public class ProjectAModel : PageModel
    {
        // create a instance of logger
        private readonly ILogger<IndexModel> _logger;
        //Adding DB Context
        private readonly DbCon _Context;

        // Adding CRUD operations
        private readonly CRUD _Crud;

        //DI DbCon into constructor
        public ProjectAModel(DbCon context, CRUD crud, ILogger<IndexModel> logger)
        {
            _Context = context;
            _Crud = crud;
            _logger = logger;
        }

        //Binding WebSite to the form
        [BindProperty]
        public WebSite PJ { get; set; } = new WebSite();

        [BindProperty]
        public IFormFile? UploadedImage { get; set; }

        [BindProperty]
        public IFormFile? UploadedImage2 { get; set; }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAdd()
        {
            if (!ModelState.IsValid)
            {
                // Model is invalid, redisplay the form with validation errors
                return Page();
            }
            try
            {
                // Save uploaded image to Supplement.Image as byte[]
                if (UploadedImage != null && UploadedImage.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await UploadedImage.CopyToAsync(memoryStream);
                        PJ.Image = memoryStream.ToArray();
                    }
                    if (UploadedImage2 != null && UploadedImage2.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await UploadedImage2.CopyToAsync(memoryStream);
                            PJ.Image2 = memoryStream.ToArray();
                        }
                    }
                }
                _Crud.CreateEntity(PJ);
                return RedirectToPage("/ProjectA");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding project");
                ModelState.AddModelError(string.Empty, "An error occurred while adding the project.");
                return Page();
            }

        }

        public IActionResult OnPostUpdate()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var result = _Crud.UpdateEntity(PJ.Id, PJ);
                return RedirectToPage("/ProjectA");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project");
                ModelState.AddModelError(string.Empty, "An error occurred while updating the project.");
                return Page();
            }

        }

        public IActionResult OnPostDelete()
        {



            try
            {
                var result = _Crud.DeleteEntity(PJ.Id, PJ);
                return RedirectToPage("/ProjectA");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project");
                ModelState.AddModelError(string.Empty, "An error occurred while deleting the project.");
                return Page();
            }
        }

    }
}

