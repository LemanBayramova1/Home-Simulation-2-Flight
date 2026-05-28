using System.ComponentModel.DataAnnotations;

namespace Home_Sumilation_2.Areas.Admin.ViewModels.City
{
    public class UpdateCityVm
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [ StringLength(50, ErrorMessage = "Name must be max 50 characters")]
        [ MinLength(2, ErrorMessage = "Name must be min 2 characters")]
        public string Name { get; set; }

    }
}
