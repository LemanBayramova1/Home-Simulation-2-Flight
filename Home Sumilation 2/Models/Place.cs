using Home_Sumilation_2.Models.Base;

namespace Home_Sumilation_2.Models
{
    public class Place:BaseEntitiy
    {
        public string Name { get; set; }
        public string FullAdress { get; set; }
        public string? ImageUrl { get; set; }
        public int CityId { get; set; }
        public City City { get; set; }
    }
}
