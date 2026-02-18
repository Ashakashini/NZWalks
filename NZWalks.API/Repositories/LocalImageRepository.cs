
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public class LocalImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly NZWalksDbContext dbContext;

        public LocalImageRepository(IWebHostEnvironment webHostEnvironment,IHttpContextAccessor httpContextAccessor,NZWalksDbContext dbContext)
        {
            this.webHostEnvironment = webHostEnvironment;
            this.httpContextAccessor = httpContextAccessor;
            this.dbContext = dbContext;
        }

        public async Task<Images> Upload(Images image)
        {
            var localfilepath = Path.Combine(
                webHostEnvironment.ContentRootPath, 
                "Images",
                image.FileName + image.FileExtension
                );


            //Upload image to localPath
            using var stream=new FileStream(localfilepath,FileMode.Create);
            await image.File.CopyToAsync(stream);

            //https://localhost:7111/images/image.jpg
            var request = httpContextAccessor.HttpContext.Request;
            var urlFilePath = $"{request.Scheme}://{request.Host}{request.PathBase}/Images/{image.FileName}{image.FileExtension}";
        
            image.FilePath= urlFilePath;

            //Add Image to the Images table
            await dbContext.Images.AddAsync(image);
            await dbContext.SaveChangesAsync();

            return image;
        
        }
    }
}
