WebApplicationBuilder? builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<StudentsAffairsDbContext>(options => options
                .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
                .EnableServiceProviderCaching()
                .EnableDetailedErrors()
                .EnableThreadSafetyChecks());

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

const string corsPolicy = "allowAllOrigins";
builder.Services
       .AddCors(corsOptions => corsOptions
       .AddPolicy(corsPolicy , corsPlicyBuilder => corsPlicyBuilder
       .AllowAnyOrigin()
       .AllowAnyHeader()
       .AllowAnyMethod()));

WebApplication? webApplication = builder.Build();

webApplication.UseCors(corsPolicy);

// Configure the HTTP request pipeline.
if (webApplication.Environment.IsDevelopment())
{
    webApplication.UseSwagger();
    webApplication.UseSwaggerUI();
}

webApplication.UseHttpsRedirection();

webApplication.UseAuthorization();

webApplication.MapControllers();

webApplication.Run();
