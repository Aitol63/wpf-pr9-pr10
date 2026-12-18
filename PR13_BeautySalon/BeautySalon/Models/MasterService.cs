namespace BeautySalon.Models
{
    public class MasterService
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public User Master { get; set; }
        public int ServiceTypeId { get; set; }
        public ServiceType ServiceType { get; set; }
    }
}
