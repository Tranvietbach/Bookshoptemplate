using Microsoft.EntityFrameworkCore;

namespace BookShopSqlServer.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }
                    public DbSet<State> State { get; set; }
        public DbSet<RetrievePasswordToken> retrievepasswordtoken { get; set; }
        public DbSet<RegisterToken> registertoken { get; set; }
        public DbSet<ResetPassword> resetpassword { get; set; }
        public DbSet<County> County { get; set; }
        public DbSet<City> City { get; set; }
        public DbSet<Neighborhood> Neighborhood { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Token> Token { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Comment> Comment { get; set; }
        public DbSet<Favorite> Favorite { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<AdminSetting> AdminSettings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ImgReview> ImgReview { get; set; }
        public DbSet<AdminActivity> AdminActivities { get; set; }
        public DbSet<ProductImage> ProductImage { get; set; }
        public DbSet<SearchHistory> SearchHistories { get; set; }
        public DbSet<BookDoc> BookDocs { get; set; }
        public DbSet<Pages> Pages { get; set; }
        public DbSet<Bookspurchased> Bookspurchaseds { get; set; }
  }
}
