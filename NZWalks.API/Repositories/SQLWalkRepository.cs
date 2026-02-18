using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public class SQLWalkRepository : IWalkRepository
    {
        private readonly NZWalksDbContext dbContext;

        public SQLWalkRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Walk> CreateAsync(Walk walk)
        {
            await dbContext.Walks.AddAsync(walk);
            await dbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<Walk> DeleteAsync(Guid id)
        {
            var deleteDomain = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);

            if (deleteDomain == null)
            {
                return null;
            }

            dbContext.Walks.Remove(deleteDomain);
            await dbContext.SaveChangesAsync();
            return deleteDomain;
        }

        public async Task<List<Walk>> GetAllAsync(string? filterOn = null, string? filterQuery = null, string? sortBy = null, bool IsAscending = true, 
            int PageNumber = 1, int PageSize = 10)
        {
            //Retrieve the data from walks as queryable
            var walks = dbContext.Walks.Include("Difficulty").Include("Region").AsQueryable();

            //Filtering
            if (string.IsNullOrWhiteSpace(filterOn) == false && string.IsNullOrWhiteSpace(filterQuery) == false)
            {
                if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks = walks.Where(x => x.Name.Contains(filterQuery));
                }
            }

            //Sorting
            if (string.IsNullOrWhiteSpace(sortBy) == false)
            {
                if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks = IsAscending ? walks.OrderBy(x => x.Name) : walks.OrderByDescending(x => x.Name);
                }
                else if (sortBy.Equals("Length", StringComparison.OrdinalIgnoreCase))
                {
                    walks = IsAscending ? walks.OrderBy(x => x.lengthInKm) : walks.OrderByDescending(x => x.lengthInKm);
                }

                
                //return await dbContext.Walks.Include("Difficulty").Include("Region").ToListAsync();
            }

            var skipresult = (PageNumber - 1) * PageSize;
            return await walks.Skip(skipresult).Take(PageSize).ToListAsync();
        }

            public async Task<Walk?> GetByIdAsync(Guid id)
            {
                return await dbContext.Walks
                    .Include("Difficulty")
                    .Include("Region")
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task<Walk?> UpdateAsync(Guid id, Walk walk)
            {
                var existingwalk = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
                if (existingwalk == null)
                {
                    return null;
                }

                existingwalk.Name = walk.Name;
                existingwalk.Description = walk.Description;
                existingwalk.lengthInKm = walk.lengthInKm;
                existingwalk.WalkImageUrl = walk.WalkImageUrl;
                existingwalk.DifficultyId = walk.DifficultyId;
                existingwalk.RegionId = walk.RegionId;

                await dbContext.SaveChangesAsync();
                return existingwalk;
            }
        }
    }

