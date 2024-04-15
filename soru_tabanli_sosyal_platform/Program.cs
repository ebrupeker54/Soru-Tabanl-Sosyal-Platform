using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Data;
using soru_tabanli_sosyal_platform.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DataContext>(options =>
    options.UseNpgsql(connectionString)); // PostgreSQL baðlantýsý burada yapýlandýrýlýr


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<CommentService>();
builder.Services.AddScoped<QuestionService>();
builder.Services.AddScoped<UserContextService>();
builder.Services.AddScoped<JobService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<LoginService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

//CORS politikalarý
app.UseCors(options =>
{
    options.WithOrigins("http://localhost:4200") // Angular uygulamanýzýn kök URL'sini buraya ekleyin
           .AllowAnyHeader()
           .AllowAnyMethod()
           .AllowCredentials();
});

app.MapControllers();

app.Run();
