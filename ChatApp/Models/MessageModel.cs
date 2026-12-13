using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ChatApp.Models
{
    public class MessageModel
    {
        public Guid Id { get; set; }

        public Date Date { get; set; }

        public string User { get; set; }

        public string Message { get; set; }
    }
}
