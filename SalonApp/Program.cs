using DAL;
using Entities;
using SalonApp.Components;
using Services.IServices;
using Services.Services;
using SQLitePCL;

// Alias the concrete service implementation to avoid ambiguity
using InvoiceServiceImpl = Services.Services.InvoiceService;

var builder = WebApplication.CreateBuilder(args);

// ===============================
//        REGISTER SERVICES
// ===============================
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// CHANGE THIS LINE TO SINGULAR:
builder.Services.AddScoped<ISalonServices, SalonService>();  // SINGULAR

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ICategory, CategoryService>();
builder.Services.AddScoped<ISubCategory, SubCategoryService>();
builder.Services.AddScoped<ISalonRateList, SalonRateListService>();
builder.Services.AddScoped<IPaymentService, PaymentServise>();
builder.Services.AddScoped<InvoiceDAL>();
builder.Services.AddScoped<InvoiceServiceDAL>();

// Use the aliased implementation type to disambiguate
builder.Services.AddScoped<IInvoiceService, InvoiceServiceImpl>();

Batteries_V2.Init();

var app = builder.Build();

// ===============================
//        MIDDLEWARE PIPELINE
// ===============================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Razor root
app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

// ===============================
//        RUN THE APP
// ===============================
app.Run();