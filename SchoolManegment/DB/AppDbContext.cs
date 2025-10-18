using Microsoft.EntityFrameworkCore;
using SchoolManegment.Models;

namespace SchoolManegment.DB
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions op) : base(op)
        {

        }

        public DbSet<Student> students { get; set; }

        public DbSet<Teacher> teachers { get; set; }
        public DbSet<Profille> profilles { get; set; }
        public DbSet<Classs> classses { get; set; }
        public DbSet<Subject> subjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasOne(x => x.classs).WithMany(x => x.students)
                .HasForeignKey(x => x.ClassId);

            modelBuilder.Entity<Student>().HasMany(x => x.Subjects).WithMany(x => x.students);


            modelBuilder.Entity<Teacher>().HasMany(x => x.Classses).WithOne(x => x.teacher).HasForeignKey(x => x.TeacherId);



            modelBuilder.Entity<Profille>().HasOne(x => x.Student)
                                           .WithOne(x => x.Profille)
                                           .HasForeignKey<Profille>(x => x.StudentId);



            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Omar", Email = " omar@gmail.com", Phone = "09821938", ClassId = 1 },
                new Student { Id = 2, Name = "amr", Email = " amr@gmail.com", Phone = "8862372", ClassId = 1 },
                new Student { Id = 3, Name = "nbcmsc", Email = " klsad@gmail.com", Phone = "46738264", ClassId = 2 }

                );
            modelBuilder.Entity<Teacher>().HasData(
                new Teacher { Id = 1, Name = "sara", Email = "Sara@gmail.com", Specialization = "jhdflsf hds" },
                                new Teacher { Id = 2, Name = "sarahh", Email = "Sara@gmail.com", Specialization = "jhdflsf hds" },
                new Teacher { Id = 3, Name = "saraaaaaaaaaaa", Email = "Sara@gmail.com", Specialization = "jhdflsf hds" }

                );
            modelBuilder.Entity<Classs>().HasData(
                new Classs { Id = 1, Name = " S1", Grede = "Senior", Capacity = 20, TeacherId = 1 },
                  new Classs { Id = 2, Name = " S2", Grede = "Senior", Capacity = 20, TeacherId = 3 },
                new Classs { Id = 3, Name = " W3", Grede = "Wheeler", Capacity = 20, TeacherId = 2 }
                );
            modelBuilder.Entity<Subject>().HasData(
                new Subject { Id = 1, Name = "Math ", Description = " wqgeyusa", Code = "M76" },
                new Subject { Id = 2, Name = "Arabic ", Description = "luidashb sa", Code = "A19" },
                  new Subject { Id = 3, Name = "English ", Description = " n l dsa", Code = "E45" }

                );

        }



    }
}
