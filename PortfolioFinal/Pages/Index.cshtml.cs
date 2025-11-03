using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PortfolioFinal.DB;

namespace PortfolioFinal.Pages
{

    public class IndexModel : PageModel
    {
        // create a instance of logger
        private readonly ILogger<IndexModel> _logger;

        //creat a instance of DbCon
        private readonly DbCon _Context;


        public IndexModel(ILogger<IndexModel> logger, DbCon context)
        {
            _logger = logger;
            _Context = context;

        }

        //Creating a list Of WebSite to display all the records
        public List<WebSite> Project { get; set; } = new List<WebSite>();



        public IActionResult OnGet()
        {


            Project = _Context.WebSites.ToList();
            return Page();




        }
    }
}
