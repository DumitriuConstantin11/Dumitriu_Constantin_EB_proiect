namespace MedClinic.Models
{
    public class Doctor
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int SpecializationID { get; set; }
        public Specialization? Specialization { get; set; }
        public ICollection<Appointment>? Appointments { get; set; }
    }
}
