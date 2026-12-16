global using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public  class SylabusDBContext : DbContext
    {
        public DbSet<Unit> Units { get; set; }
        public DbSet<SubUnit> SubUnits { get; set; }

        public DbSet<Subject> Subjects { get; set; }

        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            if (Environment.UserName == "mora2")
                optionsBuilder.UseSqlServer(@"Data Source=SQL-KITOTBB\TICHNUT;Initial Catalog=TeacherDiaryDB_Tehila_5787;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");
            else         
                optionsBuilder.UseSqlServer(@"Data Source=MIRIAM-HP;Initial Catalog=SylabusDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Members" );

            });

            //// סדר ההוספה לא משנה, EF Core מסדר לפי תלויות
            //modelBuilder.Entity<User >().HasData(
            //    new User { Id = 1, Name = "דוד כהן" },
            //    new User { Id = 2, Name = "יוסף לוי" },
            //    new User { Id = 3, Name = "משה פרידמן" }
            //);

        }
    }
}
