using ELP_BussinessLogic.Configuration;
using ELP_BussinessLogic.IService;
using ELP_BussinessLogic.IService.Service;
using ELP_BussinessLogic.MappingProfile;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

//Add Config for GCS
var gcsConfig = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "Config"))
            .AddJsonFile("GCSsettings.json", optional: true, reloadOnChange: true)
            .Build()
            .Get<GCSConfiguration>();
builder.Services.Configure<GCSConfiguration>(options =>
{
    options.GCPStorageAuthFile = Path.Combine(Directory.GetCurrentDirectory(), "Config", "elp-capstone-a14ad849d21e.json");
    options.LessonPlanBucket = gcsConfig.LessonPlanBucket;
    options.SubjectPlanBucket = gcsConfig.SubjectPlanBucket;
    options.DepartmentPlanBucket = gcsConfig.DepartmentPlanBucket;
    options.ScormStaticSiteBucket = gcsConfig.ScormStaticSiteBucket;
    options.ZipLessonPlanBucket = gcsConfig.ZipLessonPlanBucket;
});

//Authentication
var jwtConfig = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "Config"))
            .AddJsonFile("JWTConfig.json")
            .Build();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtConfig["Jwt:Issuer"],
            ValidAudience = jwtConfig["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig["Jwt:Key"]))
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Principal", policy => policy.RequireClaim("Principal", "1"));
    options.AddPolicy("HeadOfDepartment", policy => policy.RequireClaim("HeadOfDepartment", "2"));
    options.AddPolicy("Teacher", policy => policy.RequireClaim("Teacher", "3"));
    options.AddPolicy("Administrator", policy => policy.RequireClaim("Administrator", "4"));
});
//DbContext
builder.Services.AddDbContext<ElpCapstoneContext>();

//Singleton DI
builder.Services.AddSingleton<IClassesService, ClassesService>();
builder.Services.AddSingleton<IDepartmentService, DepartmentService>();
builder.Services.AddSingleton<IDistrictService, DistrictService>();
builder.Services.AddSingleton<ILessonPlanService, LessonPlanService>();
builder.Services.AddSingleton<ILessonService, LessonService>();
builder.Services.AddSingleton<INotificationService, NotificationService>();
builder.Services.AddSingleton<IProvinceService, ProvinceService>();
builder.Services.AddSingleton<ISchoolService, SchoolService>();
builder.Services.AddSingleton<ISemesterService, SemesterService>();
builder.Services.AddSingleton<ISessionService, SessionService>();
builder.Services.AddSingleton<ISubjectService, SubjectService>();
builder.Services.AddSingleton<ITeachingInformationService, TeachingInformationService>();
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<IUserRoleService, UserRoleService>();
builder.Services.AddSingleton<IGCSService, GCSService>();
builder.Services.AddSingleton<ISubjectPlanService, SubjectPlanService>();
builder.Services.AddSingleton<IDepartmentPlanService, DepartmentPlanService>();
builder.Services.AddSingleton<ISubjectOverall, SubjectOverallService>();

builder.Services.AddSingleton<ClassesDAO>();
builder.Services.AddSingleton<DepartmentDAO>();
builder.Services.AddSingleton<DistrictDAO>();
builder.Services.AddSingleton<LessonDAO>();
builder.Services.AddSingleton<LessonPlanDAO>();
builder.Services.AddSingleton<NotificationDAO>();
builder.Services.AddSingleton<ProvinceDAO>();
builder.Services.AddSingleton<RoleDAO>();
builder.Services.AddSingleton<SchoolDAO>();
builder.Services.AddSingleton<SemesterDAO>();
builder.Services.AddSingleton<SessionDAO>();
builder.Services.AddSingleton<SubjectDAO>();
builder.Services.AddSingleton<TeachingInformationDAO>();
builder.Services.AddSingleton<UserDAO>();
builder.Services.AddSingleton<UserRoleDAO>();
builder.Services.AddSingleton<SubjectPlanDAO>();
builder.Services.AddSingleton<DepartmentPlanDAO>();
builder.Services.AddSingleton<SubjectInOverallProgramDAO>();

builder.Services.AddCors();
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("CorsPolicy", build => build.AllowAnyMethod()
//        .AllowAnyHeader().AllowCredentials().SetIsOriginAllowed(hostName => true).Build());
//});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors(builder =>
{
    builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
});
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();