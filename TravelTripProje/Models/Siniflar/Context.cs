using System.Data.Entity;



namespace TravelTripProje.Models.Siniflar
{
    public class Context: DbContext
    {
        public DbSet<Admin> Admins { get; set; }
        public DbSet<AdresBlog> AdresBlogs { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Hakkımızda> Hakkımızdas { get; set; }
        public DbSet<iletişim> iletişims { get; set; }
        public DbSet<Yorumlar> Yorumlars { get; set; }


    }
}