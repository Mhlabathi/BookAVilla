using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Model;
using System.Net;
using static System.Net.WebRequestMethods;

namespace RoyalVilla_API.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Villa> Villa { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<VillaAmenities> VillaAmenities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Villa>().HasData(
                new Villa

                {

                    Id = 1,

                    Name = "Royal Villa",

                    Details = "Luxurious villa with stunning ocean views and private beach access.",

                    Rate = 500.0,

                    Sqrft = 2500,

                    Occupancy = 6,

                    ImgUrl = "https://dotnetmasteryimages.blob.core.windows.net/bluevillaimages/villa1.jpg",

                    CreateDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),

                    UpdateDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)

                },

                new Villa

                {

                    Id = 2,

                    Name = "Diamond Villa",

                    Details = "Elegant villa with marble interiors and panoramic mountain views.",

                    Rate = 750.0,

                    Sqrft = 3200,

                    Occupancy = 8,

                    ImgUrl = "https://dotnetmasteryimages.blob.core.windows.net/bluevillaimages/villa2.jpg",

                    CreateDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),

                    UpdateDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)

                },

                new Villa

                {

                    Id = 3,

                    Name = "Pool Villa",

                    Details = "Modern villa featuring an infinity pool and outdoor entertainment area.",

                    Rate = 350.0,

                    Sqrft = 1800,

                    Occupancy = 4,

                    ImgUrl = "https://dotnetmasteryimages.blob.core.windows.net/bluevillaimages/villa3.jpg",

                    CreateDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),

                    UpdateDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)

                },

                new Villa

                {

                    Id = 4,

                    Name = "Luxury Villa",

                    Details = "Premium villa with spa facilities and concierge services.",

                    Rate = 900.0,

                    Sqrft = 4000,

                    Occupancy = 10,

                    ImgUrl = "https://dotnetmasteryimages.blob.core.windows.net/bluevillaimages/villa4.jpg",

                    CreateDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),

                    UpdateDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)

                },

                new Villa

                {

                    Id = 5,

                    Name = "Garden Villa",

                    Details = "Charming villa surrounded by tropical gardens and nature trails.",

                    Rate = 275.0,

                    Sqrft = 1500,

                    Occupancy = 3,

                    ImgUrl = "https://dotnetmasteryimages.blob.core.windows.net/bluevillaimages/villa5.jpg",

                    CreateDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),

                    UpdateDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)

                }
            );
        }
    }
}
