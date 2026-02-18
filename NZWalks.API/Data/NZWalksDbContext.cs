using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions <NZWalksDbContext> dbContextOptions):base(dbContextOptions)
        {
              
        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }

        public DbSet<Images> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Seed Data for Difficulties
            //Easy,Medium,Hard

            var difficulty = new List<Difficulty>()
            {
                new Difficulty()
                {
                    Id =Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301"),
                    Name="Easy"
                },
                new Difficulty()
                {
                    Id =Guid.Parse("9f4d3c77-1e28-4f2a-bc9f-3a7c5c1d6e4b"),
                    Name="Medium"
                },
                new Difficulty()
                {
                    Id =Guid.Parse("c8a2f1e3-7b6d-4d9a-9f12-3e5b7a6c4d21"),
                    Name="Hard"
                }
            };

            //seed dufficulty to the database
            modelBuilder.Entity<Difficulty>().HasData(difficulty);

            //Seed Data for Region
            var regions = new List<Region>()
            {
                new Region
                {
                    Id=Guid.Parse("4b7e9c2a-6f13-4d88-a5c1-2e9f7b3d6a40"),
                    Name="Auckland",
                    Code="AKL",
                    RegionImageUrl="https://www.pexels.com/photo/downtown-of-auckland-20290332/"
                },
                new Region
                {
                    Id=Guid.Parse("e3b9c7a2-5d4f-4a81-9b26-7f1c8d6e0a53"),
                    Name="Hamilton",
                    Code="HML",
                    RegionImageUrl="http://stock.adobe.com/in/search?k=hamilton+ontario&asset_id=358360136"
                },
                new Region
                {
                    Id=Guid.Parse("6a1f3e9b-8d2c-4c7a-b5f0-9e3d1a4c2f68"),
                    Name="Auckland",
                    Code="AKL",
                    RegionImageUrl="https://www.pexels.com/photo/vertical-shot-of-a-city-street-with-town-hall-6202346/"
                }
            };


            //Seed region to the Datatable
            modelBuilder.Entity<Region>().HasData(regions);
        }

    }
}
