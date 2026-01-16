using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using wardrobeR.DBservice;

namespace wardrobeR.ExtensionMethods
{
    public static class MigrationExtensions
    {
        public static void ApplyMigration(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();

            using ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            context.Database.Migrate();
        }
    }
}
