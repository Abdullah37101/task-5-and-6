namespace Tasks5And6.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentsController(StudentsAffairsDbContext studentsAffairsDbContext) : 
    ControllerBase
{
    private readonly StudentsAffairsDbContext _studentsAffairsDbContext = 
        studentsAffairsDbContext;

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<StudentResponse>>> GetAll() =>
        Ok(await _studentsAffairsDbContext.Students.AsNoTracking()
            .ProjectToType<StudentResponse>()
            .ToListAsync());

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentResponse>> GetById([FromRoute] int id)
    {
        Student? student = await _studentsAffairsDbContext.Students.FindAsync(id);

        return student is not null ? Ok(student.Adapt<StudentResponse>()) : NotFound();
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Post([FromBody] CreateStudentRequest createStudentRequest)
    {
        if (await _studentsAffairsDbContext.Students.AnyAsync(s => s.Name == createStudentRequest.Name))
            return Conflict($"Student with name '{createStudentRequest.Name}' already exists.");

        await _studentsAffairsDbContext.Students.AddAsync(createStudentRequest
            .Adapt<Student>());
        await _studentsAffairsDbContext.SaveChangesAsync();

        return Created();
    }


    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Update([FromRoute] int id, 
        [FromBody] UpdateStudentRequest updateStudentRequest)
    {
        if (!await _studentsAffairsDbContext.Students.AnyAsync(s => s.Id == id))
            return NotFound();

        if (await _studentsAffairsDbContext.Students
            .AnyAsync(s => s.Name == updateStudentRequest.Name && s.Id != id))
            return Conflict($"Student with name '{updateStudentRequest.Name}' already exists.");


        return await _studentsAffairsDbContext.Students.Where(s => s.Id == id).ExecuteUpdateAsync(s => s
        .SetProperty(s => s.Name, updateStudentRequest.Name)
        .SetProperty(s => s.Age, updateStudentRequest.Age)
        .SetProperty(s => s.Mobile, updateStudentRequest.Mobile))
            > 0 ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete([FromRoute] int id) =>
        await _studentsAffairsDbContext.Students.Where(s => s.Id == id).ExecuteDeleteAsync() 
            > 0 ? NoContent() : NotFound();
}
