namespace MedClinic.Models
{
    public class InsurancePrediction
    {
        public int ID { get; set; }
        public float Age { get; set; }
        public float BMI { get; set; }
        public string Smoker { get; set; }
        public float PredictedCost { get; set; }
        public DateTime PredictionDate { get; set; }
    }
}
