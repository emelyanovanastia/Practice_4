namespace ChatApp.Models
{
    public class MessageModel
    {
        public Guid Id { get; set; }

        public DateTime Date { get; set; }

        public string User { get; set; }

        public string Message { get; set; }
    }
}
