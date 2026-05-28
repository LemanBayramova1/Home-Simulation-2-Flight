using Home_Sumilation_2.Models.Base;

namespace Home_Sumilation_2.Models
{
    public class City:BaseEntitiy
    {
        public string Name { get; set; }
        public List<Place> Places { get; set; }
    }
}
