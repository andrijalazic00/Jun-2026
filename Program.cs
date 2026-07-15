var builder = WebApplication.CreateBuilder(args);

//Add services to the container.
builder.Services.AddDbContext<WebContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("WebConnection"));
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("CORS", policy =>
    {
        policy.AllowAnyMethod()
               .AllowAnyHeader()
               .WithOrigins("http://localhost:5500",
                                 "https://localhost:5500",
                                 "http://127.0.0.1:5500",
                                 "https://127.0.0.1:5500");
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1");
    });
}

app.UseCors("CORS");
app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();


app.Run();

