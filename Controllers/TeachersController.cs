using Tasks5And6.Data;
using Tasks5And6.Models;

namespace Tasks5And6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachersController : BaseController<Teacher>
{
    public TeachersController(StudentsAffairsDbContext studentsAffairsDbContext) 
        : base(studentsAffairsDbContext)
    {
    }
}
