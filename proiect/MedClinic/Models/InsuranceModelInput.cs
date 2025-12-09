namespace MedClinic.Models
{
    public class InsuranceModelInput
    {
        public float Age { get; set; }
        public string Sex { get; set; } = "male";
        public float Bmi { get; set; }
        public float Children { get; set; }
        public bool Smoker { get; set; } = false;
        public string Region { get; set; } = "southwest";
    }
}
