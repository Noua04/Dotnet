using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var admin = await context.Admins.FirstOrDefaultAsync(a => a.Username == "admin");

    if (admin != null)
    {
        var hasher = new PasswordHasher<Admin>();
        admin.PasswordHash = hasher.HashPassword(admin, "admin123");
        await context.SaveChangesAsync();
    }
}
