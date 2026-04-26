namespace CattleFarm.Models
{
    public class Cattle
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Breed { get; set; }
        public DateTime DateOfBirth { get; set; }
        public double Weight { get; set; }
    }
}