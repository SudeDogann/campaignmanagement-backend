using Agate.Application.Interfaces;
using Agate.Application.Services;
using Agate.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AgateDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ICampaignService, CampaignService>();
builder.Services.AddScoped<IStaffAssignmentService, StaffAssignmentService>();
builder.Services.AddScoped<IClientContactService, ClientContactService>();
builder.Services.AddScoped<ICampaignPaymentService, CampaignPaymentService>();
builder.Services.AddScoped<IAdvertService, AdvertService>();
builder.Services.AddScoped<IConceptNoteService, ConceptNoteService>();
builder.Services.AddScoped<IStaffGradeService, StaffGradeService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();

app.MapControllers();

app.Run();
