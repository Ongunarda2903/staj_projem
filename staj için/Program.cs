using Microsoft.EntityFrameworkCore;
using staj_için.BussinessLayer.Repositories;
using staj_için.BussinessLayer.Services;
using staj_için.Data;
using staj_için.DataAccesLayer.Repositories;
using staj_için.DataAccesLayer.Services;
using staj_için.DataAccessLayer.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProjectDAL,ProjectDAL>();
builder.Services.AddScoped<IProjectBL,ProjectBL>();

builder.Services.AddScoped<IMentorDAL, MentorDAL>();
builder.Services.AddScoped<IMentorBL, MentorBL>();
    

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
