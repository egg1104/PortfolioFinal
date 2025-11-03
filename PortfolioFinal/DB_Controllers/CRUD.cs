using PortfolioFinal.DB;

namespace PortfolioFinal.DB_Controllers
{
    public class CRUD
    {
        private readonly ILogger<CRUD> _logger;
        //DbCon field
        readonly DbCon _db;
        //DI DbCon into constructor
        public CRUD(DbCon db, ILogger<CRUD> logger)
        {
            _db = db;
            _logger = logger;
        }

        // Creating a object of Projects class
        public WebSite PJ = new WebSite();

        // create method to add entity to database
        public void CreateEntity(WebSite project)
        {
            try
            {
                _db.WebSites.Add(project);
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a WebSite entity In CRUD Class.");
                throw;

            }
        }

        // read method to get all entitys from database
        public List<WebSite> ReadEntitys()
        {
            try
            {
                return _db.WebSites.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Occured While trying to read data from database In CRUD Class");
                throw;
            }

        }

        // read method to get a single entity from database by id
        public WebSite? ReadSingleEntity(int id)
        {
            try
            {
                return _db.WebSites.FirstOrDefault(p => p.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Occured while trying to read single entity from database in CRUD Class");
                throw;
            }
        }

        // update method to modify entity in database
        public string UpdateEntity(int Id, WebSite project)
        {
            try
            {

                if (Id != project.Id)
                {
                    return "Error: Provided Id does not match the project's Id.";
                }
                var existingProject = _db.WebSites.FirstOrDefault(p => p.Id == Id);
                if (existingProject == null)
                {
                    return "Error: Project not found.";
                }
                existingProject.name = project.name;
                existingProject.Image = project.Image;
                existingProject.Description = project.Description;
                existingProject.Category = project.Category;
                _db.SaveChanges();
                return "Success: Project updated.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured While trying to update entity in CRUD Class");
                throw;
            }
        }


        // delete method to remove entity from database
        public string DeleteEntity(int Id, WebSite project)
        {
            try
            {


                if (Id != project.Id)
                {
                    return "Error: Provided Id does not match the project's Id.";
                }

                _db.WebSites.Remove(project);
                _db.SaveChanges();
                return "Success: Project removed.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Occured while trying to delete entity in CRUD Class");
                throw;
            }
        }
    }
}

