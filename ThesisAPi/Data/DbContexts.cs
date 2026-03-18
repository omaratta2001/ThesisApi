using Microsoft.EntityFrameworkCore;
using ThesisAPi.Models;

namespace ThesisAPi.Data
{
    public class DbContexts : DbContext
    {
        public DbContexts()
        {

        }
        public DbContexts(DbContextOptions<DbContexts> options) : base(options)
        {

        }

        public DbSet<Thesis> Thesises { get; set; }
        public DbSet<FacultyMember> FacultyMembers { get; set; }
        public DbSet<Supervision> Supervisions { get; set; }
        public DbSet<Discussion> Discussions { get; set; }
        public DbSet<Committee> Committees { get; set; }
    }
}
