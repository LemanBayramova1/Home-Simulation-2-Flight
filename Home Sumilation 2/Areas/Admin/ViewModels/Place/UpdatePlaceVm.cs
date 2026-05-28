using System.ComponentModel.DataAnnotations;

namespace Home_Sumilation_2.Areas.Admin.ViewModels.Place
{
    public class UpdatePlaceVm
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(30, ErrorMessage = "Name must be max 30 characters")]
        [MinLength(2, ErrorMessage = "Name must be min 2 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "FullAddress is required")]
        [StringLength(50, ErrorMessage = "FullAddress must be max 50 characters")]
        [MinLength(2, ErrorMessage = "FullAddress must be min 2 characters")]
        public string FullAddress { get; set; }
        [Required(ErrorMessage = "CityId is required")]
        public int CityId { get; set; }
        public string? ImageURL { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
