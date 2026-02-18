using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
    public class RegionsDto
    {
        public Guid Id { get; set; }

        [Required]
        [MinLength(3, ErrorMessage = "Code has the minimum of 3 characters")]
        [MaxLength(5, ErrorMessage = "Code has the maximum of 5 characters")]

        public string Code { get; set; }

        [Required]
        [MaxLength(100, ErrorMessage = "Name has the maximum of 100 characters")]

        

        public string? RegionImageUrl { get; set; } //Nullable Type
    }
}
