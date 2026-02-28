using Microsoft.EntityFrameworkCore;
namespace DbOperationWithEFCoreApp.Data
{
    public class AppDbContext : DbContext

    {
        public AppDbContext(AppDbContext<AppContext> options): base(options)
        {
            
        }
    }
}
