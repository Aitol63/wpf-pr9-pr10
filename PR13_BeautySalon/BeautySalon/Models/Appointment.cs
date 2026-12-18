namespace BeautySalon.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public User Master { get; set; }
        public int? ClientId { get; set; }
        public User Client { get; set; }
        public int? ServiceTypeId { get; set; }
        public ServiceType ServiceType { get; set; }
        public DateTime Date { get; set; }
        public string PaymentMethod { get; set; }
        public string Comment { get; set; }
        public string Status { get; set; }

        public string FullDateText
        {
            get { return Date.ToString("dd.MM.yyyy HH:mm"); }
        }

        public string DateText
        {
            get { return Date.ToString("dd.MM.yyyy"); }
        }

        public string TimeText
        {
            get { return Date.ToString("HH:mm"); }
        }

        public string MasterName
        {
            get { return Master == null ? "" : Master.FullName; }
        }

        public string ClientName
        {
            get { return Client == null ? "" : Client.FullName; }
        }

        public string ClientPhone
        {
            get { return Client == null ? "" : Client.Phone; }
        }

        public string ServiceName
        {
            get { return ServiceType == null ? "" : ServiceType.Name; }
        }
    }
}
