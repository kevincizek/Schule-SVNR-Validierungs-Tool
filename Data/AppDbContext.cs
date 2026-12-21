using Microsoft.EntityFrameworkCore;
using SVNRValidierungsTool.Models;

namespace SVNRValidierungsTool.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<SvnrValidation> SvnrValidations => Set<SvnrValidation>();
}