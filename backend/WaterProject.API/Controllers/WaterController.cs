using Microsoft.AspNetCore.Mvc;
using WaterProject.API.Data;

namespace WaterProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WaterController : ControllerBase
    {
        private WaterDbContext _watercontext;
        
        public WaterController(WaterDbContext temp) => _watercontext = temp;

        [HttpGet("AllProjects")]
        public IEnumerable<Project> Get()
        {
            var something = _watercontext.Projects.ToList();
            return something;
        }
        
        [HttpGet("FunctionProjects")]
        public IEnumerable<Project> GetFunctionalProjects()
        {
            var something = _watercontext.Projects.Where(p =>p.ProjectFunctionalityStatus == "Functional").ToList();
            return something;
        }
    }

}