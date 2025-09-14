using Tasks5And6.Data;
using Tasks5And6.Models;

namespace Tasks5And6.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DoctorsController : BaseController<Doctor>
{
    public DoctorsController(StudentsAffairsDbContext studentsAffairsDbContext) 
        : base(studentsAffairsDbContext)
    {
    }
}
