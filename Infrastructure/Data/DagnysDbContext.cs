using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class DagnysDbContext(DbContextOptions options) : DbContext(options)
{
}
