using Tasks5And6.Data;
using Tasks5And6.Models;

namespace Tasks5And6.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ApplicantsController : BaseController<Applicant>
{
    public ApplicantsController(StudentsAffairsDbContext studentsAffairsDbContext) 
        : base(studentsAffairsDbContext)
    {
    }
}
