using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace StudyDemo.EntityFrameworkCore
{
    public static class StudyDemoDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<StudyDemoDbContext> builder, string connectionString)
        {
            builder.UseSqlServer(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<StudyDemoDbContext> builder, DbConnection connection)
        {
            builder.UseSqlServer(connection);
        }
    }
}