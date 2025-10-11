using WebApplication13.Repositorys.Generics;
using Microsoft.EntityFrameworkCore;
using WebApplication13.ApplicationDataBase;
using WebApplication13.Repositorys.Normal_Repository_s.DepartmentRepo;
using WebApplication13.Repositorys.Normal_Repository_s.EmployeeRepo;
using WebApplication13.Repositorys.Normal_Repository_s.ContractRepo;
using WebApplication13.Repositorys.Normal_Repository_s.ProjectRepo;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("def")));

builder.Services.AddScoped(typeof(iGenericRepo<>), typeof(GenericRepo<>));
builder.Services.AddScoped<iDepartmentRepo, DepartmentRepo>();
builder.Services.AddScoped<iEmployeeRepo, EmployeeRepo>();
builder.Services.AddScoped<iContractRepo, ContractRepo>();
builder.Services.AddScoped<iProjectRepo, ProjectRepo>();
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
