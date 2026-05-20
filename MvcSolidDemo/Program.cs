using MvcSolidDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Thêm dịch vụ MVC vào ứng dụng
builder.Services.AddControllersWithViews();

// --- ĐĂNG KÝ DEPENDENCY INJECTION (DI) TẠI ĐÂY ---
// Hiện tại đang chọn chính sách giảm giá xả kho ClearanceDiscount (giảm 20%)
builder.Services.AddTransient<IDiscountStrategy, ClearanceDiscount>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Cấu hình Route mặc định để khi bật web lên là vào ngay trang sản phẩm
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.Run();