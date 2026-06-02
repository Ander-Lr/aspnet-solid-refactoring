using SolidShopDemo.Repositories;
using SolidShopDemo.Services;
using SolidShopDemo.Payments;
using SolidShopDemo.Notifications;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Repositories (Singleton to keep the in-memory static list state if needed, though static list is global anyway)
builder.Services.AddSingleton<IOrderRepository, FakeOrderRepository>();

// Services
builder.Services.AddTransient<IValidationService, ValidationService>();
builder.Services.AddTransient<ILoggerService, ConsoleLoggerService>();

// Payments
builder.Services.AddTransient<IPaymentMethod, VisaPaymentService>();
builder.Services.AddTransient<IPaymentMethod, PaypalPaymentService>();
builder.Services.AddTransient<IPaymentMethod, TransferPaymentService>();
builder.Services.AddTransient<IPaymentService, PaymentService>();

// Notifications
builder.Services.AddTransient<INotificationSender, EmailNotification>();
builder.Services.AddTransient<INotificationSender, SmsNotification>();
builder.Services.AddTransient<INotificationService, NotificationService>();

// Main Service
builder.Services.AddTransient<OrderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
