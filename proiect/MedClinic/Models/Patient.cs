namespace MedClinic.Models
{
    public class Patient
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public ICollection<Appointment>? Appointments { get; set; }
    }
}
