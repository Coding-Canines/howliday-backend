using Microsoft.EntityFrameworkCore;

namespace Howliday
{
    public class HowlidayDbContext : DbContext
    {
        public HowlidayDbContext(DbContextOptions<HowlidayDbContext> options) : base(options)
        {

        }
    }
}
