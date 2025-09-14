using Tasks5And6.Data;

namespace Tasks5And6.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BaseController<TEntity> : ControllerBase
    where TEntity : class
{
    const int maxEntityCount = 15;
    protected readonly StudentsAffairsDbContext _studentsAffairsDbContext;
    public BaseController(StudentsAffairsDbContext studentsAffairsDbContext)
    {
        _studentsAffairsDbContext = studentsAffairsDbContext;

        if (_studentsAffairsDbContext.Set<TEntity>().Any())
            return;

        Stopwatch stopwatch = Stopwatch.StartNew();

        Task.Run(async () => await Fill(maxEntityCount)).GetAwaiter().GetResult();

        stopwatch.Stop();

        Console.WriteLine($"Filling entities took {stopwatch.Elapsed.TotalMilliseconds} ms.");
    }
    private async Task Fill(int desiredCount)
    {
        for (int i = 1; i <= desiredCount; ++i)
        {
            TEntity entity = Activator.CreateInstance<TEntity>()!;

            typeof(TEntity).GetProperty("Name")!.SetValue(entity, $"TEntity{i}");
            typeof(TEntity).GetProperty("Age")!.SetValue(entity, (byte)(i + 30));
            typeof(TEntity).GetProperty("Mobile")!.SetValue(entity, $"012784512{i}");

            await _studentsAffairsDbContext.Set<TEntity>().AddAsync(entity);
        }

        await _studentsAffairsDbContext.SaveChangesAsync();
    }

    private async Task FillOneAtATime(int desiredCount)
    {
        for (int i = 1; i <= desiredCount; ++i)
        {
            TEntity entity = Activator.CreateInstance<TEntity>()!;

            typeof(TEntity).GetProperty("Name")!.SetValue(entity, $"TEntity{i}");
            typeof(TEntity).GetProperty("Age")!.SetValue(entity, (byte)(i + 30));
            typeof(TEntity).GetProperty("Mobile")!.SetValue(entity, $"012784512{i}");

            await _studentsAffairsDbContext.Set<TEntity>().AddAsync(entity);

            await _studentsAffairsDbContext.SaveChangesAsync();
        }
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<TEntity>>> GetAll() =>
        Ok(await _studentsAffairsDbContext.Set<TEntity>().AsNoTracking().ToListAsync());


    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public virtual async Task<ActionResult<TEntity>> GetById([FromRoute] int id)
    {
        TEntity? entity = await _studentsAffairsDbContext.Set<TEntity>().FindAsync(id);

        return entity is not null ? Ok(entity) : NotFound();
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public virtual async Task<ActionResult> Post([FromBody] TEntity createEntityRequest)
    {
        if (_studentsAffairsDbContext.Set<TEntity>()
            .Any(e => EF.Property<string>(e, "Name") == EF.Property<string>(createEntityRequest, "Name")))
            return Conflict($"Entity with name '{EF.Property<string>(createEntityRequest, "Name")}' already exists.");

        await _studentsAffairsDbContext.Set<TEntity>().AddAsync(createEntityRequest);
        await _studentsAffairsDbContext.SaveChangesAsync();

        return Created();
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public virtual async Task<ActionResult> Update([FromRoute] int id, [FromBody] TEntity updateEntityRequest)
    {
        TEntity? entity = await _studentsAffairsDbContext.Set<TEntity>().FindAsync(id);

        if (entity is null)
            return NotFound();
        if (await _studentsAffairsDbContext.Set<TEntity>()
            .FirstOrDefaultAsync(e => EF.Property<string>(e, "Name") == EF.Property<string>(updateEntityRequest, "Name") && EF.Property<int>(e, "Id") != id) is not null)
            return Conflict($"Entity with name '{EF.Property<string>(updateEntityRequest, "Name")}' already exists.");

        foreach (PropertyInfo propertyInfo in typeof(TEntity).GetProperties())
        {
            if (propertyInfo.Name == "Id")
                continue;

            object updatedValue = propertyInfo.GetValue(updateEntityRequest)!;
            propertyInfo.SetValue(entity, updatedValue);
        }

        await _studentsAffairsDbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public virtual async Task<ActionResult> Delete([FromRoute] int id)
    {
        return await _studentsAffairsDbContext.Set<TEntity>()
            .Where(e => EF.Property<int>(e, "Id") == id)
            .ExecuteDeleteAsync()
            > 0 ? NoContent() : NotFound();
    }
}
