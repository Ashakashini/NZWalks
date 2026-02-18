using NZWalks.API.Models.Domain;

namespace NZWalks.API.Models.DTO
{
    public class WalkDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public double lengthInKm { get; set; }

        public string? WalkImageUrl { get; set; }  //nullable

        public DifficultyDto Difficulty { get; set; }
        public RegionsDto Region { get; set; }
    }
}
