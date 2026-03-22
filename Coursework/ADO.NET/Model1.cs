using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Coursework.ADO.NET
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model1")
        {
        }

        public virtual DbSet<Applications> Applications { get; set; }
        public virtual DbSet<Branches> Branches { get; set; }
        public virtual DbSet<ProblemCategories> ProblemCategories { get; set; }
        public virtual DbSet<ProblemSeverities> ProblemSeverities { get; set; }
        public virtual DbSet<Roles> Roles { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branches>()
                .HasMany(e => e.Applications)
                .WithRequired(e => e.Branches)
                .HasForeignKey(e => e.BranchId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Branches>()
                .HasMany(e => e.Users)
                .WithRequired(e => e.Branches)
                .HasForeignKey(e => e.BranchId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProblemCategories>()
                .HasMany(e => e.Applications)
                .WithRequired(e => e.ProblemCategories)
                .HasForeignKey(e => e.CategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProblemSeverities>()
                .HasMany(e => e.Applications)
                .WithRequired(e => e.ProblemSeverities)
                .HasForeignKey(e => e.SeverityId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Roles>()
                .HasMany(e => e.Applications)
                .WithRequired(e => e.Roles)
                .HasForeignKey(e => e.RoleId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Roles>()
                .HasMany(e => e.Users)
                .WithRequired(e => e.Roles)
                .HasForeignKey(e => e.RoleId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users>()
                .Property(e => e.Gender)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.Applications)
                .WithRequired(e => e.Users)
                .HasForeignKey(e => e.UserId)
                .WillCascadeOnDelete(false);
        }
    }
}
